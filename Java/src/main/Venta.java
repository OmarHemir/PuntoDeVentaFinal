package main;

import java.util.ArrayList;

public class Venta {
    private String folio;
    private ArrayList<ItemVenta> carrito;
    private double totalVenta;

    public Venta() {
 
        this.folio = "TKT-" + System.currentTimeMillis();
        this.carrito = new ArrayList<>();
        this.totalVenta = 0.0;
    }

    public String getFolio() { return folio; }
    public ArrayList<ItemVenta> getCarrito() { return carrito; }
    public double getTotalVenta() { return totalVenta; }

    public boolean agregarAlCarrito(Producto prod, double cantidadComprada) {
        if (prod.getCantidadStock() >= cantidadComprada) {
            ItemVenta nuevoItem = new ItemVenta(prod, cantidadComprada);
            carrito.add(nuevoItem);
            totalVenta += nuevoItem.getSubtotal();
            prod.setCantidadStock(prod.getCantidadStock() - cantidadComprada);
            System.out.println("Agregado: " + nuevoItem.toString());
            return true;
        } else {
            System.out.println("ERROR: Stock insuficiente. Solo quedan " + prod.getCantidadStock() + " de " + prod.getNombre());
            return false;
        }
    }

    public void mostrarCarrito() {
        System.out.println("Carrito de Compras");
        System.out.println("Folio de ticket: " + folio);
        if (carrito.isEmpty()) {
            System.out.println("El carrito está vacío.");
            return;
        }
        for (ItemVenta item : carrito) {
            System.out.println(item.toString());
        }
        System.out.println("");
        System.out.printf("TOTAL A PAGAR: $%.2f\n", totalVenta);
        System.out.println("");
    }

    public boolean cobrar(double dineroRecibido) {
        if (carrito.isEmpty()) {
            System.out.println("No hay nada que cobrar.");
            return false;
        }
        if (dineroRecibido >= totalVenta) {
            double cambio = dineroRecibido - totalVenta;
            System.out.println("Pago Recibido");
            System.out.printf("Total:    $%.2f\n", totalVenta);
            System.out.printf("Pagó con: $%.2f\n", dineroRecibido);
            System.out.printf("Cambio:   $%.2f\n", cambio);
            return true; 
        } else {
            System.out.println("ERROR: Dinero insuficiente. Faltan $" + (totalVenta - dineroRecibido));
            return false; 
        }
    }
}

