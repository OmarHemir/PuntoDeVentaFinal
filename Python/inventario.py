# -*- coding: utf-8 -*-
import os
from producto import Producto

class Inventario:
    def __init__(self):
        self.lista_productos = []

    def agregar_producto(self, nuevo_producto):
        if self.buscar_producto(nuevo_producto.codigo) is None:
            self.lista_productos.append(nuevo_producto)
            print("Producto agregado: " + nuevo_producto.nombre)
        else:
            print("Error: Ya existe ese codigo.")

    def visualizar_inventario(self):
        print("Inventario Actual")
        for p in self.lista_productos:
            print(p)
        print("")

    def modificar_producto(self, codigo, nNom, nPre, nSto, nCat):
        p = self.buscar_producto(codigo)
        if p is not None:
            p.nombre = nNom
            p.precio_venta = nPre
            p.cantidad_stock = nSto
            p.categoria = nCat
            print("Producto modificado.")

    def eliminar_producto(self, codigo):
        p = self.buscar_producto(codigo)
        if p is not None:
            self.lista_productos.remove(p)

    def buscar_producto(self, codigo):
        for p in self.lista_productos:
            if p.codigo == codigo:
                return p
        return None

    def guardar_datos(self):
        try:
            with open("inventario.txt", "w", encoding="utf-8") as f:
                for p in self.lista_productos:
                    f.write(f"{p.codigo}|{p.nombre}|{p.precio_venta}|{p.cantidad_stock}|{p.categoria}\n")
        except Exception:
            pass

    def cargar_datos(self):
        try:
            if os.path.exists("inventario.txt"):
                with open("inventario.txt", "r", encoding="utf-8") as f:
                    for linea in f:
                        datos = linea.strip().split("|")
                        if len(datos) == 5:
                            self.lista_productos.append(
                                Producto(datos[0], datos[1], float(datos[2]), float(datos[3]), datos[4])
                            )
        except Exception:
            pass

    def ver_historial_ventas(self):
        try:
            if not os.path.exists("bd_ventas.txt"):
                print("No hay ventas registradas.")
                return
            
            print("Registro de tickets")
            with open("bd_ventas.txt", "r", encoding="utf-8") as f:
                for linea in f:
                    datos = linea.strip().split("|")
                    print(f"Folio: {datos[0]} | Estado: {datos[1]:<8} | Fecha: {datos[2]} | Total: ${datos[3]}")
            print("")
        except Exception:
            print("Error al leer historial.")

    def procesar_devolucion_folio(self, folio):
        try:
            if not os.path.exists("bd_ventas.txt"):
                print("No hay base de datos de ventas.")
                return
            
            lineas_bd = []
            encontrado = False
            
            with open("bd_ventas.txt", "r", encoding="utf-8") as f:
                for linea in f:
            
                    linea_limpia = linea.strip()
                    partes = linea_limpia.split("|")
                    
                    if partes[0] == folio:
                        encontrado = True
                        if partes[1] == "DEVUELTA":
                            print("ERROR: Este ticket ya fue devuelto anteriormente.")
                            lineas_bd.append(linea_limpia)
                        else:
                            articulos = partes[4].split(";")
                            print("Regresando al inventario:")
                            for art in articulos:
                                if not art:
                                    continue
                                info_art = art.split(",")
                                p = self.buscar_producto(info_art[0])
                                if p is not None:
                                    cant_devuelta = float(info_art[1])
                                    p.cantidad_stock += cant_devuelta
                                    print(f" + {cant_devuelta} de {p.nombre}")
                                    
                            linea_nueva = f"{partes[0]}|DEVUELTA|{partes[2]}|{partes[3]}|{partes[4]}"
                            lineas_bd.append(linea_nueva)
                            print("Devolucion completada. Dinero a regresar: $" + partes[3])
                    else:
                        lineas_bd.append(linea_limpia)
            
            if not encontrado:
                print("ERROR: Folio no encontrado.")
            else:
                with open("bd_ventas.txt", "w", encoding="utf-8") as f:
                    for l in lineas_bd:
                        f.write(l + "\n")
                self.guardar_datos()
                
        except Exception as e:
            print(f"Error en devolucion: {e}")

    def generar_pedido_proveedores(self, stock_minimo):
        try:
            hay_faltantes = False
            with open("pedido_proveedores.txt", "w", encoding="utf-8") as f:
                f.write("COMPRAS\n")
                for p in self.lista_productos:
                    if p.cantidad_stock <= stock_minimo:
                        f.write(f"- URGE: {p.nombre:<15} | Quedan: {p.cantidad_stock:.3f}\n")
                        hay_faltantes = True
                        
            if hay_faltantes:
                print("Reporte generado.")
        except Exception:
            pass