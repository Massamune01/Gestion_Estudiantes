using System.Globalization;
using Domain;

internal static class GestionEstudiantesApp
{
    private static Docente _docente = null!;

    private static void Main()
    {
        Console.WriteLine("=== Gestión de estudiantes por asignatura ===");
        var nombreDocente = LeerTexto("Nombre del docente: ");
        _docente = new Docente(1, nombreDocente);

        var salir = false;
        while (!salir)
        {
            Console.WriteLine("\n1. Agregar asignatura");
            Console.WriteLine("2. Agregar grupo a una asignatura");
            Console.WriteLine("3. Agregar estudiante a un grupo");
            Console.WriteLine("4. Registrar calificación");
            Console.WriteLine("5. Mostrar calificaciones de un grupo");
            Console.WriteLine("6. Calcular porcentaje de aprobados");
            Console.WriteLine("0. Salir");

            switch (LeerEntero("Seleccione una opción: "))
            {
                case 1:
                    AgregarAsignatura();
                    break;
                case 2:
                    AgregarGrupo();
                    break;
                case 3:
                    AgregarEstudiante();
                    break;
                case 4:
                    RegistrarCalificacion();
                    break;
                case 5:
                    MostrarCalificaciones();
                    break;
                case 6:
                    MostrarPorcentajeAprobados();
                    break;
                case 0:
                    salir = true;
                    break;
                default:
                    Console.WriteLine("Opción no válida.");
                    break;
            }
        }

        Console.WriteLine("Programa finalizado.");
    }

    private static void AgregarAsignatura()
    {
        var id = LeerEntero("Identificador de la asignatura: ");
        var nombre = LeerTexto("Nombre de la asignatura: ");
        MostrarResultado(_docente.AgregarAsignatura(id, nombre));
    }

    private static void AgregarGrupo()
    {
        var asignatura = SeleccionarAsignatura();
        if (asignatura is null)
        {
            return;
        }

        var id = LeerEntero("Identificador del grupo: ");
        var nombre = LeerTexto("Nombre del grupo: ");
        MostrarResultado(asignatura.AgregarGrupo(id, nombre));
    }

    private static void AgregarEstudiante()
    {
        var grupo = SeleccionarGrupo();
        if (grupo is null)
        {
            return;
        }

        var id = LeerEntero("Identificador del estudiante: ");
        var nombre = LeerTexto("Nombre del estudiante: ");
        Console.WriteLine("1. Presencial");
        Console.WriteLine("2. A distancia");
        var modalidad = LeerEntero("Modalidad: ");
        if (modalidad is not (1 or 2))
        {
            Console.WriteLine("Modalidad no válida.");
            return;
        }

        Estudiante estudiante = modalidad == 1
            ? new EstudiantePresencial(id, nombre, LeerTexto("Aula: "))
            : new EstudianteDistancia(id, nombre, LeerTexto("Plataforma: "));

        MostrarResultado(grupo.AgregarEstudiante(estudiante));
    }

    private static void RegistrarCalificacion()
    {
        var grupo = SeleccionarGrupo();
        if (grupo is null)
        {
            return;
        }

        Console.WriteLine("1. Examen");
        Console.WriteLine("2. Práctica");
        var opcionTipo = LeerEntero("Tipo de calificación: ");
        if (opcionTipo is not (1 or 2))
        {
            Console.WriteLine("Tipo de calificación no válido.");
            return;
        }

        var idEstudiante = LeerEntero("Identificador del estudiante: ");
        var nota = LeerNota("Nota (0-100): ");
        var tipo = opcionTipo == 1 ? TipoCalificacion.Examen : TipoCalificacion.Practica;
        MostrarResultado(grupo.RegistrarCalificacion(idEstudiante, tipo, nota));
    }

