using System;
using System.Globalization;

class Program
{
    static void Main()
    {
        CultureInfo cultura = new CultureInfo("es-ES");

        Console.Write("Introduce tu nombre completo: ");
        string nombreCompleto = Console.ReadLine();



        int espacio = nombreCompleto.IndexOf(" ");
        string nombre = espacio > 0 ? nombreCompleto.Substring(0, espacio) : nombreCompleto;
        string apellidos = espacio > 0 ? nombreCompleto.Substring(espacio + 1) : "";



        DateTime fechaNacimiento;
        while (true)
        {
            Console.Write("Introduce tu fecha de nacimiento (dd/mm/aaaa): ");
            string input = Console.ReadLine();

            if (DateTime.TryParse(input, cultura, DateTimeStyles.None, out fechaNacimiento))
            {
                if (fechaNacimiento > DateTime.Now)
                {
                    Console.WriteLine("La fecha no puede estar en el futuro.");
                }
                else
                {
                    break;
                }
            }
            else
            {
                Console.WriteLine("Formato inválido. Inténtalo de nuevo.");
            }
        }



        DateTime hoy = DateTime.Now;


        int edad = hoy.Year - fechaNacimiento.Year;
        if (hoy < fechaNacimiento.AddYears(edad))
        {
            edad--;
        }

        DateTime proximoCumple = new DateTime(hoy.Year, fechaNacimiento.Month, fechaNacimiento.Day);
        if (proximoCumple < hoy)
        {
            proximoCumple = proximoCumple.AddYears(1);
        }


        int diasRestantes = (proximoCumple - hoy).Days;


        string signo = ObtenerSigno(fechaNacimiento.Day, fechaNacimiento.Month);

        Console.WriteLine("\n--- INFORME ---");

        Console.WriteLine($"Nombre: {nombre}");
        Console.WriteLine($"Apellidos: {apellidos}");
        Console.WriteLine($"Edad: {edad} años");
        Console.WriteLine($"Signo del zodiaco: {signo}");



        if (diasRestantes == 0)
        {
            Console.WriteLine("Feliz cumpleaños");
        }
        else
        {
            Console.WriteLine($"Días hasta tu cumpleaños: {diasRestantes}");
        }

        Console.WriteLine($"Fecha de nacimiento: {fechaNacimiento.ToString("D", cultura)}");
    }




    static string ObtenerSigno(int dia, int mes)
    {
        if ((mes == 3 && dia >= 21) || (mes == 4 && dia <= 19)) return "Aries";
        if ((mes == 4 && dia >= 20) || (mes == 5 && dia <= 20)) return "Tauro";
        if ((mes == 5 && dia >= 21) || (mes == 6 && dia <= 20)) return "Géminis";
        if ((mes == 6 && dia >= 21) || (mes == 7 && dia <= 22)) return "Cáncer";
        if ((mes == 7 && dia >= 23) || (mes == 8 && dia <= 22)) return "Leo";
        if ((mes == 8 && dia >= 23) || (mes == 9 && dia <= 22)) return "Virgo";
        if ((mes == 9 && dia >= 23) || (mes == 10 && dia <= 22)) return "Libra";
        if ((mes == 10 && dia >= 23) || (mes == 11 && dia <= 21)) return "Escorpio";
        if ((mes == 11 && dia >= 22) || (mes == 12 && dia <= 21)) return "Sagitario";
        if ((mes == 12 && dia >= 22) || (mes == 1 && dia <= 19)) return "Capricornio";
        if ((mes == 1 && dia >= 20) || (mes == 2 && dia <= 18)) return "Acuario";
        return "Piscis";
    }
}
