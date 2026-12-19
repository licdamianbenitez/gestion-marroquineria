using System;
using System.Collections.Generic;

namespace GestionMarroquineria
{
    public sealed class Fabricante
    {
        public string Nombre { get; }
        public string Cuit { get; }
        public string Direccion { get; }
        public string Telefono { get; }
        public Fabricante(string nombre, string cuit, string direccion, string telefono)
        {
            if (string.IsNullOrWhiteSpace(nombre)) throw new ArgumentException("El fabricante necesita un nombre.");
            Nombre = nombre.Trim(); Cuit = cuit; Direccion = direccion; Telefono = telefono;
        }
    }

    public sealed class Encargado
    {
        public string NombreApellido { get; }
        public string Direccion { get; }
        public string Telefono { get; }
        public int Antiguedad { get; }
        public Encargado(string nombreApellido, string direccion, string telefono, int antiguedad)
        {
            if (string.IsNullOrWhiteSpace(nombreApellido)) throw new ArgumentException("El encargado necesita un nombre.");
            if (antiguedad < 0) throw new ArgumentOutOfRangeException(nameof(antiguedad));
            NombreApellido = nombreApellido.Trim(); Direccion = direccion; Telefono = telefono; Antiguedad = antiguedad;
        }
    }

    public class Producto
    {
        public string Marca { get; }
        public int Codigo { get; }
        public Fabricante Fabricante { get; private set; }
        public decimal Precio { get; }
        public int Stock { get; private set; }

        public Producto(string marca, int codigo, Fabricante fabricante, decimal precio, int stock)
        {
            if (string.IsNullOrWhiteSpace(marca)) throw new ArgumentException("La marca no puede estar vacía.");
            if (codigo <= 0) throw new ArgumentOutOfRangeException(nameof(codigo));
            if (precio <= 0m || precio > 1000000000000m) throw new ArgumentException("Ingresá un precio mayor que cero y no superior a 1 billón.");
            if (stock < 0) throw new ArgumentOutOfRangeException(nameof(stock));
            Marca = marca.Trim(); Codigo = codigo; Precio = precio; Stock = stock;
            cambiarFabricante(fabricante);
        }

        public void cambiarFabricante(Fabricante f) { Fabricante = f ?? throw new ArgumentNullException(nameof(f)); }
        public virtual decimal PrecioDeVenta() { return Math.Round(Precio, 2, MidpointRounding.AwayFromZero); }
        public virtual void imprimir()
        {
            Console.WriteLine($"#{Codigo} | {Marca} | Fabricante: {Fabricante.Nombre} | Precio base $ {Precio:N2} | Stock: {Stock}");
        }

        public decimal Vender(int cantidad)
        {
            if (cantidad <= 0) throw new ArgumentException("La cantidad debe ser mayor que cero.");
            if (Stock < cantidad) throw new StockInsuficienteException(Codigo, Fabricante.Nombre, Stock, cantidad);
            decimal total = PrecioDeVenta() * cantidad;
            Stock -= cantidad;
            return total;
        }

        public void Reponer(int cantidad)
        {
            if (cantidad <= 0 || cantidad > int.MaxValue - Stock)
                throw new ArgumentException("Cantidad de reposición inválida.");
            Stock += cantidad;
        }
    }

    public sealed class ProductoDeOferta : Producto
    {
        public decimal PorcentajeDescuento { get; }
        public ProductoDeOferta(string marca, int codigo, Fabricante fabricante, decimal precio, int stock, decimal porcentajeDescuento)
            : base(marca, codigo, fabricante, precio, stock)
        {
            if (porcentajeDescuento <= 0m || porcentajeDescuento > 100m)
                throw new ArgumentException("El descuento debe ser mayor que 0 y no superar el 100%.");
            PorcentajeDescuento = porcentajeDescuento;
        }
        public override decimal PrecioDeVenta()
        {
            return Math.Round(Precio * (1m - PorcentajeDescuento / 100m), 2, MidpointRounding.AwayFromZero);
        }
        public override void imprimir()
        {
            base.imprimir();
            Console.WriteLine($"  Oferta: {PorcentajeDescuento:G}% | Precio final $ {PrecioDeVenta():N2}");
        }
    }

    public sealed class StockInsuficienteException : Exception
    {
        public int Codigo { get; }
        public string Fabricante { get; }
        public StockInsuficienteException(int codigo, string fabricante, int disponible, int solicitado)
            : base($"Stock insuficiente. Producto #{codigo}, fabricante {fabricante}: hay {disponible}, se solicitaron {solicitado}.")
        {
            Codigo = codigo;
            Fabricante = fabricante;
        }
    }

    public sealed class Sucursal
    {
        private readonly List<Producto> productos = new List<Producto>();
        private readonly HashSet<int> codigos = new HashSet<int>();
        public int Numero { get; }
        public string Descripcion { get; }
        public Encargado Encargado { get; }
        public Sucursal(int numero, string descripcion, Encargado encargado)
        {
            if (numero <= 0) throw new ArgumentOutOfRangeException(nameof(numero));
            if (string.IsNullOrWhiteSpace(descripcion)) throw new ArgumentException("La sucursal necesita una descripción.");
            Numero = numero; Descripcion = descripcion.Trim(); Encargado = encargado ?? throw new ArgumentNullException(nameof(encargado));
        }
        public void AgregarProducto(Producto producto)
        {
            if (producto == null) throw new ArgumentNullException(nameof(producto));
            if (!codigos.Add(producto.Codigo)) throw new ArgumentException("Ese código ya existe en la sucursal.");
            productos.Add(producto);
        }
        public int CantidadProductos() { return productos.Count; }
        public Producto VerProducto(int pos) { return productos[pos]; }
    }

    public sealed class Tienda
    {
        public const int MaxSucursales = 15;
        private readonly List<Sucursal> sucursales = new List<Sucursal>();
        private readonly HashSet<int> numeros = new HashSet<int>();
        public string Nombre { get; }
        public Tienda(string nombre)
        {
            if (string.IsNullOrWhiteSpace(nombre)) throw new ArgumentException("La tienda necesita un nombre.");
            Nombre = nombre.Trim();
        }
        public void AgregarSucursal(Sucursal sucursal)
        {
            if (sucursal == null) throw new ArgumentNullException(nameof(sucursal));
            if (sucursales.Count >= MaxSucursales) throw new ArgumentException("Se alcanzó el máximo de 15 sucursales.");
            if (!numeros.Add(sucursal.Numero)) throw new ArgumentException("Ese número de sucursal ya existe.");
            sucursales.Add(sucursal);
        }
        public int CantidadSucursales() { return sucursales.Count; }
        public Sucursal VerSucursal(int pos) { return sucursales[pos]; }
        // Excepción deliberada al criterio de recorridos: la consigna ubica este método en Tienda.
        public int cantidadDeProductosTotales()
        {
            int total = 0;
            for (int i = 0; i < sucursales.Count; i++) total += sucursales[i].CantidadProductos();
            return total;
        }
    }
}
