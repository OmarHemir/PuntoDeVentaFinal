using System;

namespace PuntoDeVentaCS
{
    public class ItemVenta
    {
        public Producto Producto { get; private set; }
        public double Cantidad { get; private set; }
        public double Subtotal { get; private set; }

        public ItemVenta(Producto producto, double cantidad)
        {
            Producto = producto;
            Cantidad = cantidad;
            Subtotal = producto.PrecioVenta * cantidad;
        }

        public override string ToString()
        {
            return $"{Producto.Nombre,-15} | Cantidad: {Cantidad:F3} | Precio: ${Producto.PrecioVenta:F2} | Subtotal: ${Subtotal:F2}";
        }
    }
}