namespace practica_web3.models
{
    public class DetallePedido
    {
        public int IdDetalle { get; set; }
        public int IdPedido { get; set; }
        public int IdProducto { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        // Propiedades de navegación
        public Pedido Pedido { get; set; }
        public Producto Producto { get; set; }
    }
}
