using System;
using System.Collections.Generic;
using System.IO;

namespace PuntoDeVentaCS
{
    public class Inventario
    {
        private List<Producto> listaProductos;

        public Inventario()
        {
            listaProductos = new List<Producto>();
        }

        public void AgregarProducto(Producto nuevoProducto)
        {
            if (BuscarProducto(nuevoProducto.Codigo) == null)
            {
                listaProductos.Add(nuevoProducto);
                Console.WriteLine("Producto agregado: " + nuevoProducto.Nombre);
            }
            else
            {
                Console.WriteLine("Error: Ya existe ese código.");
            }
        }

        public void VisualizarInventario()
        {
            Console.WriteLine("Inventario Actual");
            foreach (Producto p in listaProductos)
            {
                Console.WriteLine(p.ToString());
            }
            Console.WriteLine("-------------------------\n");
        }

        public void ModificarProducto(string codigo, string nNom, double nPre, double nSto, string nCat)
        {
            Producto p = BuscarProducto(codigo);
            if (p != null)
            {
                p.Nombre = nNom;
                p.PrecioVenta = nPre;
                p.CantidadStock = nSto;
                p.Categoria = nCat;
                Console.WriteLine("Producto modificado.");
            }
        }

        public void EliminarProducto(string codigo)
        {
            Producto p = BuscarProducto(codigo);
            if (p != null) listaProductos.Remove(p);
        }

        public Producto BuscarProducto(string codigo)
        {
            foreach (Producto p in listaProductos)
            {
                if (p.Codigo == codigo) return p;
            }
            return null;
        }

        public void GuardarDatos()
        {
            try
            {
                using (StreamWriter escritor = new StreamWriter("inventario.txt"))
                {
                    foreach (Producto p in listaProductos)
                    {
                        escritor.WriteLine($"{p.Codigo}|{p.Nombre}|{p.PrecioVenta}|{p.CantidadStock}|{p.Categoria}");
                    }
                }
            }
            catch (Exception) { }
        }

        public void CargarDatos()
        {
            try
            {
                if (File.Exists("inventario.txt"))
                {
                    string[] lineas = File.ReadAllLines("inventario.txt");

                    foreach (string linea in lineas)
                    {
                        string[] datos = linea.Split('|');
                        if (datos.Length == 5)
                        {
                            listaProductos.Add(new Producto(datos[0], datos[1], double.Parse(datos[2]), double.Parse(datos[3]), datos[4]));
                        }
                    }
                }
            }
            catch (Exception) { }
        }

        public void VerHistorialVentas()
        {
            try
            {
                if (!File.Exists("bd_ventas.txt"))
                {
                    Console.WriteLine("No hay ventas registradas.");
                    return;
                }

                Console.WriteLine("Registro de tickets");
                string[] lineas = File.ReadAllLines("bd_ventas.txt");
                foreach (string linea in lineas)
                {
                    string[] datos = linea.Split('|');
                    Console.WriteLine($"Folio: {datos[0]} | Estado: {datos[1],-8} | Fecha: {datos[2]} | Total: ${datos[3]}");
                }
                Console.WriteLine("");
            }
            catch (Exception)
            {
                Console.WriteLine("Error al leer historial.");
            }
        }

        public void ProcesarDevolucionFolio(string folio)
        {
            try
            {
                if (!File.Exists("bd_ventas.txt"))
                {
                    Console.WriteLine("No hay base de datos de ventas.");
                    return;
                }

                List<string> lineasBD = new List<string>();
                bool encontrado = false;
                string[] lineas = File.ReadAllLines("bd_ventas.txt");

                foreach (string linea in lineas)
                {
                    string[] partes = linea.Split('|');

                    if (partes[0] == folio)
                    {
                        encontrado = true;
                        if (partes[1] == "DEVUELTA")
                        {
                            Console.WriteLine("ERROR: Este ticket ya fue devuelto anteriormente.");
                            lineasBD.Add(linea);
                        }
                        else
                        {
                            string[] articulos = partes[4].Split(';');
                            Console.WriteLine("Regresando al inventario:");

                            foreach (string art in articulos)
                            {
                                if (string.IsNullOrEmpty(art)) continue;

                                string[] infoArt = art.Split(',');
                                Producto p = BuscarProducto(infoArt[0]);
                                if (p != null)
                                {
                                    double cantDevuelta = double.Parse(infoArt[1]);
                                    p.CantidadStock += cantDevuelta;
                                    Console.WriteLine($" + {cantDevuelta} de {p.Nombre}");
                                }
                            }

                            string nuevaLinea = $"{partes[0]}|DEVUELTA|{partes[2]}|{partes[3]}|{partes[4]}";
                            lineasBD.Add(nuevaLinea);
                            Console.WriteLine($"Devolución completada. Dinero a regresar: ${partes[3]}");
                        }
                    }
                    else
                    {
                        lineasBD.Add(linea);
                    }
                }

                if (!encontrado)
                {
                    Console.WriteLine("ERROR: Folio no encontrado.");
                }
                else
                {
                    File.WriteAllLines("bd_ventas.txt", lineasBD);
                    GuardarDatos();
                }
            }
            catch (Exception e)
            {
                Console.WriteLine($"❌ Error en devolución: {e.Message}");
            }
        }

        public void GenerarPedidoProveedores(double stockMinimo)
        {
            try
            {
                bool hayFaltantes = false;
                using (StreamWriter escritor = new StreamWriter("pedido_proveedores.txt"))
                {
                    escritor.WriteLine("COMPRAS");
                    foreach (Producto p in listaProductos)
                    {
                        if (p.CantidadStock <= stockMinimo)
                        {
                            escritor.WriteLine($"- URGE: {p.Nombre,-15} | Quedan: {p.CantidadStock:F3}");
                            hayFaltantes = true;
                        }
                    }
                }

                if (hayFaltantes) Console.WriteLine("Reporte generado.");
            }
            catch (Exception) { }
        }
    }
}