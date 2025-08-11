using System;
using System.Diagnostics;
using System.IO;
using SkiaSharp;

class Program
{
    static void Main()
    {
        Console.WriteLine("Registro de Cheque y Factura");

        Console.Write("No. Cheque: ");
        string noCheque = Console.ReadLine() ?? "";

        Console.Write("Concepto de Pago: ");
        string conceptoPago = Console.ReadLine() ?? "";

        Console.Write("ID Cliente (Cédula): ");
        string idCliente = Console.ReadLine() ?? "";

        Console.Write("Fecha de Pago (yyyy-mm-dd): ");
        DateTime fechaPago;
        while (!DateTime.TryParse(Console.ReadLine(), out fechaPago))
        {
            Console.Write("Fecha inválida. Intente (yyyy-mm-dd): ");
        }

        Console.Write("Monto (Número): ");
        string montoNumero = Console.ReadLine() ?? "";

        Console.Write("Monto (Letra): ");
        string montoLetra = Console.ReadLine() ?? "";

        Console.Write("Factura Pagada (Sí/No): ");
        string facturaPagada = Console.ReadLine() ?? "";

        // Carpeta para guardar las facturas (imágenes)
        string carpetaFacturas = @"C:\Users\May\FacturasDigitalizadas";
        if (!Directory.Exists(carpetaFacturas))
            Directory.CreateDirectory(carpetaFacturas);

        // Nombre único para la imagen
        string nombreArchivo = $"{idCliente}_{DateTime.Now:yyyyMMddHHmmss}.png";
        string rutaImagen = Path.Combine(carpetaFacturas, nombreArchivo);

        CrearFacturaImagen(rutaImagen, noCheque, conceptoPago, idCliente, fechaPago, montoNumero, montoLetra, facturaPagada);

        Console.WriteLine($"Factura guardada en: {rutaImagen}");

        // Ejecutar AppB para mostrar factura (le pasamos el idCliente)
        string rutaAppB = @"C:\Users\May\Desktop\Asigancio 8b\AppB\bin\Debug\net9.0\AppB.dll";

        try
        {
            ProcessStartInfo psi = new ProcessStartInfo
            {
                FileName = "dotnet",
                Arguments = $"\"{rutaAppB}\" {idCliente}",
                UseShellExecute = false
            };
            Process.Start(psi);
            Console.WriteLine("Cheque registrado correctamente. Abriendo factura...");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error al abrir AppB: " + ex.Message);
        }
    }

    static void CrearFacturaImagen(string ruta, string noCheque, string conceptoPago, string idCliente,
        DateTime fechaPago, string montoNumero, string montoLetra, string facturaPagada)
    {
        int ancho = 700;
        int alto = 450;

        using var bitmap = new SKBitmap(ancho, alto);
        using var canvas = new SKCanvas(bitmap);

        // Fondo blanco
        canvas.Clear(SKColors.White);

        // Configurar pinceles y fuentes
        var paintTitulo = new SKPaint
        {
            Color = SKColors.Black,
            TextSize = 36,
            IsAntialias = true,
            Typeface = SKTypeface.FromFamilyName("Arial", SKFontStyle.Bold)
        };

        var paintTexto = new SKPaint
        {
            Color = SKColors.Black,
            TextSize = 18,
            IsAntialias = true,
            Typeface = SKTypeface.FromFamilyName("Arial", SKFontStyle.Normal)
        };

        // Dibujar título
        canvas.DrawText("FACTURA", 280, 50, paintTitulo);

        int y = 100;
        int saltoLinea = 40;

        canvas.DrawText($"No. Cheque: {noCheque}", 40, y, paintTexto); y += saltoLinea;
        canvas.DrawText($"Concepto de Pago: {conceptoPago}", 40, y, paintTexto); y += saltoLinea;
        canvas.DrawText($"ID Cliente: {idCliente}", 40, y, paintTexto); y += saltoLinea;
        canvas.DrawText($"Fecha de Pago: {fechaPago:yyyy-MM-dd}", 40, y, paintTexto); y += saltoLinea;
        canvas.DrawText($"Monto (Número): {montoNumero}", 40, y, paintTexto); y += saltoLinea;
        canvas.DrawText($"Monto (Letra): {montoLetra}", 40, y, paintTexto); y += saltoLinea;
        canvas.DrawText($"Factura Pagada: {facturaPagada}", 40, y, paintTexto); y += saltoLinea;

        // Pie de página en gris
        var paintPie = new SKPaint
        {
            Color = SKColors.Gray,
            TextSize = 16,
            IsAntialias = true,
            Typeface = SKTypeface.FromFamilyName("Arial", SKFontStyle.Normal)
        };

        canvas.DrawText("Gracias por su preferencia.", 220, alto - 40, paintPie);

        // Guardar imagen PNG
        using var image = SKImage.FromBitmap(bitmap);
        using var data = image.Encode(SKEncodedImageFormat.Png, 100);
        using var stream = File.OpenWrite(ruta);
        data.SaveTo(stream);
    }
}
