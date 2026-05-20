# -*- coding: utf-8 -*-
from producto import Producto

class ItemVenta:
    def __init__(self, producto, cantidad):
        self.producto = producto
        self.cantidad = cantidad

    def calcular_subtotal(self):
        return self.producto.precio_venta * self.cantidad