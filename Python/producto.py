# -*- coding: utf-8 -*-
class Producto:
    def __init__(self, codigo, nombre, precio_venta, cantidad_stock, categoria):
        self.codigo = codigo
        self.nombre = nombre
        self.precio_venta = precio_venta
        self.cantidad_stock = cantidad_stock
        self.categoria = categoria

    def __str__(self):
        return f"[{self.codigo}] {self.nombre} | Precio: ${self.precio_venta} | Stock: {self.cantidad_stock} | Cat: {self.categoria}"