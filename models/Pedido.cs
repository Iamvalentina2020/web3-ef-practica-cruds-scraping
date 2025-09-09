namespace practica_web3.models
{
    public class Pedido
    {
        public int IdPedido { get; set; }
        public  DateTime fechaPedido { get; set; }
        public int IdCliente { get; set; }
        public string Estado { get; set; }
        public decimal Total { get; set; }
        // Propiedades de navegación
        public Cliente Cliente { get; set; }
        public ICollection<DetallePedido> DetallePedidos { get; set; }
    }
}
