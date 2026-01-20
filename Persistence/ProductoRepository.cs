using System.Collections.Generic;
using SistemaDeFacturacion.Models;

namespace SistemaDeFacturacion.Persistence
{
    public class ProductoRepository
    {
        private readonly string rutaArchivo = "productos.json";
        private List<Producto> productos;

        public ProductoRepository()
        {
            productos = JsonFileManager.Cargar<Producto>(rutaArchivo);
        }

        public List<Producto> ObtenerTodos()
        {
            return productos;
        }

        public void Agregar(Producto producto)
        {
            productos.Add(producto);
            JsonFileManager.Guardar(rutaArchivo, productos);
        }
    }
}