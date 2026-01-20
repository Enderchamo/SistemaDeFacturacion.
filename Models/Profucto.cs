using System;

namespace SistemaDeFacturacion.Models
{
    public class Producto
    {
        public int Id { get; set; }
        public string Nombre { get; set; }

        private double _precio;
        public double Precio
        {
            get { return _precio; }
            set
            {
                if (value <= 0)
                    throw new ArgumentException("El precio debe ser mayor a 0");

                _precio = value;
            }
        }

        public Producto(int id, string nombre, double precio)
        {
            Id = id;
            Nombre = nombre;
            Precio = precio;
        }
    }
}