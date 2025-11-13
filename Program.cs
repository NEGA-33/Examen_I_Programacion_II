Console.WriteLine("===== Examen I Programacion II =====");
Console.WriteLine();

// Datos del alumno
Alumno alumno = new Alumno(
    "Nestor Elias Garcia Amador",
    "T32541106",
    "nestor_elias@unitec.edu"
);

// Datos de la asignatura
Asignatura asignatura = new Asignatura(
    "Programacion II",
    "Ing. Roger Ivan Gurdian",
    "Lunes, miercoles y viernes de 6:00 pm a 7:30 pm"
);

Matricula matricula = new Matricula(alumno, asignatura);

// Leer notas del usuario
double n1 = LeerNota("Ingrese la nota del primer parcial (0 - 30): ", 30);
double n2 = LeerNota("Ingrese la nota del segundo parcial (0 - 30): ", 30);
double n3 = LeerNota("Ingrese la nota del tercer parcial (0 - 40): ", 40);

// Validaciones del examen
try
{
    matricula.ValidarNotas(n1, n2, n3);
}
catch (ArgumentException ex)
{
    Console.WriteLine($"Error en las notas: {ex.Message}");
    return;
}

// Guardar notas
matricula.NotasParciales.Clear();
matricula.NotasParciales.Add(n1);
matricula.NotasParciales.Add(n2);
matricula.NotasParciales.Add(n3);

// Cálculo sin parámetros (interfaz)
double notaFinal1 = matricula.CalcularNotaFinal();
string mensaje1 = matricula.ObtenerMensajeNota(notaFinal1);

// Cálculo con parámetros (sobrecarga)
double notaFinal2 = matricula.CalcularNotaFinal(n1, n2, n3);
string mensaje2 = matricula.ObtenerMensajeNota(notaFinal2);

Console.WriteLine();
Console.WriteLine("===== Resumen de Matricula =====");
Console.WriteLine($"Alumno: {alumno.Nombre}");
Console.WriteLine($"Numero de Cuenta: {alumno.NumeroCuenta}");
Console.WriteLine($"Correo: {alumno.Email}");
Console.WriteLine($"Asignatura: {asignatura.NombreAsignatura}");
Console.WriteLine($"Docente: {asignatura.NombreDocente}");
Console.WriteLine($"Horario: {asignatura.Horario}");

Console.WriteLine();
Console.WriteLine(">>> Calculo 1 (ICalculoNota.CalcularNotaFinal())");
Console.WriteLine($"Nota final: {notaFinal1}");
Console.WriteLine($"Mensaje: {mensaje1}");

Console.WriteLine();
Console.WriteLine(">>> Calculo 2 (CalcularNotaFinal(n1, n2, n3))");
Console.WriteLine($"Nota final: {notaFinal2}");
Console.WriteLine($"Mensaje: {mensaje2}");

// =============== FUNCION PARA LEER NOTAS ==================

double LeerNota(string mensaje, double maximo)
{
    while (true)
    {
        Console.Write(mensaje);
        string entrada = Console.ReadLine();

        try
        {
            double nota = double.Parse(entrada);

            if (nota < 0 || nota > maximo)
            {
                Console.WriteLine($"Error: la nota debe estar entre 0 y {maximo}.");
                continue;
            }

            return nota;
        }
        catch (FormatException)
        {
            Console.WriteLine("Error: debe ingresar solo numeros para las notas.");
        }
    }
}
