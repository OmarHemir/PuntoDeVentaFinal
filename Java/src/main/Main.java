package main;

import java.util.Scanner;

public class Main {
    public static void main(String[] args) {
        Scanner entrada = new Scanner(System.in);
        Inventario miTiendita = new Inventario();
        miTiendita.cargarDatos(); 
        int opcion = 0;

        while (opcion != 10) { 
        	System.out.println("");
            System.out.println("Menu Principal");
            System.out.println("");
            System.out.println("1. Añadir nuevo producto");
            System.out.println("2. Visualizar catálogo");
            System.out.println("3. Modificar producto");
            System.out.println("4. Eliminar producto");
            System.out.println("5. Guardar inventario manualmente");
            System.out.println("6. IR A LA CAJA (Punto de Venta)");
            System.out.println("7. Ver historial de tickets (Folios)");
            System.out.println("8. Devolución por FOLIO");
            System.out.println("9. Generar Pedido a Proveedores");
            System.out.println("10. Salir");
            System.out.print("Elige una opción (1-10): ");
            System.out.println("");
            
            try { 
                opcion = entrada.nextInt();
                entrada.nextLine(); 

                switch (opcion) {
                    case 1:
                        System.out.print("Código: "); String cod = entrada.nextLine();
                        System.out.print("Nombre: "); String nom = entrada.nextLine();
                        System.out.print("Precio: $"); double pre = entrada.nextDouble(); 
                        System.out.print("Stock: "); double sto = entrada.nextDouble(); 
                        entrada.nextLine(); 
                        System.out.print("Categoría: "); String cat = entrada.nextLine();
                        System.out.println("");
                        
                        if (pre >= 0 && sto >= 0) miTiendita.agregarProducto(new Producto(cod, nom, pre, sto, cat));
                        break;
                    case 2: miTiendita.visualizarInventario(); break;
                    case 3:
                        System.out.print("Código a modificar: "); String cM = entrada.nextLine();
                        System.out.print("Nombre: "); String nM = entrada.nextLine();
                        System.out.print("Precio: $"); double pM = entrada.nextDouble();
                        System.out.print("Stock: "); double sM = entrada.nextDouble();
                        entrada.nextLine(); 
                        System.out.print("Categoría: "); String catM = entrada.nextLine();
                        if (pM >= 0 && sM >= 0) miTiendita.modificarProducto(cM, nM, pM, sM, catM);
                        break;
                    case 4:
                        System.out.print("Código a borrar: "); String cE = entrada.nextLine();
                        miTiendita.eliminarProducto(cE);
                        break;
                    case 5: miTiendita.guardarDatos(); break;
                    case 6:
                        System.out.println("Caja");
                        Venta v = new Venta();
                        boolean enCaja = true;
                        while(enCaja) {
                            System.out.print("Código (0 = Cobrar, X = Cancelar): ");
                            String codV = entrada.nextLine();
                            if (codV.equals("0")) {
                                if(v.getTotalVenta() > 0) {
                                    v.mostrarCarrito();
                                    System.out.print("Pago del cliente: ");
                                    System.out.print("");
                                    double pago = entrada.nextDouble(); entrada.nextLine();
                                    if(v.cobrar(pago)) { Ticket.generarYGuardarTicket(v); miTiendita.guardarDatos(); }
                                }
                                enCaja = false;
                            } else if (codV.equalsIgnoreCase("X")) {
                                miTiendita.cargarDatos(); enCaja = false;
                            } else {
                                Producto pV = miTiendita.buscarProducto(codV);
                                if (pV != null) {
                                    System.out.print("Cantidd ");
                                    double cantV = entrada.nextDouble(); entrada.nextLine();
                                    if(cantV > 0) v.agregarAlCarrito(pV, cantV);
                                } else { System.out.println("Este producto no existe."); }
                            }
                        }
                        break;
                    case 7:
                        miTiendita.verHistorialVentas();
                        break;
                    case 8:
                        System.out.println("Devolucion por folio");
                        System.out.print("Ingresa el Folio del ticket (ej. TKT-12345): ");
                        System.out.println("");
                        String folioDev = entrada.nextLine();
                        miTiendita.procesarDevolucionFolio(folioDev);
                        break;
                    case 9:
                        System.out.print("Stock mínimo para pedir: ");
                        System.out.println("");
                        double min = entrada.nextDouble(); entrada.nextLine();
                        miTiendita.generarPedidoProveedores(min);
                        break;
                    case 10:
                        miTiendita.guardarDatos();
                        System.out.println("Hassta Nunca :p");
                        System.out.println("");
                        break;
                }
            } catch (Exception e) {
                System.out.println("Error en la entrada.");
                System.out.println("");
                entrada.nextLine(); 
            }
        }
        entrada.close(); 
    }
}