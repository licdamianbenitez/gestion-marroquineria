using System;
using System.Globalization;
using System.IO;
using System.Text;

namespace GestionMarroquineria
{
    internal static class Program
    {
        private static int Main(string[] args)
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("es-AR");
            Console.OutputEncoding = Encoding.UTF8;
            if (args.Length != 0)
            {
                if (args.Length == 1 && args[0] == "--pruebas") return Pruebas.Ejecutar();
                Console.Error.WriteLine("Uso: Marroquineria [--pruebas]");
                return 2;
            }

            var tienda = CrearDemo();
            Console.WriteLine(tienda.Nombre + " | Datos de demostración; cambios en memoria.");
            while (true)
            {
                Console.WriteLine("\n1. Ver sucursales e inventario\n2. Agregar sucursal\n3. Agregar producto\n4. Registrar venta\n5. Reponer stock\n6. Cambiar fabricante\n7. Ver totales\n8. Listar encargados\n0. Salir");
                Console.Write("Opción: ");
                string opcion = Console.ReadLine();
                if (opcion == null || opcion.Trim() == "0") return 0;
                try
                {
                    switch (opcion.Trim())
                    {
                        case "1": Listar(tienda); break;
                        case "2": tienda.AgregarSucursal(LeerSucursal()); Console.WriteLine("Sucursal agregada."); break;
                        case "3": ElegirSucursal(tienda).AgregarProducto(LeerProducto()); Console.WriteLine("Producto agregado."); break;
                        case "4":
                            var producto = ElegirProducto(tienda);
                            int cantidad = LeerEntero("Cantidad a vender", 1);
                            decimal total = producto.Vender(cantidad);
                            Console.WriteLine($"Venta registrada. Total $ {total:N2}. Stock restante: {producto.Stock}.");
                            break;
                        case "5":
                            var reposicion = ElegirProducto(tienda);
                            reposicion.Reponer(LeerEntero("Unidades a incorporar", 1));
                            Console.WriteLine($"Stock actualizado: {reposicion.Stock}.");
                            break;
                        case "6":
                            ElegirProducto(tienda).cambiarFabricante(LeerFabricante());
                            Console.WriteLine("Fabricante actualizado.");
                            break;
                        case "7":
                            Console.WriteLine($"Productos registrados: {tienda.cantidadDeProductosTotales()} | Unidades en stock: {UnidadesTotales(tienda)}.");
                            break;
                        case "8": MostrarEncargados(tienda, 0, Console.Out); break;
                        default: Console.WriteLine("Opción inválida."); break;
                    }
                }
                catch (EndOfStreamException) { return 0; }
                catch (ArgumentException e) { Console.WriteLine(e.Message); }
                catch (StockInsuficienteException e) { Console.WriteLine(e.Message); }
            }
        }

        internal static Tienda CrearDemo()
        {
            var tienda = new Tienda("Marroquinería | Demo");
            var norte = new Sucursal(1, "Sucursal Norte", new Encargado("Encargada Demo A", "-", "-", 2));
            var sur = new Sucursal(2, "Sucursal Sur", new Encargado("Encargado Demo B", "-", "-", 1));
            var fabrica = new Fabricante("Taller Demo", "-", "-", "-");
            norte.AgregarProducto(new Producto("Mochila Nómada", 101, fabrica, 25000m, 8));
            norte.AgregarProducto(new ProductoDeOferta("Billetera Trama", 102, fabrica, 12500m, 3, 20m));
            sur.AgregarProducto(new Producto("Bolso Litoral", 201, fabrica, 35000m, 5));
            tienda.AgregarSucursal(norte); tienda.AgregarSucursal(sur);
            return tienda;
        }

        private static void Listar(Tienda tienda)
        {
            for (int i = 0; i < tienda.CantidadSucursales(); i++)
            {
                Sucursal s = tienda.VerSucursal(i);
                Console.WriteLine($"Sucursal #{s.Numero}: {s.Descripcion}");
                if (s.CantidadProductos() == 0) Console.WriteLine("  Sin productos cargados.");
                for (int j = 0; j < s.CantidadProductos(); j++) s.VerProducto(j).imprimir();
            }
        }

