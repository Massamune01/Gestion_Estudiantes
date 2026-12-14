namespace Domain;

public sealed class EstudianteDistancia : Estudiante
{
    public EstudianteDistancia(int id, string nombre, string plataforma) : base(id, nombre)
    {
        Plataforma = plataforma;
    }

    public string Plataforma { get; }

    public override string ObtenerDetalleModalidad() => $"A distancia, plataforma {Plataforma}";
}
