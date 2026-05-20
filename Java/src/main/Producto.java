package main;

public class Producto {
    private String codigo; 
    private String nombre;
    private double precioVenta;
    private double cantidadStock; 
    private String categoria; 

    public Producto(String codigo, String nombre, double precioVenta, double cantidadStock, String categoria) {
        this.codigo = codigo;
        this.nombre = nombre;
        this.precioVenta = precioVenta;
        this.cantidadStock = cantidadStock;
        this.categoria = categoria;
    }
  
    public String getCodigo() { return codigo; }
    public void setCodigo(String codigo) { this.codigo = codigo; }

    public String getNombre() { return nombre; }
    public void setNombre(String nombre) { this.nombre = nombre; }

    public double getPrecioVenta() { return precioVenta; }
    public void setPrecioVenta(double precioVenta) { this.precioVenta = precioVenta; }

    public double getCantidadStock() { return cantidadStock; }
    public void setCantidadStock(double cantidadStock) { this.cantidadStock = cantidadStock; }

    public String getCategoria() { return categoria; }
    public void setCategoria(String categoria) { this.categoria = categoria; }
    @Override
    public String toString() {
        return String.format("Código: %s | Nombre: %-15s | Precio: $%.2f | Stock: %.3f | Tipo: %s", 
                             codigo, nombre, precioVenta, cantidadStock, categoria);
    }
}

