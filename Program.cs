using System;
using SistemaDeFacturacion.Controllers;
using SistemaDeFacturacion.Models;
using SistemaDeFacturacion.Persistence;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        // Repositories
        ProductoRepository productoRepository = new ProductoRepository();
        FacturaRepository facturaRepository = new FacturaRepository();

        // Controllers
        ProductoController productoController =
            new ProductoController(productoRepository);

        FacturaController facturaController =
            new FacturaController(facturaRepository);

        int opcion;

        do
        {
            Console.Clear();
            Console.WriteLine("=== SISTEMA DE FACTURACION ===");
            Console.WriteLine("1. Registrar producto");
            Console.WriteLine("2. Listar productos");
            Console.WriteLine("3. Crear factura");
            Console.WriteLine("4. Agregar producto a factura");
            Console.WriteLine("5. Mostrar facturas");
            Console.WriteLine("0. Salir");
            Console.Write("Seleccione una opcion: ");

            int.TryParse(Console.ReadLine(), out opcion);

            try
            {
                switch (opcion)
                {
                    case 1:
                        RegistrarProducto(productoController);
                        break;

                    case 2:
                        ListarProductos(productoController);
                        break;

                    case 3:
                        CrearFactura(facturaController);
                        break;

                    case 4:
                        AgregarProductoAFactura(productoController, facturaController);
                        break;

                    case 5:
                        MostrarFacturas(facturaController);
                        break;

                    case 0:
                        Console.WriteLine("Saliendo del sistema...");
                        break;

                    default:
                        Console.WriteLine("Opcion invalida.");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }

            if (opcion != 0)
            {
                Console.WriteLine("\nPresione una tecla para continuar...");
                Console.ReadKey();
            }

        } while (opcion != 0);
    }

    // ====== METODOS DEL MENU ======

    static void RegistrarProducto(ProductoController productoController)
    {
        Console.Write("ID del producto: ");
        int id = int.Parse(Console.ReadLine());

        Console.Write("Nombre del producto: ");
        string nombre = Console.ReadLine();

        Console.Write("Precio: ");
        double precio = double.Parse(Console.ReadLine());

        productoController.CrearProducto(id, nombre, precio);

        Console.WriteLine("Producto registrado correctamente.");
    }

    static void ListarProductos(ProductoController productoController)
    {
        List<Producto> productos = productoController.ObtenerProductos();

        Console.WriteLine("\n--- LISTA DE PRODUCTOS ---");
        foreach (var p in productos)
        {
            Console.WriteLine($"ID: {p.Id} | {p.Nombre} | Precio: {p.Precio}");
        }
    }

    static void CrearFactura(FacturaController facturaController)
    {
        Console.Write("Numero de factura: ");
        int numero = int.Parse(Console.ReadLine());

        facturaController.CrearFactura(numero, DateTime.Now);

        Console.WriteLine("Factura creada correctamente.");
    }

    static void AgregarProductoAFactura(
        ProductoController productoController,
        FacturaController facturaController)
    {
        Console.Write("Numero de factura: ");
        int numeroFactura = int.Parse(Console.ReadLine());

        ListarProductos(productoController);

        Console.Write("\nID del producto a agregar: ");
        int idProducto = int.Parse(Console.ReadLine());

        Producto producto = productoController
            .ObtenerProductos()
            .Find(p => p.Id == idProducto);

        Console.Write("Cantidad: ");
        int cantidad = int.Parse(Console.ReadLine());

        facturaController.AgregarProductoAFactura(
            numeroFactura,
            producto,
            cantidad
        );

        Console.WriteLine("Producto agregado a la factura.");
    }

    static void MostrarFacturas(FacturaController facturaController)
    {
        List<Factura> facturas = facturaController.ObtenerFacturas();

        Console.WriteLine("\n--- FACTURAS REGISTRADAS ---");

        foreach (var f in facturas)
        {
            Console.WriteLine($"\nFactura #{f.Numero} - Fecha: {f.Fecha}");
            Console.WriteLine("Detalles:");

            foreach (var d in f.Detalles)
            {
                Console.WriteLine(
                    $"{d.Producto.Nombre} | Cant: {d.Cantidad} | Subtotal: {d.CalcularSubtotal()}"
                );
            }

            Console.WriteLine($"Subtotal: {f.CalcularSubtotal()}");
            Console.WriteLine($"ITBIS: {f.CalcularImpuestos()}");
            Console.WriteLine($"Total: {f.CalcularTotal()}");
        }
    }
}