    private static void MostrarCalificaciones()
    {
        var grupo = SeleccionarGrupo();
        if (grupo is null)
        {
            return;
        }

        if (grupo.Estudiantes.Count == 0)
        {
            Console.WriteLine("El grupo no tiene estudiantes.");
            return;
        }

        Console.WriteLine($"\nAsignatura: {grupo.Asignatura.Nombre} | Grupo: {grupo.Nombre}");
        foreach (var estudiante in grupo.Estudiantes)
        {
            var examenes = estudiante.Calificaciones
                .Where(calificacion => calificacion.Tipo == TipoCalificacion.Examen)
                .Select(calificacion => calificacion.Nota.ToString("F2", CultureInfo.CurrentCulture));
            var practicas = estudiante.Calificaciones
                .Where(calificacion => calificacion.Tipo == TipoCalificacion.Practica)
                .Select(calificacion => calificacion.Nota.ToString("F2", CultureInfo.CurrentCulture));

            Console.WriteLine(estudiante);
            Console.WriteLine($"  Notas de exámenes: {FormatoNotas(examenes)}");
            Console.WriteLine($"  Notas de prácticas: {FormatoNotas(practicas)}");
            Console.WriteLine($"  Estado: {(estudiante.EstaAprobado ? "Aprobado" : "Reprobado")}");
        }
    }

    private static void MostrarPorcentajeAprobados()
    {
        var grupo = SeleccionarGrupo();
        if (grupo is null)
        {
            return;
        }

        var resultado = grupo.CalcularPorcentajeAprobados();
        MostrarResultado(resultado);
        if (resultado.success)
        {
            Console.WriteLine($"Porcentaje de aprobados en {grupo.Nombre}: {(decimal)resultado.data:F2}%");
        }
    }

    private static Asignatura? SeleccionarAsignatura()
    {
        if (_docente.Asignaturas.Count == 0)
        {
            Console.WriteLine("Primero debe agregar una asignatura.");
            return null;
        }

        Console.WriteLine("Asignaturas:");
        foreach (var asignatura in _docente.Asignaturas)
        {
            Console.WriteLine($"{asignatura.Id}. {asignatura.Nombre}");
        }

        var id = LeerEntero("Identificador de la asignatura: ");
        var seleccionada = _docente.Asignaturas.FirstOrDefault(asignatura => asignatura.Id == id);
        if (seleccionada is null)
        {
            Console.WriteLine("No se encontró la asignatura.");
        }

        return seleccionada;
    }

    private static Grupo? SeleccionarGrupo()
    {
        var asignatura = SeleccionarAsignatura();
        if (asignatura is null)
        {
            return null;
        }

        if (asignatura.Grupos.Count == 0)
        {
            Console.WriteLine("La asignatura aún no tiene grupos.");
            return null;
        }

        Console.WriteLine("Grupos:");
        foreach (var grupo in asignatura.Grupos)
        {
            Console.WriteLine($"{grupo.Id}. {grupo.Nombre}");
        }

        var id = LeerEntero("Identificador del grupo: ");
        var seleccionado = asignatura.Grupos.FirstOrDefault(grupo => grupo.Id == id);
        if (seleccionado is null)
        {
            Console.WriteLine("No se encontró el grupo en esa asignatura.");
        }

        return seleccionado;
    }

    private static string FormatoNotas(IEnumerable<string> notas)
    {
        var lista = notas.ToList();
        return lista.Count == 0 ? "Sin calificaciones (se considera 0 para el promedio)" : string.Join(", ", lista);
    }

    private static void MostrarResultado(OperationResult resultado) => Console.WriteLine(resultado.message);

    private static string LeerTexto(string mensaje)
    {
        while (true)
        {
            Console.Write(mensaje);
            var valor = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(valor))
            {
                return valor.Trim();
            }

            Console.WriteLine("El valor no puede quedar vacío.");
        }
    }

    private static int LeerEntero(string mensaje)
    {
        while (true)
        {
            Console.Write(mensaje);
            if (int.TryParse(Console.ReadLine(), out var valor))
            {
                return valor;
            }

            Console.WriteLine("Ingrese un número entero válido.");
        }
    }

    private static decimal LeerNota(string mensaje)
    {
        while (true)
        {
            Console.Write(mensaje);
            var entrada = Console.ReadLine();
            if ((decimal.TryParse(entrada, NumberStyles.Number, CultureInfo.CurrentCulture, out var nota)
                 || decimal.TryParse(entrada, NumberStyles.Number, CultureInfo.InvariantCulture, out nota))
                && nota is >= 0m and <= 100m)
            {
                return nota;
            }

            Console.WriteLine("Ingrese una nota entre 0 y 100.");
        }
    }
}
