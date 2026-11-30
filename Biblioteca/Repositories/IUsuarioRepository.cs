using Biblioteca.Models;
namespace Biblioteca.Repositories;
public interface IUsuarioRepository { long Crear(Usuario usuario); IReadOnlyList<Usuario> ObtenerTodos(); Usuario? ObtenerPorId(long id); bool Actualizar(Usuario usuario); bool Eliminar(long id); Usuario? ObtenerPorDocumento(string documento); }
