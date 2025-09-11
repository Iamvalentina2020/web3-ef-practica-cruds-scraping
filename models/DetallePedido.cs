using System.ComponentModel.DataAnnotations;

namespace practica_web3.models
{
    public class DetallePedido
    {
        public int IdDetalle { get; set; }
        public int IdPedido { get; set; }
        public int IdProducto { get; set; }
        [Range(1, int.MaxValue)]
        public int Cantidad { get; set; }
        [Range(0, 99999.99)]
        public decimal PrecioUnitario { get; set; }
        // Propiedades de navegación
        public Pedido Pedido { get; set; }
        public Producto Producto { get; set; }
    }
}
