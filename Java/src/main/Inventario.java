package main;

import java.util.ArrayList;
import java.io.File;
import java.io.FileWriter;
import java.io.PrintWriter;
import java.util.Scanner;

public class Inventario {
    
    private ArrayList<Producto> listaProductos;

    public Inventario() { this.listaProductos = new ArrayList<>(); }

    public void agregarProducto(Producto nuevoProducto) {
        if(buscarProducto(nuevoProducto.getCodigo()) == null) {
            listaProductos.add(nuevoProducto);
            System.out.println("Producto agregado: " + nuevoProducto.getNombre());
        } else {
            System.out.println("Error: Ya existe ese código.");
        }
    }

    public void visualizarInventario() {
        System.out.println("Inventario Actual");
        for (Producto p : listaProductos) System.out.println(p.toString());
        System.out.println("-------------------------\n");
    }

    public void modificarProducto(String codigo, String nNom, double nPre, double nSto, String nCat) {
        Producto p = buscarProducto(codigo);
        if (p != null) {
            p.setNombre(nNom); p.setPrecioVenta(nPre); p.setCantidadStock(nSto); p.setCategoria(nCat);
            System.out.println("Producto modificado.");
        }
    }

    public void eliminarProducto(String codigo) {
        Producto p = buscarProducto(codigo);
        if (p != null) listaProductos.remove(p);
    }

    public Producto buscarProducto(String codigo) {
        for (Producto p : listaProductos) if (p.getCodigo().equals(codigo)) return p;
        return null;
    }

    public void guardarDatos() {
        try {
            PrintWriter escritor = new PrintWriter(new FileWriter("inventario.txt"));
            for (Producto p : listaProductos) escritor.println(p.getCodigo() + "|" + p.getNombre() + "|" + p.getPrecioVenta() + "|" + p.getCantidadStock() + "|" + p.getCategoria());
            escritor.close();
        } catch (Exception e) { }
    }

    public void cargarDatos() {
        try {
            File archivo = new File("inventario.txt");
            if (archivo.exists()) {
                Scanner lector = new Scanner(archivo);
                while (lector.hasNextLine()) {
                    String[] datos = lector.nextLine().split("\\|"); 
                    if(datos.length == 5) listaProductos.add(new Producto(datos[0], datos[1], Double.parseDouble(datos[2]), Double.parseDouble(datos[3]), datos[4]));
                }
                lector.close();
            }
        } catch (Exception e) { }
    }

    public void verHistorialVentas() {
        try {
            File archivo = new File("bd_ventas.txt");
            if (!archivo.exists()) { System.out.println("No hay ventas registradas."); return; }
            
            Scanner lector = new Scanner(archivo);
            System.out.println("Registro de tickets");
            while(lector.hasNextLine()) {
                String[] datos = lector.nextLine().split("\\|");
                System.out.printf("Folio: %s | Estado: %-8s | Fecha: %s | Total: $%s%n", datos[0], datos[1], datos[2], datos[3]);
            }
            lector.close();
            System.out.println("");
        } catch (Exception e) { System.out.println("Error al leer historial."); }
    }

    public void procesarDevolucionFolio(String folio) {
        try {
            File archivo = new File("bd_ventas.txt");
            if (!archivo.exists()) { System.out.println("No hay base de datos de ventas."); return; }
            
            ArrayList<String> lineasBD = new ArrayList<>();
            Scanner lector = new Scanner(archivo);
            boolean encontrado = false;
            
            while (lector.hasNextLine()) {
                String linea = lector.nextLine();
                String[] partes = linea.split("\\|");
                
                if (partes[0].equals(folio)) {
                    encontrado = true;
                    if (partes[1].equals("DEVUELTA")) {
                        System.out.println("ERROR: Este ticket ya fue devuelto anteriormente.");
                        lineasBD.add(linea); 
                    } else {
                        String[] articulos = partes[4].split(";");
                        System.out.println("Regresando al inventario:");
                        for (String art : articulos) {
                            if (art.isEmpty()) continue;
                            String[] infoArt = art.split(",");
                            Producto p = buscarProducto(infoArt[0]);
                            if (p != null) {
                                double cantDevuelta = Double.parseDouble(infoArt[1]);
                                p.setCantidadStock(p.getCantidadStock() + cantDevuelta);
                                System.out.println(" + " + cantDevuelta + " de " + p.getNombre());
                            }
                        }
                        linea = partes[0] + "|DEVUELTA|" + partes[2] + "|" + partes[3] + "|" + partes[4];
                        lineasBD.add(linea);
                        System.out.println("Devolución completada. Dinero a regresar: $" + partes[3]);
                    }
                } else {
                    lineasBD.add(linea); 
                }
            }
            lector.close();
            
            if (!encontrado) {
                System.out.println("ERROR: Folio no encontrado.");
            } else {         
                PrintWriter escritorBD = new PrintWriter(new FileWriter(archivo));
                for (String l : lineasBD) escritorBD.println(l);
                escritorBD.close();
                guardarDatos(); 
            }
            
        } catch (Exception e) { System.out.println("❌ Error en devolución: " + e.getMessage()); }
    }

    public void generarPedidoProveedores(double stockMinimo) {
 
        try {
            PrintWriter escritor = new PrintWriter(new FileWriter("pedido_proveedores.txt"));
            boolean hayFaltantes = false;
            escritor.println("COMPRAS");
            for (Producto p : listaProductos) {
                if (p.getCantidadStock() <= stockMinimo) {
                    escritor.printf("- URGE: %-15s | Quedan: %.3f%n", p.getNombre(), p.getCantidadStock());
                    hayFaltantes = true;
                }
            }
            escritor.close();
            if(hayFaltantes) System.out.println("Reporte generado.");
        } catch (Exception e) { }
    }
}

