using System;
using System.IO;
using System.Text;

namespace PuntoDeVentaCS
{
    public class Ticket
    {
        public static void GenerarYGuardarTicket(Venta ventaConfirmada)
        {
            try
            {
       
                string fechaHora = DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss");
                StringBuilder datosBD = new StringBuilder();

                
                using (StreamWriter escritor = new StreamWriter("historial_ventas.txt", true))
                {
                    escritor.WriteLine("========================================");
                    escritor.WriteLine("          ABARROTES DOÑA PELOS          ");
                    escritor.WriteLine("========================================");
                    escritor.WriteLine($"Folio: {ventaConfirmada.Folio}");
                    escritor.WriteLine($"Fecha: {fechaHora}");
                    escritor.WriteLine("");

                    foreach (ItemVenta item in ventaConfirmada.Carrito)
                    {
                        escritor.WriteLine($"{item.Cantidad:F2} | {item.Producto.Nombre,-15} | ${item.Producto.PrecioVenta:F2} | ${item.Subtotal:F2}");

                        
                        datosBD.Append($"{item.Producto.Codigo},{item.Cantidad};");
                    }

                    escritor.WriteLine("");
                    escritor.WriteLine($"TOTAL A PAGAR: ${ventaConfirmada.TotalVenta:F2}");
                    escritor.WriteLine("");
                }

              
                string lineaBD = $"{ventaConfirmada.Folio}|ACTIVA|{fechaHora}|{ventaConfirmada.TotalVenta}|{datosBD}\n";
                File.AppendAllText("bd_ventas.txt", lineaBD);

                Console.WriteLine($"Ticket [{ventaConfirmada.Folio}] generado y guardado.");
            }
            catch (Exception e)
            {
                Console.WriteLine($"Error al imprimir el ticket: {e.Message}");
            }
        }
    }
}