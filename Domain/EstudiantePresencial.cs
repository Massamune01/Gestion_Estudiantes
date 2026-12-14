namespace Domain;

public sealed class EstudiantePresencial : Estudiante
{
    public EstudiantePresencial(int id, string nombre, string aula) : base(id, nombre)
    {
        Aula = aula;
    }

    public string Aula { get; }

    public override string ObtenerDetalleModalidad() => $"Presencial, aula {Aula}";
}
