using System;
using System.Diagnostics;
using System.IO;
using System.Linq;

class Program
{
    static void Main(string[] args)
    {
        if (args.Length == 0)
        {
            Console.WriteLine("Debe proporcionar la cédula o prefijo del cliente como parámetro.");
            return;
        }

        string prefijo = args[0];
        string carpetaFacturas = @"C:\Users\May\FacturasDigitalizadas";

        if (!Directory.Exists(carpetaFacturas))
        {
            Console.WriteLine("La carpeta de facturas no existe.");
            return;
        }

        // Buscar todos los archivos PNG que empiecen con el prefijo
        var archivos = Directory.GetFiles(carpetaFacturas, $"{prefijo}*.png");

        if (archivos.Length == 0)
        {
            Console.WriteLine("No se encontraron facturas para la cédula o prefijo proporcionado.");
            return;
        }

        Console.WriteLine($"Se encontraron {archivos.Length} factura(s) para el prefijo \"{prefijo}\":");

        foreach (var archivo in archivos)
        {
            Console.WriteLine("Abriendo: " + Path.GetFileName(archivo));
            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = archivo,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error al abrir la factura: " + ex.Message);
            }
        }
    }
}