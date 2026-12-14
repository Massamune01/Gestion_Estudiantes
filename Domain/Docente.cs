namespace Domain;

public sealed class Docente
{
    private readonly List<Asignatura> _asignaturas = [];

    public Docente(int id, string nombre)
    {
        Id = id;
        Nombre = nombre;
    }

    public int Id { get; }
    public string Nombre { get; }
    public IReadOnlyList<Asignatura> Asignaturas => _asignaturas.AsReadOnly();

    public OperationResult AgregarAsignatura(int id, string nombre)
    {
        if (id <= 0 || string.IsNullOrWhiteSpace(nombre))
        {
            return OperationResult.Error("El identificador debe ser positivo y el nombre de la asignatura es obligatorio.");
        }

        if (_asignaturas.Any(asignatura => asignatura.Id == id))
        {
            return OperationResult.Error("Ya existe una asignatura con ese identificador.");
        }

        var asignatura = new Asignatura(id, nombre) { Docente = this };
        _asignaturas.Add(asignatura);
        return OperationResult.Exito("Asignatura agregada correctamente.", asignatura);
    }
}
