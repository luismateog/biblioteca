using Biblioteca.Data;
using Biblioteca.Models;
using Microsoft.Data.Sqlite;
namespace Biblioteca.Repositories;
public sealed class LibroRepository(Database database) : ILibroRepository
{
    private readonly Database _database = database;
    public long Crear(Libro x)
    {
        try { using var c = _database.GetConnection(); using var q = c.CreateCommand();
            q.CommandText = "INSERT INTO libros(isbn,titulo,autor,anio,categoria,disponible) VALUES($isbn,$titulo,$autor,$anio,$categoria,$disponible) RETURNING id";
            q.Parameters.AddWithValue("$isbn", x.ISBN); q.Parameters.AddWithValue("$titulo", x.Titulo); q.Parameters.AddWithValue("$autor", x.Autor);
            q.Parameters.AddWithValue("$anio", x.AnioPublicacion); q.Parameters.AddWithValue("$categoria", x.Categoria); q.Parameters.AddWithValue("$disponible", x.Disponible ? 1 : 0);
            return (long)q.ExecuteScalar()!;
        } catch (SqliteException ex) when (ex.SqliteErrorCode == 19) { throw new InvalidOperationException("El ISBN ya existe o los datos del libro no son válidos.", ex); }
    }
    public IReadOnlyList<Libro> ObtenerTodos() { using var c=_database.GetConnection(); using var q=c.CreateCommand(); q.CommandText="SELECT id,isbn,titulo,autor,anio,categoria,disponible FROM libros"; using var r=q.ExecuteReader(); var xs=new List<Libro>(); while(r.Read()) xs.Add(MapearLibro(r)); return xs; }
    public Libro? ObtenerPorId(long id) { using var c=_database.GetConnection(); using var q=c.CreateCommand(); q.CommandText="SELECT id,isbn,titulo,autor,anio,categoria,disponible FROM libros WHERE id=$id"; q.Parameters.AddWithValue("$id",id); using var r=q.ExecuteReader(); return r.Read()?MapearLibro(r):null; }
    public Libro? ObtenerPorIsbn(string isbn) { using var c=_database.GetConnection(); using var q=c.CreateCommand(); q.CommandText="SELECT id,isbn,titulo,autor,anio,categoria,disponible FROM libros WHERE isbn=$isbn COLLATE NOCASE"; q.Parameters.AddWithValue("$isbn",isbn); using var r=q.ExecuteReader(); return r.Read()?MapearLibro(r):null; }
    public bool Actualizar(Libro x) { using var c=_database.GetConnection(); using var q=c.CreateCommand(); q.CommandText="UPDATE libros SET isbn=$isbn,titulo=$titulo,autor=$autor,anio=$anio,categoria=$categoria,disponible=$disponible WHERE id=$id"; q.Parameters.AddWithValue("$id",x.Id); q.Parameters.AddWithValue("$isbn",x.ISBN); q.Parameters.AddWithValue("$titulo",x.Titulo); q.Parameters.AddWithValue("$autor",x.Autor); q.Parameters.AddWithValue("$anio",x.AnioPublicacion); q.Parameters.AddWithValue("$categoria",x.Categoria); q.Parameters.AddWithValue("$disponible",x.Disponible?1:0); return q.ExecuteNonQuery()>0; }
    public bool Eliminar(long id) { using var c=_database.GetConnection(); using var q=c.CreateCommand(); q.CommandText="DELETE FROM libros WHERE id=$id"; q.Parameters.AddWithValue("$id",id); return q.ExecuteNonQuery()>0; }
    public long Contar() => Scalar("SELECT COUNT(*) FROM libros"); public long ContarDisponibles() => Scalar("SELECT COUNT(*) FROM libros WHERE disponible=1");
    private long Scalar(string sql) { using var c=_database.GetConnection(); using var q=c.CreateCommand(); q.CommandText=sql; return (long)q.ExecuteScalar()!; }
    private static Libro MapearLibro(SqliteDataReader r) => new(r.GetInt32(0),r.GetString(2),r.GetString(3),r.GetString(1),r.GetInt32(4),r.GetString(5),r.GetInt32(6)==1);
}
