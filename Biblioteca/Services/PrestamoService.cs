using Biblioteca.Models; using Biblioteca.Repositories;
namespace Biblioteca.Services;
public class PrestamoService(IPrestamoRepository repositorio)
{
    private readonly IPrestamoRepository _repositorio=repositorio;
    public long AgregarPrestamo(Prestamo p) { if(p.Libro is null||p.Usuario is null||p.FechaVencimiento<p.FechaPrestamo) throw new ArgumentException("Libro, usuario y fechas válidas son obligatorios."); return _repositorio.Crear(p); }
    public bool EliminarPrestamo(int id)=>_repositorio.Eliminar(id); public List<Prestamo> ObtenerTodos()=>_repositorio.ObtenerTodos().ToList();
    public Prestamo? BuscarPorId(int id)=>_repositorio.ObtenerPorId(id); public List<Prestamo> BuscarPorEstado(EstadoPrestamo e)=>ObtenerTodos().Where(x=>x.Estado==e).ToList();
    public List<Prestamo> ObtenerOrdenadosPorFechaVencimiento()=>ObtenerTodos().OrderBy(x=>x.FechaVencimiento).ToList();
    public int ObtenerTotal()=>ObtenerTodos().Count; public int ObtenerActivos()=>(int)_repositorio.ContarActivos();
    public int ObtenerVencidos()=>ObtenerTodos().Count(x=>x.Estado==EstadoPrestamo.Vencido||x.EstaVencido()); public int ObtenerDevueltos()=>BuscarPorEstado(EstadoPrestamo.Devuelto).Count;
    public double ObtenerPromedioDiasPrestamo() { var ps=ObtenerTodos(); return ps.Count==0?0:ps.Average(x=>x.DiasTranscurridos()); }
    public bool RegistrarDevolucion(int id,DateTime fecha)=>_repositorio.RegistrarDevolucion(id,fecha);
}
