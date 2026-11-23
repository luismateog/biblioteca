using Biblioteca.Models;

namespace Biblioteca.Services;

public class LibroService
{
    private readonly List<Libro> libros = new();

    public void AgregarLibro(Libro libro) => libros.Add(libro);

    public bool EliminarLibro(int id)
    {
        Libro? libro = BuscarPorId(id);
        return libro is not null && libros.Remove(libro);
    }

    public List<Libro> ObtenerTodos() => new(libros);

    public Libro? BuscarPorId(int id) => libros.FirstOrDefault(libro => libro.Id == id);

    public Libro? BuscarPorIsbn(string isbn) => libros.FirstOrDefault(libro =>
        string.Equals(libro.ISBN, isbn, StringComparison.OrdinalIgnoreCase));

    public List<Libro> BuscarPorTitulo(string titulo) => libros
        .Where(libro => libro.Titulo.Contains(titulo, StringComparison.OrdinalIgnoreCase)).ToList();

    public List<Libro> BuscarPorAutor(string autor) => libros
        .Where(libro => libro.Autor.Contains(autor, StringComparison.OrdinalIgnoreCase)).ToList();

    public List<Libro> ObtenerOrdenadosPorTitulo() => libros
        .OrderBy(libro => libro.Titulo, StringComparer.OrdinalIgnoreCase).ToList();

    public int ObtenerTotal() => libros.Count;

    public int ObtenerDisponibles() => libros.Count(libro => libro.Disponible);

    public int ObtenerPrestados() => libros.Count(libro => !libro.Disponible);
}
