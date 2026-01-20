using System.Collections.Generic;
using SistemaDeFacturacion.Models;

namespace SistemaDeFacturacion.Persistence
{
    public class FacturaRepository
    {
        private readonly string rutaArchivo = "facturas.json";
        private List<Factura> facturas;

        public FacturaRepository()
        {
            facturas = JsonFileManager.Cargar<Factura>(rutaArchivo);
        }

        public List<Factura> ObtenerTodos()
        {
            return facturas;
        }

        public void Agregar(Factura factura)
        {
            facturas.Add(factura);
            JsonFileManager.Guardar(rutaArchivo, facturas);
        }

         public void GuardarCambios()
        {
            JsonFileManager.Guardar(rutaArchivo, facturas);
        }

    }
}