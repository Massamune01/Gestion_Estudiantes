namespace Domain;

public abstract class Estudiante
{
    private readonly List<Calificacion> _calificaciones = [];

    protected Estudiante(int id, string nombre)
    {
        Id = id;
        Nombre = nombre;
    }

    public int Id { get; }
    public string Nombre { get; }
    public IReadOnlyList<Calificacion> Calificaciones => _calificaciones.AsReadOnly();
    public abstract string ObtenerDetalleModalidad();

    public decimal PromedioExamenes => PromedioDe(TipoCalificacion.Examen);
    public decimal PromedioPracticas => PromedioDe(TipoCalificacion.Practica);

    // Cada categoría se promedia por separado; una categoría sin notas aporta cero.
    public decimal NotaFinal => PromedioExamenes * 0.60m + PromedioPracticas * 0.40m;

    public bool EstaAprobado => NotaFinal >= 70m;

    internal void AgregarCalificacion(Calificacion calificacion) => _calificaciones.Add(calificacion);

    public override string ToString() =>
        $"{Id} - {Nombre} ({ObtenerDetalleModalidad()}) | Exámenes: {PromedioExamenes:F2} | Prácticas: {PromedioPracticas:F2} | Final: {NotaFinal:F2}";

    private decimal PromedioDe(TipoCalificacion tipo)
    {
        var notas = _calificaciones.Where(calificacion => calificacion.Tipo == tipo).ToList();
        return notas.Count == 0 ? 0m : notas.Average(calificacion => calificacion.Nota);
    }
}
