namespace Domain;

public sealed class Grupo
{
    private readonly List<Estudiante> _estudiantes = [];

    internal Grupo(int id, string nombre, Asignatura asignatura)
    {
        Id = id;
        Nombre = nombre;
        Asignatura = asignatura;
    }

    public int Id { get; }
    public string Nombre { get; }
    public Asignatura Asignatura { get; }
    public IReadOnlyList<Estudiante> Estudiantes => _estudiantes.AsReadOnly();

    public OperationResult AgregarEstudiante(Estudiante estudiante)
    {
        if (estudiante is null)
        {
            return OperationResult.Error("El estudiante es obligatorio.");
        }

        if (estudiante.Id <= 0 || string.IsNullOrWhiteSpace(estudiante.Nombre))
        {
            return OperationResult.Error("El identificador del estudiante debe ser positivo y el nombre es obligatorio.");
        }

        if (_estudiantes.Any(actual => actual.Id == estudiante.Id))
        {
            return OperationResult.Error("Ya existe un estudiante con ese identificador en el grupo.");
        }

        _estudiantes.Add(estudiante);
        return OperationResult.Exito("Estudiante agregado correctamente.", estudiante);
    }

    public OperationResult RegistrarCalificacion(int idEstudiante, TipoCalificacion tipo, decimal nota)
    {
        if (!Enum.IsDefined(tipo))
        {
            return OperationResult.Error("El tipo de calificación no es válido.");
        }

        if (nota is < 0m or > 100m)
        {
            return OperationResult.Error("La calificación debe estar entre 0 y 100.");
        }

        var estudiante = _estudiantes.FirstOrDefault(actual => actual.Id == idEstudiante);
        if (estudiante is null)
        {
            return OperationResult.Error("No se encontró el estudiante en este grupo.");
        }

        estudiante.AgregarCalificacion(new Calificacion(tipo, nota));
        return OperationResult.Exito("Calificación registrada correctamente.", estudiante);
    }

    public OperationResult CalcularPorcentajeAprobados()
    {
        if (_estudiantes.Count == 0)
        {
            return OperationResult.Error("No se puede calcular el porcentaje: el grupo no tiene estudiantes.");
        }

        var aprobados = _estudiantes.Count(estudiante => estudiante.EstaAprobado);
        var porcentaje = (decimal)aprobados / _estudiantes.Count * 100m;
        return OperationResult.Exito("Porcentaje calculado correctamente.", porcentaje);
    }
}
