using System.Globalization;

namespace RestoOS.Forms
{
    // Modelos del POS (antes estaban dentro de Forms/PosForm.cs).
    // Se mantiene el namespace RestoOS.Forms para no tocar el resto del código.

    public class Product
    {
        /// <summary>Id del plato en la tabla Producto.</summary>
        public int ProductoId { get; set; }
        public string Name { get; set; }
        public string Category { get; set; }
        public decimal Price { get; set; }
        public string PriceText => Price.ToString("C0", CultureInfo.GetCultureInfo("es-CO"));
        public Product(string name, string category, decimal price) { Name = name; Category = category; Price = price; }
    }

    public class OrderLine
    {
        public Product Product { get; private set; }
        public string Name => Product.Name;
        public int Quantity { get; set; } = 1;
        /// <summary>Nota del ítem ("sin cebolla", "término medio").</summary>
        public string Notes { get; set; } = string.Empty;
        /// <summary>Precio unitario formateado ("$ 14.500 c/u").</summary>
        public string Detail => Product.PriceText + " c/u";
        public decimal LineTotal => Product.Price * Quantity;
        public string TotalText => LineTotal.ToString("C0", CultureInfo.GetCultureInfo("es-CO"));

        /// <summary>Id de DetallePedido en la base (0 si aún no se recargó).</summary>
        public int DetalleId { get; set; }
        /// <summary>Id de Comanda si la línea ya fue enviada a cocina (null = pendiente).</summary>
        public int? ComandaId { get; set; }
        /// <summary>La línea ya está en cocina: no se puede quitar ni cambiar desde el ticket.</summary>
        public bool SentToKitchen => ComandaId.HasValue;

        public OrderLine(Product product) { Product = product; }
    }
}
