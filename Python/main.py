
# -*- coding: utf-8 -*-
from inventario import Inventario
from producto import Producto
from venta import Venta
from ticket import Ticket

def main():
    mi_tiendita = Inventario()
    mi_tiendita.cargar_datos()
    opcion = 0

    while opcion != 10:
        print("")
        print("Menu Principal")
        print("")
        print("1. Agregar nuevo producto")
        print("2. Visualizar catalogo")
        print("3. Modificar prodcto")
        print("4. Eliminar producto")
        print("5. Guardar inventario manualmente")
        print("6. IR A LA CAJA (Punto de Venta)")
        print("7. Ver historial de tickets (Folios)")
        print("8. Devolucion por FOLIO")
        print("9. Generar Pedido a Proveedores")
        print("10. Salir")
        
        try:
            print("Elige una opcion (1-10): ", end="")
            opcion = int(input())
            
            if opcion == 1:
                cod = input("Codigo: ")
                nom = input("Nombre: ")
                pre = float(input("Precio: $"))
                sto = float(input("Stock: "))
                cat = input("Categoria: ")
                print("")
                
                if pre >= 0 and sto >= 0:
                    mi_tiendita.agregar_producto(Producto(cod, nom, pre, sto, cat))
                    
            elif opcion == 2:
                mi_tiendita.visualizar_inventario()
                
            elif opcion == 3:
                cM = input("Codigo a modificar: ")
                nM = input("Nombre: ")
                pM = float(input("Precio: $"))
                sM = float(input("Stock: "))
                catM = input("Categoria: ")
                if pM >= 0 and sM >= 0:
                    mi_tiendita.modificar_producto(cM, nM, pM, sM, catM)
                    
            elif opcion == 4:
                cE = input("Codigo a borrar: ")
                mi_tiendita.eliminar_producto(cE)
                    
            elif opcion == 5:
                mi_tiendita.guardar_datos()
                    
            elif opcion == 6:
                print("Caja")
                v = Venta()
                en_caja = True
                while en_caja:
                    codV = input("Codigo (0 = Cobrar, X = Cancelar): ")
                    if codV == "0":
                        if v.get_total_venta() > 0:
                            v.mostrar_carrito()
                            print("Pago del cliente: ", end="")
                            print("")
                            pago = float(input())
                            if v.cobrar(pago):
                                Ticket.generar_y_guardar_ticket(v)
                                mi_tiendita.guardar_datos()
                        en_caja = False
                    elif codV.upper() == "X":
                        mi_tiendita.cargar_datos()
                        en_caja = False
                    else:
                        pV = mi_tiendita.buscar_producto(codV)
                        if pV is not None:
                            cantV = float(input("Cantidad: "))
                            if cantV > 0:
                                v.agregar_al_carrito(pV, cantV)
                        else:
                            print("Este producto no existe.")
                            
            elif opcion == 7:
                mi_tiendita.ver_historial_ventas()
                
            elif opcion == 8:
                print("Devolucion por folio")
                print("Ingresa el Folio del ticket (ej. TKT-12345): ")
                print("")
                folioDev = input()
                mi_tiendita.procesar_devolucion_folio(folioDev)
                
            elif opcion == 9:
                print("Stock minimo para pedir: ")
                print("")
                min_stock = float(input())
                mi_tiendita.generar_pedido_proveedores(min_stock)
                
            elif opcion == 10:
                mi_tiendita.guardar_datos()
                print("Hasta Nunca :p")
                print("")
                
        except Exception as e:
            print("Error en la entrada.")
            print("")

if __name__ == "__main__":
    main()