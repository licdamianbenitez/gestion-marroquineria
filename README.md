# Marroquinería · Gestión de sucursales e inventario

Aplicación de consola en C#/.NET 8. Permite administrar inventario por sucursal, vender productos regulares y en oferta, reponer unidades, actualizar fabricantes y consultar encargados. No requiere base de datos ni paquetes externos.

## Ejecutar

Con el SDK de .NET 8 instalado, desde la carpeta del proyecto:

```sh
dotnet build Marroquineria.sln
dotnet run --project Marroquineria.csproj
dotnet run --project Marroquineria.csproj -- --pruebas
```

También se puede abrir `Marroquineria.sln` en un IDE compatible con .NET 8. Esta versión no está dirigida a SharpDevelop. Los datos del ejemplo son ficticios; los cambios se pierden al salir. Los importes de consola usan coma decimal, sin separador de miles al ingresarlos.

## Demostración rápida

1. Elegí **1** para ver el catálogo.
2. Elegí **4**, sucursal **1**, código **102**, cantidad **2**. Debe registrar $ 20.000,00 y dejar una unidad.
3. Repetí la venta por dos unidades: debe informar el código y fabricante sin descontar el stock.
4. Elegí **7**: deben quedar 3 productos registrados y 14 unidades. **8** muestra los dos encargados.

## Decisiones del modelo

- La tienda admite hasta 15 sucursales; un código de producto es único dentro de la sucursal.
- `cantidadDeProductosTotales()` suma las fichas registradas; el menú calcula las unidades por separado.
- La aplicación hace los recorridos de búsqueda. La excepción es el total de fichas, porque el ejercicio asigna expresamente ese método a `Tienda`.
- `ProductoDeOferta` reutiliza `imprimir()` de la clase base y modifica el precio polimórficamente. El método de venta del producto protege el stock.
- El listado de encargados se recorre de forma recursiva, con el final de la lista como caso base.

```mermaid
classDiagram
Tienda "1" o-- "0..15" Sucursal
Sucursal "1" o-- "0..*" Producto
Sucursal "1" --> "1" Encargado
Producto "0..*" --> "1" Fabricante
Producto <|-- ProductoDeOferta
Producto ..> StockInsuficienteException
```

## Origen

Versión de portfolio ampliada con asistencia de IA, reconstruida a partir del desarrollo y los fragmentos del parcial de Marroquinería de POO que quedaron en la conversación. No es una copia del proyecto fuente original. Se añadieron menú, operaciones de inventario, validaciones y pruebas.

## English

A C#/.NET 8 console demo for managing store branches, stock and discounted products. Sales enforce available stock, and managers are listed recursively. All data is in memory and uses fictional examples. Run the commands above for the demo and self-tests. Reconstructed and extended with AI assistance from the original coursework discussion.
