using Biblioteca.Models;
namespace Biblioteca.Repositories;
public interface ILibroRepository
{
    long Crear(Libro libro); IReadOnlyList<Libro> ObtenerTodos(); Libro? ObtenerPorId(long id);
    bool Actualizar(Libro libro); bool Eliminar(long id);
    Libro? ObtenerPorIsbn(string isbn); long Contar(); long ContarDisponibles();
}
