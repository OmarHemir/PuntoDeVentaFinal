package main;

public class ItemVenta {
    private Producto producto;
    private double cantidad;
    private double subtotal;

    public ItemVenta(Producto producto, double cantidad) {
        this.producto = producto;
        this.cantidad = cantidad;

        this.subtotal = producto.getPrecioVenta() * cantidad;
    }

    public Producto getProducto() { return producto; }
    public double getCantidad() { return cantidad; }
    public double getSubtotal() { return subtotal; }
    @Override
    public String toString() {
        return String.format("%-15s | Cantidad: %.3f | Precio: $%.2f | Subtotal: $%.2f", 
                producto.getNombre(), cantidad, producto.getPrecioVenta(), subtotal);
    }
}

