using System;
using System.IO;

namespace GestionMarroquineria
{
    internal static class Pruebas
    {
        internal static int Ejecutar()
        {
            try
            {
                var tienda = Program.CrearDemo();
                var sucursal = tienda.VerSucursal(0);
                Producto oferta = sucursal.VerProducto(1);
                Verificar(tienda.cantidadDeProductosTotales() == 3 && Program.UnidadesTotales(tienda) == 16, "catálogo y unidades");
                Verificar(oferta.PrecioDeVenta() == 10000m && oferta.Vender(2) == 20000m && oferta.Stock == 1, "venta en oferta");
                try { oferta.Vender(2); throw new Exception("No se lanzó falta de stock"); }
                catch (StockInsuficienteException e)
                {
                    Verificar(e.Codigo == 102 && e.Fabricante == "Taller Demo" && oferta.Stock == 1, "excepción sin mutación");
                }
                Rechaza(() => oferta.Vender(0), "cantidad inválida");
                oferta.Reponer(3);
                Verificar(oferta.Stock == 4, "reposición");
                oferta.cambiarFabricante(new Fabricante("Alternativo Demo", "-", "-", "-"));
                Verificar(oferta.Fabricante.Nombre == "Alternativo Demo", "cambio de fabricante");
                Rechaza(() => sucursal.AgregarProducto(oferta), "código duplicado");
                Rechaza(() => tienda.AgregarSucursal(sucursal), "sucursal duplicada");
                using var salida = new StringWriter();
                Program.MostrarEncargados(tienda, 0, salida);
                Verificar(salida.ToString().Contains("Encargada Demo A") && salida.ToString().Contains("Encargado Demo B"), "recursividad");
                for (int i = 3; i <= 15; i++) tienda.AgregarSucursal(new Sucursal(i, "Demo", sucursal.Encargado));
                Rechaza(() => tienda.AgregarSucursal(new Sucursal(16, "Demo", sucursal.Encargado)), "límite de sucursales");
                Console.WriteLine("Pruebas superadas.");
                return 0;
            }
            catch (Exception e) { Console.Error.WriteLine(e.Message); return 1; }
        }
        private static void Verificar(bool valido, string nombre)
        {
            if (!valido) throw new Exception("Falló: " + nombre);
            Console.WriteLine("OK: " + nombre);
        }
        private static void Rechaza(Action accion, string nombre)
        {
            try { accion(); }
            catch (ArgumentException) { Verificar(true, nombre); return; }
            Verificar(false, nombre);
        }
    }
}
