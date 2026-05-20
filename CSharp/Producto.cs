using System;

namespace PuntoDeVentaCS
{
    public class Producto
    {
    
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public double PrecioVenta { get; set; }
        public double CantidadStock { get; set; }
        public string Categoria { get; set; }

        public Producto(string codigo, string nombre, double precioVenta, double cantidadStock, string categoria)
        {
            Codigo = codigo;
            Nombre = nombre;
            PrecioVenta = precioVenta;
            CantidadStock = cantidadStock;
            Categoria = categoria;
        }


        public override string ToString()
        {

            return $"Código: {Codigo} | Nombre: {Nombre,-15} | Precio: ${PrecioVenta:F2} | Stock: {CantidadStock:F3} | Tipo: {Categoria}";
        }
    }
}