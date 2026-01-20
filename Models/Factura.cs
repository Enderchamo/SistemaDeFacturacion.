using System;
using System.Collections.Generic;   
using SistemaDeFacturacion.Models;


namespace SistemaDeFacturacion.Models
{
    public  class Factura
    {
        public int Numero { get; set; }
        public DateTime Fecha { get; set; }= DateTime.Now;
        public List<DetalleFactura> Detalles { get; set; }= new List<DetalleFactura>();


        public double CalcularSubtotal() {

            double Subtotal = 0;

            foreach (DetalleFactura detalle in Detalles) {

                Subtotal += detalle.CalcularSubtotal();
            }

            return Subtotal;
        }

        public double CalcularImpuestos() { 
        
            return CalcularSubtotal() * 0.18;
        
        }


        public double CalcularTotal() {

            return CalcularSubtotal() + CalcularImpuestos();
        }
    }
}