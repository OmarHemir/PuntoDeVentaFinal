package main;

import java.io.FileWriter;
import java.io.PrintWriter;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;

public class Ticket {
    
    public static void generarYGuardarTicket(Venta ventaConfirmada) {
        try {
            FileWriter archivo = new FileWriter("historial_ventas.txt", true);
            PrintWriter escritor = new PrintWriter(archivo);
            LocalDateTime ahora = LocalDateTime.now();
            DateTimeFormatter formato = DateTimeFormatter.ofPattern("dd-MM-yyyy HH:mm:ss");
            String fechaHora = ahora.format(formato);
            
            escritor.println("========================================");
            escritor.println("          ABARROTES DOÑA PELOS          ");
            escritor.println("========================================");
            escritor.println("Folio: " + ventaConfirmada.getFolio());
            escritor.println("Fecha: " + fechaHora);
            escritor.println("");
            
            StringBuilder datosBD = new StringBuilder();
            
            for (ItemVenta item : ventaConfirmada.getCarrito()) {
                escritor.printf("%.2f | %-15s | $%.2f | $%.2f%n", 
                        item.getCantidad(), item.getProducto().getNombre(), 
                        item.getProducto().getPrecioVenta(), item.getSubtotal());
                        

                datosBD.append(item.getProducto().getCodigo()).append(",").append(item.getCantidad()).append(";");
            }
            
            escritor.println("");
            escritor.printf("TOTAL A PAGAR: $%.2f%n", ventaConfirmada.getTotalVenta());
            escritor.println(""); 
            escritor.close();
           
            FileWriter archivoBD = new FileWriter("bd_ventas.txt", true);
            PrintWriter escritorBD = new PrintWriter(archivoBD);
            escritorBD.println(ventaConfirmada.getFolio() + "|ACTIVA|" + fechaHora + "|" + ventaConfirmada.getTotalVenta() + "|" + datosBD.toString());
            escritorBD.close();
            
            System.out.println("Ticket [" + ventaConfirmada.getFolio() + "] generado y guardado.");
            
        } catch (Exception e) {
            System.out.println("Error al imprimir el ticket: " + e.getMessage());
        }
    }
}

