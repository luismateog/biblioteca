using Biblioteca.Models;

namespace Biblioteca.Services;

public class UsuarioService
{
    private readonly List<Usuario> usuarios = new();

    public void AgregarUsuario(Usuario usuario) => usuarios.Add(usuario);

    public bool EliminarUsuario(int id)
    {
        Usuario? usuario = BuscarPorId(id);
        return usuario is not null && usuarios.Remove(usuario);
    }

    public List<Usuario> ObtenerTodos() => new(usuarios);

    public Usuario? BuscarPorId(int id) => usuarios.FirstOrDefault(usuario => usuario.Id == id);

    public Usuario? BuscarPorDocumento(string documento) => usuarios.FirstOrDefault(usuario =>
        string.Equals(usuario.Documento, documento, StringComparison.OrdinalIgnoreCase));

    public List<Usuario> BuscarPorNombre(string nombre) => usuarios
        .Where(usuario => usuario.Nombre.Contains(nombre, StringComparison.OrdinalIgnoreCase)).ToList();

    public List<Usuario> ObtenerOrdenadosPorNombre() => usuarios
        .OrderBy(usuario => usuario.Nombre, StringComparer.OrdinalIgnoreCase).ToList();

    public int ObtenerTotal() => usuarios.Count;

    public int ObtenerActivos() => usuarios.Count(usuario => usuario.Activo);

    public int ObtenerInactivos() => usuarios.Count(usuario => !usuario.Activo);
}
