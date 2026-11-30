using Biblioteca.Models; using Biblioteca.Repositories;
namespace Biblioteca.Services;
public class UsuarioService(IUsuarioRepository repositorio)
{
    private readonly IUsuarioRepository _repositorio=repositorio;
    public long AgregarUsuario(Usuario usuario) { Validar(usuario); return usuario.Id==0?_repositorio.Crear(usuario):(_repositorio.Actualizar(usuario)?usuario.Id:_repositorio.Crear(usuario)); }
    public bool EliminarUsuario(int id)=>_repositorio.Eliminar(id); public List<Usuario> ObtenerTodos()=>_repositorio.ObtenerTodos().ToList();
    public Usuario? BuscarPorId(int id)=>_repositorio.ObtenerPorId(id); public Usuario? BuscarPorDocumento(string d)=>_repositorio.ObtenerPorDocumento(d);
    public List<Usuario> BuscarPorNombre(string n)=>ObtenerTodos().Where(x=>x.Nombre.Contains(n,StringComparison.OrdinalIgnoreCase)).ToList();
    public List<Usuario> ObtenerOrdenadosPorNombre()=>ObtenerTodos().OrderBy(x=>x.Nombre,StringComparer.OrdinalIgnoreCase).ToList();
    public int ObtenerTotal()=>ObtenerTodos().Count; public int ObtenerActivos()=>ObtenerTodos().Count(x=>x.Activo); public int ObtenerInactivos()=>ObtenerTodos().Count(x=>!x.Activo);
    public bool Actualizar(Usuario usuario) { Validar(usuario); return _repositorio.Actualizar(usuario); }
    private static void Validar(Usuario x) { if(string.IsNullOrWhiteSpace(x.Nombre)||string.IsNullOrWhiteSpace(x.Documento)) throw new ArgumentException("Nombre y documento son obligatorios."); }
}
