using System;

namespace PuntoDeVentaCS
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Inventario miTiendita = new Inventario();
            miTiendita.CargarDatos();
            int opcion = 0;

            while (opcion != 10)
            {
                Console.WriteLine("");
                Console.WriteLine("Menu Principal");
                Console.WriteLine("");
                Console.WriteLine("1. Agregar nuevo producto");
                Console.WriteLine("2. Visualizar catalogo");
                Console.WriteLine("3. Modificar producto");
                Console.WriteLine("4. Eliminar producto");
                Console.WriteLine("5. Guardar inventario manualmente");
                Console.WriteLine("6. IR A LA CAJA (Punto de Venta)");
                Console.WriteLine("7. Ver historial de tickets (Folios)");
                Console.WriteLine("8. Devolucion por FOLIO");
                Console.WriteLine("9. Generar Pedido a Proveedores");
                Console.WriteLine("10. Salir");
                Console.Write("Elige una opcion (1-10): ");
                Console.WriteLine("");

                try
                {
                    // El ?? "0" evita las rayitas verdes diciendo "si no escriben nada, pon un 0"
                    opcion = int.Parse(Console.ReadLine() ?? "0");

                    switch (opcion)
                    {
                        case 1:
                            Console.Write("Codigo: "); string cod = Console.ReadLine() ?? "";
                            Console.Write("Nombre: "); string nom = Console.ReadLine() ?? "";
                            Console.Write("Precio: $"); double pre = double.Parse(Console.ReadLine() ?? "0");
                            Console.Write("Stock: "); double sto = double.Parse(Console.ReadLine() ?? "0");
                            Console.Write("Categoria: "); string cat = Console.ReadLine() ?? "";
                            Console.WriteLine("");

                            if (pre >= 0 && sto >= 0) miTiendita.AgregarProducto(new Producto(cod, nom, pre, sto, cat));
                            break;

                        case 2:
                            miTiendita.VisualizarInventario();
                            break;

                        case 3:
                            Console.Write("Codigo a modificar: "); string cM = Console.ReadLine() ?? "";
                            Console.Write("Nombre: "); string nM = Console.ReadLine() ?? "";
                            Console.Write("Precio: $"); double pM = double.Parse(Console.ReadLine() ?? "0");
                            Console.Write("Stock: "); double sM = double.Parse(Console.ReadLine() ?? "0");
                            Console.Write("Categoria: "); string catM = Console.ReadLine() ?? "";

                            if (pM >= 0 && sM >= 0) miTiendita.ModificarProducto(cM, nM, pM, sM, catM);
                            break;

                        case 4:
                            Console.Write("Codigo a borrar: "); string cE = Console.ReadLine() ?? "";
                            miTiendita.EliminarProducto(cE);
                            break;

                        case 5:
                            miTiendita.GuardarDatos();
                            break;

                        case 6:
                            Console.WriteLine("Caja");
                            Venta v = new Venta();
                            bool enCaja = true;

                            while (enCaja)
                            {
                                Console.Write("Codigo (0 = Cobrar, X = Cancelar): ");
                                string codV = Console.ReadLine() ?? "";

                                if (codV == "0")
                                {
                                    if (v.TotalVenta > 0)
                                    {
                                        v.MostrarCarrito();
                                        Console.Write("Pago del cliente: ");
                                        Console.WriteLine("");
                                        double pago = double.Parse(Console.ReadLine() ?? "0");

                                        if (v.Cobrar(pago))
                                        {
                                            Ticket.GenerarYGuardarTicket(v);
                                            miTiendita.GuardarDatos();
                                        }
                                    }
                                    enCaja = false;
                                }
                                else if (codV.ToUpper() == "X")
                                {
                                    miTiendita.CargarDatos();
                                    enCaja = false;
                                }
                                else
                                {
                                    Producto pV = miTiendita.BuscarProducto(codV);
                                    if (pV != null)
                                    {
                                        Console.Write("Cantidad: ");
                                        double cantV = double.Parse(Console.ReadLine() ?? "0");
                                        if (cantV > 0) v.AgregarAlCarrito(pV, cantV);
                                    }
                                    else
                                    {
                                        Console.WriteLine("Este producto no existe.");
                                    }
                                }
                            }
                            break;

                        case 7:
                            miTiendita.VerHistorialVentas();
                            break;

                        case 8:
                            Console.WriteLine("Devolucion por folio");
                            Console.Write("Ingresa el Folio del ticket (ej. TKT-12345): ");
                            Console.WriteLine("");
                            string folioDev = Console.ReadLine() ?? "";
                            miTiendita.ProcesarDevolucionFolio(folioDev);
                            break;

                        case 9:
                            Console.Write("Stock minimo para pedir: ");
                            Console.WriteLine("");
                            double min = double.Parse(Console.ReadLine() ?? "0");
                            miTiendita.GenerarPedidoProveedores(min);
                            break;

                        case 10:
                            miTiendita.GuardarDatos();
                            Console.WriteLine("Hasta Nunca :p");
                            Console.WriteLine("");
                            break;
                    }
                }
                catch (Exception)
                {
                    Console.WriteLine("Error en la entrada. Revisa los datos escritos.");
                    Console.WriteLine("");
                }
            }
        }
    }
}