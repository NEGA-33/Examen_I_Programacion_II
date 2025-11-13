public class Matricula : ICalculoNota
{
    public Alumno Alumno { get; set; }
    public Asignatura Asignatura { get; set; }
    public List<double> NotasParciales { get; set; }

    public Matricula(Alumno alumno, Asignatura asignatura)
    {
        Alumno = alumno;
        Asignatura = asignatura;
        NotasParciales = new List<double>();
    }

    public double CalcularNotaFinal()
    {
        double suma = 0;

        foreach (double nota in NotasParciales)
        {
            suma += nota;
        }

        return suma;
    }

    public double CalcularNotaFinal(double n1, double n2, double n3)
    {
        return n1 + n2 + n3;
    }

    public string ObtenerMensajeNota(double notaFinal)
    {
        if (notaFinal <= 59)
            return "Reprobado";
        else if (notaFinal <= 79)
            return "Bueno";
        else if (notaFinal <= 89)
            return "Muy Bueno";
        else
            return "Sobresaliente";
    }

    public void ValidarNotas(double n1, double n2, double n3)
    {
        // Validar rangos individuales
        if (n1 + n2 > 60)
        {
            throw new ArgumentException("La suma del primer y segundo parcial no puede ser mayor a 60.");
        }

        if (n3 > 40)
        {
            throw new ArgumentException("La nota del tercer parcial no puede ser mayor a 40.");
        }
    }
}
