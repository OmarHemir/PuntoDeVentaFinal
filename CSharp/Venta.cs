using System;
using System.Collections.Generic;

namespace PuntoDeVentaCS
{
    public class Venta
    {
      
        public string Folio { get; private set; }
        public List<ItemVenta> Carrito { get; private set; }
        public double TotalVenta { get; private set; }

        public Venta()
        {
         
            Folio = "TKT-" + DateTimeOffset.Now.ToUnixTimeMilliseconds();
            Carrito = new List<ItemVenta>();
            TotalVenta = 0.0;
        }

        public bool AgregarAlCarrito(Producto prod, double cantidadComprada)
        {
            if (prod.CantidadStock >= cantidadComprada)
            {
                ItemVenta nuevoItem = new ItemVenta(prod, cantidadComprada);
                Carrito.Add(nuevoItem);

              
                TotalVenta += nuevoItem.Subtotal;

                prod.CantidadStock -= cantidadComprada;
                Console.WriteLine("Agregado: " + nuevoItem.ToString());
                return true;
            }
            else
            {
        
                Console.WriteLine($"ERROR: Stock insuficiente. Solo quedan {prod.CantidadStock} de {prod.Nombre}");
                return false;
            }
        }

        public void MostrarCarrito()
        {
            Console.WriteLine("Carrito de Compras");
            Console.WriteLine("Folio de ticket: " + Folio);

            
            if (Carrito.Count == 0)
            {
                Console.WriteLine("El carrito está vacío.");
                return;
            }

            foreach (ItemVenta item in Carrito)
            {
                Console.WriteLine(item.ToString());
            }

            Console.WriteLine("");
            Console.WriteLine($"TOTAL A PAGAR: ${TotalVenta:F2}");
            Console.WriteLine("");
        }

        public bool Cobrar(double dineroRecibido)
        {
            if (Carrito.Count == 0)
            {
                Console.WriteLine("No hay nada que cobrar.");
                return false;
            }

            if (dineroRecibido >= TotalVenta)
            {
                double cambio = dineroRecibido - TotalVenta;
                Console.WriteLine("Pago Recibido");
                Console.WriteLine($"Total:    ${TotalVenta:F2}");
                Console.WriteLine($"Pagó con: ${dineroRecibido:F2}");
                Console.WriteLine($"Cambio:   ${cambio:F2}");
                return true;
            }
            else
            {
                Console.WriteLine($"ERROR: Dinero insuficiente. Faltan ${(TotalVenta - dineroRecibido):F2}");
                return false;
            }
        }
    }
}