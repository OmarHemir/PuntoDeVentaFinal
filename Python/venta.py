# -*- coding: utf-8 -*-
import random
from item_venta import ItemVenta

class Venta:
    def __init__(self):
        self.folio = "TKT-" + str(random.randint(10000, 99999))
        self.carrito = []
        self.total = 0.0

    def agregar_al_carrito(self, producto, cantidad):
        if producto.cantidad_stock >= cantidad:
            item = ItemVenta(producto, cantidad)
            self.carrito.append(item)
            producto.cantidad_stock -= cantidad
            self.total += item.calcular_subtotal()
            print(f"Agregado: {cantidad} x {producto.nombre}")
        else:
            print("Error: Stock insuficiente para " + producto.nombre)

    def mostrar_carrito(self):
        print("--- CARRITO ---")
        for item in self.carrito:
            print(f"{item.producto.nombre} x {item.cantidad} = ${item.calcular_subtotal()}")
        print(f"Total a pagar: ${self.total}")

    def cobrar(self, pago):
        if pago >= self.total:
            cambio = pago - self.total
            print(f"Cobro exitoso. Cambio: ${cambio}")
            return True
        else:
            print("Error: El pago no cubre el total.")
            return False

    def get_folio(self):
        return self.folio

    def get_carrito(self):
        return self.carrito

    def get_total_venta(self):
        return self.total