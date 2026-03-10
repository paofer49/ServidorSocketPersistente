using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Collections.Generic;

class Estudiante
{
    public string Nombre { get; set; }
    public int Edad { get; set; }
    public string Carrera { get; set; }
}

class Program
{
    static string archivo = "estudiantes.json";

    static void Main()
    {
        TcpListener servidor = new TcpListener(IPAddress.Any, 5010);
        servidor.Start();

        Console.WriteLine("Servidor iniciado en puerto 5010...");

        MostrarEstudiantes();

        while (true)
        {
            TcpClient cliente = servidor.AcceptTcpClient();
            NetworkStream stream = cliente.GetStream();

            StreamReader reader = new StreamReader(stream);
            StreamWriter writer = new StreamWriter(stream) { AutoFlush = true };

            string json = reader.ReadLine();

            try
            {
                Estudiante est = JsonSerializer.Deserialize<Estudiante>(json);

                if (Validar(est))
                {
                    GuardarEstudiante(est);
                    writer.WriteLine("Estudiante guardado correctamente");

                    MostrarEstudiantes();
                }
                else
                {
                    writer.WriteLine("Datos inválidos");
                }
            }
            catch
            {
                writer.WriteLine("Error al procesar JSON");
            }

            cliente.Close();
        }
    }

    static bool Validar(Estudiante e)
    {
        if (string.IsNullOrWhiteSpace(e.Nombre)) return false;
        if (e.Edad <= 0) return false;
        if (string.IsNullOrWhiteSpace(e.Carrera)) return false;

        return true;
    }

    static void GuardarEstudiante(Estudiante e)
    {
        List<Estudiante> lista = new List<Estudiante>();

        if (File.Exists(archivo))
        {
            string contenido = File.ReadAllText(archivo);
            if (!string.IsNullOrWhiteSpace(contenido))
            {
                lista = JsonSerializer.Deserialize<List<Estudiante>>(contenido);
            }
        }

        lista.Add(e);

        string nuevoJson = JsonSerializer.Serialize(lista, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(archivo, nuevoJson);
    }

    static void MostrarEstudiantes()
    {
        Console.WriteLine("\n--- Estudiantes guardados ---");

        if (File.Exists(archivo))
        {
            string contenido = File.ReadAllText(archivo);

            if (!string.IsNullOrWhiteSpace(contenido))
            {
                List<Estudiante> lista = JsonSerializer.Deserialize<List<Estudiante>>(contenido);

                foreach (var e in lista)
                {
                    Console.WriteLine($"Nombre: {e.Nombre} | Edad: {e.Edad} | Carrera: {e.Carrera}");
                }
            }
        }

        Console.WriteLine("-----------------------------\n");
    }
}
