using System;
using SistemaDeFacturacion.Models;
using SistemaDeFacturacion.Persistence;
using System.Collections.Generic;


namespace SistemaDeFacturacion.Controllers

{ 


    public class ProductoController {

        private ProductoRepository productoRepository;

        public  ProductoController(ProductoRepository repository){

            productoRepository = repository;

        }

        public  Producto CrearProducto(int id, string nombre, double precio){

            Producto nuevoProducto= new Producto(id,nombre,precio);
            productoRepository.Agregar(nuevoProducto);
            return nuevoProducto;   
        }

        public List<Producto> ObtenerProductos(){

            return productoRepository.ObtenerTodos();

        }
    
    }
}