        internal static long UnidadesTotales(Tienda tienda)
        {
            long total = 0;
            for (int i = 0; i < tienda.CantidadSucursales(); i++)
            {
                Sucursal s = tienda.VerSucursal(i);
                for (int j = 0; j < s.CantidadProductos(); j++) total += s.VerProducto(j).Stock;
            }
            return total;
        }

        internal static void MostrarEncargados(Tienda t, int pos, TextWriter salida)
        {
            if (pos >= t.CantidadSucursales()) return;
            Sucursal s = t.VerSucursal(pos);
            salida.WriteLine($"Sucursal #{s.Numero}: {s.Encargado.NombreApellido}");
            MostrarEncargados(t, pos + 1, salida);
        }

        private static Sucursal ElegirSucursal(Tienda tienda)
        {
            int numero = LeerEntero("Número de sucursal", 1);
            for (int i = 0; i < tienda.CantidadSucursales(); i++)
            {
                var s = tienda.VerSucursal(i);
                if (s.Numero == numero) return s;
            }
            throw new ArgumentException("Sucursal inexistente.");
        }

        private static Producto ElegirProducto(Tienda tienda)
        {
            Sucursal s = ElegirSucursal(tienda);
            int codigo = LeerEntero("Código de producto", 1);
            for (int i = 0; i < s.CantidadProductos(); i++)
            {
                var p = s.VerProducto(i);
                if (p.Codigo == codigo) return p;
            }
            throw new ArgumentException("Producto inexistente en esa sucursal.");
        }

        private static Sucursal LeerSucursal()
        {
            int numero = LeerEntero("Número de sucursal", 1);
            string descripcion = LeerTexto("Descripción");
            var encargado = new Encargado(LeerTexto("Nombre y apellido del encargado"), LeerTexto("Dirección"),
                LeerTexto("Teléfono"), LeerEntero("Antigüedad en años", 0));
            return new Sucursal(numero, descripcion, encargado);
        }

        private static Fabricante LeerFabricante()
        {
            return new Fabricante(LeerTexto("Nombre del fabricante"), LeerTexto("CUIT (o -)"),
                LeerTexto("Dirección (o -)"), LeerTexto("Teléfono (o -)"));
        }

        private static Producto LeerProducto()
        {
            string marca = LeerTexto("Marca o identificación");
            int codigo = LeerEntero("Código", 1);
            decimal precio = LeerImporte("Precio (sin separador de miles; coma decimal)");
            int stock = LeerEntero("Stock inicial", 0);
            decimal descuento = LeerImporte("Descuento % (0 si no está en oferta)");
            var fabricante = LeerFabricante();
            return descuento == 0m ? new Producto(marca, codigo, fabricante, precio, stock)
                : new ProductoDeOferta(marca, codigo, fabricante, precio, stock, descuento);
        }

        private static string LeerTexto(string etiqueta)
        {
            Console.Write(etiqueta + ": ");
            string valor = Console.ReadLine();
            if (valor == null) throw new EndOfStreamException();
            if (string.IsNullOrWhiteSpace(valor)) throw new ArgumentException("No se admite un valor vacío.");
            return valor.Trim();
        }

        private static int LeerEntero(string etiqueta, int minimo)
        {
            if (!int.TryParse(LeerTexto(etiqueta), out int valor) || valor < minimo)
                throw new ArgumentException($"Ingresá un número entero mayor o igual a {minimo}.");
            return valor;
        }

        private static decimal LeerImporte(string etiqueta)
        {
            if (!decimal.TryParse(LeerTexto(etiqueta), NumberStyles.AllowDecimalPoint, CultureInfo.CurrentCulture, out decimal valor))
                throw new ArgumentException("Ingresá un número válido sin separador de miles.");
            return valor;
        }
    }
}
