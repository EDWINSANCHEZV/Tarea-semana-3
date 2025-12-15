using System;

class Estudiante
{
    // Atributos de la clase
    public int Id;
    public string Nombres;
    public string Apellidos;
    public string Direccion;
    public string[] Telefonos;

    // Método para mostrar los datos del estudiante
    public void MostrarDatos()
    {
        Console.WriteLine("ID: " + Id);
        Console.WriteLine("Nombres: " + Nombres);
        Console.WriteLine("Apellidos: " + Apellidos);
        Console.WriteLine("Dirección: " + Direccion);

        Console.WriteLine("Teléfonos:");
        for (int i = 0; i < Telefonos.Length; i++)
        {
            Console.WriteLine("Teléfono " + (i + 1) + ": " + Telefonos[i]);
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        // Creación del objeto estudiante
        Estudiante estudiante = new Estudiante();

        // Ingreso de datos
        Console.Write("Ingrese el ID: ");
        estudiante.Id = int.Parse(Console.ReadLine());

        Console.Write("Ingrese los nombres: ");
        estudiante.Nombres = Console.ReadLine();

        Console.Write("Ingrese los apellidos: ");
        estudiante.Apellidos = Console.ReadLine();

        Console.Write("Ingrese la dirección: ");
        estudiante.Direccion = Console.ReadLine();

        // Inicialización del array de teléfonos
        estudiante.Telefonos = new string[3];

        for (int i = 0; i < estudiante.Telefonos.Length; i++)
        {
            Console.Write("Ingrese el teléfono " + (i + 1) + ": ");
            estudiante.Telefonos[i] = Console.ReadLine();
        }

        // Mostrar datos ingresados
        Console.WriteLine("\n--- DATOS DEL ESTUDIANTE ---");
        estudiante.MostrarDatos();
    }
}