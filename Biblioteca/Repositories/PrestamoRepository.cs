using Biblioteca.Data; using Biblioteca.Models; using Microsoft.Data.Sqlite; using System.Globalization;
namespace Biblioteca.Repositories;
public sealed class PrestamoRepository(Database database) : IPrestamoRepository
{
    private readonly Database _database=database;
    public long Crear(Prestamo x) { using var c=_database.GetConnection(); using var t=c.BeginTransaction(); try { using var q=c.CreateCommand(); q.Transaction=t; q.CommandText="INSERT INTO prestamos(libro_id,usuario_id,fecha_prestamo,fecha_limite,fecha_devolucion,estado) VALUES($libro,$usuario,$inicio,$limite,$devolucion,$estado) RETURNING id"; q.Parameters.AddWithValue("$libro",x.Libro.Id); q.Parameters.AddWithValue("$usuario",x.Usuario.Id); q.Parameters.AddWithValue("$inicio",Fmt(x.FechaPrestamo)); q.Parameters.AddWithValue("$limite",Fmt(x.FechaVencimiento)); q.Parameters.AddWithValue("$devolucion",(object?)x.FechaDevolucion is null?DBNull.Value:Fmt(x.FechaDevolucion.Value)); q.Parameters.AddWithValue("$estado",x.Estado.ToString()); long id=(long)q.ExecuteScalar()!; using var u=c.CreateCommand(); u.Transaction=t; u.CommandText="UPDATE libros SET disponible=0 WHERE id=$id AND disponible=1"; u.Parameters.AddWithValue("$id",x.Libro.Id); if(u.ExecuteNonQuery()!=1) throw new InvalidOperationException("El libro no existe o ya está prestado."); t.Commit(); return id; } catch { t.Rollback(); throw; } }
    public bool RegistrarDevolucion(long id,DateTime fecha)
    {
        using var c=_database.GetConnection();
        using var t=c.BeginTransaction();
        try
        {
            long libroId;
            using (var consulta=c.CreateCommand())
            {
                consulta.Transaction=t;
                consulta.CommandText="SELECT libro_id FROM prestamos WHERE id=$id AND estado='Activo'";
                consulta.Parameters.AddWithValue("$id",id);
                object? resultado=consulta.ExecuteScalar();
                if(resultado is null) { t.Rollback(); return false; }
                libroId=(long)resultado;
            }
            using(var q=c.CreateCommand())
            {
                q.Transaction=t;
                q.CommandText="UPDATE prestamos SET estado='Devuelto',fecha_devolucion=$fecha WHERE id=$id AND estado='Activo'";
                q.Parameters.AddWithValue("$id",id);
                q.Parameters.AddWithValue("$fecha",Fmt(fecha));
                if(q.ExecuteNonQuery()!=1) { t.Rollback(); return false; }
            }
            using var u=c.CreateCommand();
            u.Transaction=t;
            u.CommandText="UPDATE libros SET disponible=1 WHERE id=$id";
            u.Parameters.AddWithValue("$id",libroId);
            if(u.ExecuteNonQuery()!=1) throw new InvalidOperationException("No se pudo liberar el libro.");
            t.Commit();
            return true;
        }
        catch { t.Rollback(); throw; }
    }
    public IReadOnlyList<Prestamo> ObtenerTodos() { using var c=_database.GetConnection(); using var q=c.CreateCommand(); q.CommandText="SELECT p.id,p.libro_id,p.usuario_id,p.fecha_prestamo,p.fecha_limite,p.fecha_devolucion,p.estado,l.isbn,l.titulo,l.autor,l.anio,l.categoria,l.disponible,u.nombre,u.documento,u.correo,u.telefono,u.activo FROM prestamos p JOIN libros l ON l.id=p.libro_id JOIN usuarios u ON u.id=p.usuario_id"; using var r=q.ExecuteReader(); var xs=new List<Prestamo>(); while(r.Read()) xs.Add(Map(r)); return xs; }
    public Prestamo? ObtenerPorId(long id)=>ObtenerTodos().FirstOrDefault(x=>x.Id==id);
    public bool Actualizar(Prestamo x) { using var c=_database.GetConnection(); using var q=c.CreateCommand(); q.CommandText="UPDATE prestamos SET fecha_prestamo=$inicio,fecha_limite=$limite,fecha_devolucion=$devolucion,estado=$estado WHERE id=$id"; q.Parameters.AddWithValue("$id",x.Id); q.Parameters.AddWithValue("$inicio",Fmt(x.FechaPrestamo)); q.Parameters.AddWithValue("$limite",Fmt(x.FechaVencimiento)); q.Parameters.AddWithValue("$devolucion",x.FechaDevolucion is null?DBNull.Value:Fmt(x.FechaDevolucion.Value)); q.Parameters.AddWithValue("$estado",x.Estado.ToString()); return q.ExecuteNonQuery()>0; }
    public bool Eliminar(long id)
    {
        using var c=_database.GetConnection();
        using var t=c.BeginTransaction();
        try
        {
            using var q=c.CreateCommand();
            q.Transaction=t;
            q.CommandText="SELECT libro_id,estado FROM prestamos WHERE id=$id";
            q.Parameters.AddWithValue("$id",id);
            using var r=q.ExecuteReader();
            if(!r.Read()) { t.Rollback(); return false; }
            long libroId=r.GetInt64(0);
            bool activo=r.GetString(1)=="Activo";
            r.Close();
            using(var eliminar=c.CreateCommand())
            {
                eliminar.Transaction=t;
                eliminar.CommandText="DELETE FROM prestamos WHERE id=$id";
                eliminar.Parameters.AddWithValue("$id",id);
                if(eliminar.ExecuteNonQuery()!=1) { t.Rollback(); return false; }
            }
            if(activo)
            {
                using var u=c.CreateCommand();
                u.Transaction=t;
                u.CommandText="UPDATE libros SET disponible=1 WHERE id=$id";
                u.Parameters.AddWithValue("$id",libroId);
                if(u.ExecuteNonQuery()!=1) throw new InvalidOperationException("No se pudo liberar el libro.");
            }
            t.Commit();
            return true;
        }
        catch { t.Rollback(); throw; }
    }
    public long ContarActivos() { using var c=_database.GetConnection(); using var q=c.CreateCommand(); q.CommandText="SELECT COUNT(*) FROM prestamos WHERE estado='Activo'"; return (long)q.ExecuteScalar()!; }
    private static string Fmt(DateTime d)=>d.ToString("O",CultureInfo.InvariantCulture);
    private static DateTime Parse(string s)=>DateTime.Parse(s,CultureInfo.InvariantCulture,DateTimeStyles.RoundtripKind);
    private static Prestamo Map(SqliteDataReader r) { var l=new Libro(r.GetInt32(1),r.GetString(8),r.GetString(9),r.GetString(7),r.GetInt32(10),r.GetString(11),r.GetInt32(12)==1); var u=new Usuario(r.GetInt32(2),r.GetString(13),r.GetString(14),r.GetString(15),r.GetString(16),r.GetInt32(17)==1); return new Prestamo(r.GetInt32(0),l,u,Parse(r.GetString(3)),Parse(r.GetString(4)),r.IsDBNull(5)?null:Parse(r.GetString(5)),Enum.Parse<EstadoPrestamo>(r.GetString(6))); }
}
