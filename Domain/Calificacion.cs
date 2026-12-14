namespace Domain;

public enum TipoCalificacion
{
    Examen,
    Practica
}

public sealed class Calificacion
{
    public Calificacion(TipoCalificacion tipo, decimal nota)
    {
        Tipo = tipo;
        Nota = nota;
    }

    public TipoCalificacion Tipo { get; }
    public decimal Nota { get; }
}
