using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SistemaDeFacturacion.Models;


namespace SistemaDeFacturacion.Models
{
    public class DetalleFactura
    {
        public Producto Producto { get; set; }

        public int _cantidad;
        public int Cantidad {

            get { return _cantidad; }
            set {

                if (value <= 0) {

                    throw new ArgumentException("Cantidad debe ser mayor a 0");
                }

                _cantidad = value; 
            
            }
        }



        public double CalcularSubtotal() {  //Esto me servira para obtener el total de cada producto segun la cantidad que me lleve.

            return Producto.Precio * Cantidad;  
        }


    }
}