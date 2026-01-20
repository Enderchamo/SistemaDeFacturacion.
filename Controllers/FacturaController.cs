using System;
using System.Collections.Generic;
using SistemaDeFacturacion.Models;
using SistemaDeFacturacion.Persistence;

namespace SistemaDeFacturacion.Controllers
{
    public class FacturaController
    {
        private FacturaRepository facturaRepository;

        public FacturaController(FacturaRepository repository)
        {
            facturaRepository = repository;
        }

        public Factura CrearFactura(int numero, DateTime fecha)
        {
            Factura nuevaFactura = new Factura
            {
                Numero = numero,
                Fecha = fecha
            };

            facturaRepository.Agregar(nuevaFactura);
            return nuevaFactura;
        }

        public List<Factura> ObtenerFacturas()
        {
            return facturaRepository.ObtenerTodos();
        }

        public void AgregarProductoAFactura(int numeroFactura, Producto producto, int cantidad)
        {
            Factura facturaExistente = facturaRepository
                .ObtenerTodos()
                .Find(f => f.Numero == numeroFactura);

            if (facturaExistente == null)
                throw new ArgumentException("Factura no encontrada.");

            if (producto == null)
                throw new ArgumentException("Producto no encontrado.");

            DetalleFactura nuevoDetalle = new DetalleFactura
            {
                Producto = producto,
                Cantidad = cantidad
            };

            facturaExistente.Detalles.Add(nuevoDetalle);

            facturaRepository.GuardarCambios();
        }
    }
}
