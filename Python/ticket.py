# -*- coding: utf-8 -*-
from datetime import datetime

class Ticket:
    @staticmethod
    def generar_y_guardar_ticket(venta_confirmada):
        try:
            ahora = datetime.now()
            fecha_hora = ahora.strftime("%d-%m-%Y %H:%M:%S")
            datos_bd = ""

            with open("historial_ventas.txt", "a", encoding="utf-8") as archivo:
                archivo.write("=======================================\n")
                archivo.write("         ABARROTES DONA PELOS          \n")
                archivo.write("=======================================\n")
                archivo.write(f"Folio: {venta_confirmada.get_folio()}\n")
                archivo.write(f"Fecha: {fecha_hora}\n")
                archivo.write("\n")

                for item in venta_confirmada.get_carrito():
                    archivo.write(f"{item.cantidad:.2f} | {item.producto.nombre:<15} | ${item.producto.precio_venta:.2f}\n")
                    datos_bd += f"{item.producto.codigo},{item.cantidad};"

                archivo.write("\n")
                archivo.write(f"TOTAL A PAGAR: ${venta_confirmada.get_total_venta():.2f}\n")
                archivo.write("\n")

            with open("bd_ventas.txt", "a", encoding="utf-8") as archivo_bd:
                archivo_bd.write(f"{venta_confirmada.get_folio()}|ACTIVA|{fecha_hora}|{venta_confirmada.get_total_venta()}|{datos_bd}\n")
                
            print("Ticket generado correctamente.")
        except Exception as e:
            print("Error al generar ticket:", e)