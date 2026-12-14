namespace Domain;

public sealed class Asignatura
{
    private readonly List<Grupo> _grupos = [];

    public Asignatura(int id, string nombre)
    {
        Id = id;
        Nombre = nombre;
    }

    public int Id { get; }
    public string Nombre { get; }
    public Docente? Docente { get; internal set; }
    public IReadOnlyList<Grupo> Grupos => _grupos.AsReadOnly();

    public OperationResult AgregarGrupo(int id, string nombre)
    {
        if (id <= 0 || string.IsNullOrWhiteSpace(nombre))
        {
            return OperationResult.Error("El identificador debe ser positivo y el nombre del grupo es obligatorio.");
        }

        if (_grupos.Any(grupo => grupo.Id == id))
        {
            return OperationResult.Error("Ya existe un grupo con ese identificador en la asignatura.");
        }

        var grupo = new Grupo(id, nombre, this);
        _grupos.Add(grupo);
        return OperationResult.Exito("Grupo agregado correctamente.", grupo);
    }
}
