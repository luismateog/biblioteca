using Biblioteca.Models; using Biblioteca.Repositories;
namespace Biblioteca.Services;
public class LibroService(ILibroRepository repositorio)
{
    private readonly ILibroRepository _repositorio=repositorio;
    public long AgregarLibro(Libro libro) { Validar(libro); return libro.Id==0?_repositorio.Crear(libro):(_repositorio.Actualizar(libro)?libro.Id:_repositorio.Crear(libro)); }
    public bool EliminarLibro(int id)=>_repositorio.Eliminar(id);
    public List<Libro> ObtenerTodos()=>_repositorio.ObtenerTodos().ToList();
    public Libro? BuscarPorId(int id)=>_repositorio.ObtenerPorId(id);
    public Libro? BuscarPorIsbn(string isbn)=>_repositorio.ObtenerPorIsbn(isbn);
    public List<Libro> BuscarPorTitulo(string titulo)=>ObtenerTodos().Where(x=>x.Titulo.Contains(titulo,StringComparison.OrdinalIgnoreCase)).ToList();
    public List<Libro> BuscarPorAutor(string autor)=>ObtenerTodos().Where(x=>x.Autor.Contains(autor,StringComparison.OrdinalIgnoreCase)).ToList();
    public List<Libro> ObtenerOrdenadosPorTitulo()=>ObtenerTodos().OrderBy(x=>x.Titulo,StringComparer.OrdinalIgnoreCase).ToList();
    public int ObtenerTotal()=>(int)_repositorio.Contar(); public int ObtenerDisponibles()=>(int)_repositorio.ContarDisponibles(); public int ObtenerPrestados()=>ObtenerTotal()-ObtenerDisponibles();
    public bool Actualizar(Libro libro) { Validar(libro); return _repositorio.Actualizar(libro); }
    private static void Validar(Libro x) { if(string.IsNullOrWhiteSpace(x.Titulo)||string.IsNullOrWhiteSpace(x.Autor)||string.IsNullOrWhiteSpace(x.ISBN)||x.AnioPublicacion<=0) throw new ArgumentException("Título, autor, ISBN y año válido son obligatorios."); }
}
