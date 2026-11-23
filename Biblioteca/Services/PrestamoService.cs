using Biblioteca.Models;

namespace Biblioteca.Services;

public class PrestamoService
{
    private readonly List<Prestamo> prestamos = new();

    public void AgregarPrestamo(Prestamo prestamo) => prestamos.Add(prestamo);

    public bool EliminarPrestamo(int id)
    {
        Prestamo? prestamo = BuscarPorId(id);
        return prestamo is not null && prestamos.Remove(prestamo);
    }

    public List<Prestamo> ObtenerTodos() => new(prestamos);

    public Prestamo? BuscarPorId(int id) => prestamos.FirstOrDefault(prestamo => prestamo.Id == id);

    public List<Prestamo> BuscarPorEstado(EstadoPrestamo estado) => prestamos
        .Where(prestamo => prestamo.Estado == estado).ToList();

    public List<Prestamo> ObtenerOrdenadosPorFechaVencimiento() => prestamos
        .OrderBy(prestamo => prestamo.FechaVencimiento).ToList();

    public int ObtenerTotal() => prestamos.Count;

    public int ObtenerActivos() => prestamos.Count(prestamo =>
        prestamo.Estado == EstadoPrestamo.Activo && !prestamo.EstaVencido());

    public int ObtenerVencidos() => prestamos.Count(prestamo =>
        prestamo.Estado == EstadoPrestamo.Vencido || prestamo.EstaVencido());

    public int ObtenerDevueltos() => prestamos.Count(prestamo => prestamo.Estado == EstadoPrestamo.Devuelto);

    public double ObtenerPromedioDiasPrestamo() => prestamos.Count == 0
        ? 0
        : prestamos.Average(prestamo => prestamo.DiasTranscurridos());
}
