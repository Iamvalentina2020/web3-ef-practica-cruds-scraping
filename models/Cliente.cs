namespace practica_web3.models
{
    public class Cliente
    {
        public int IdCliente { get; set; }
        public string Nombre { get; set; }
        public string Email { get; set; }
        public string Direccion { get; set; }
        // Propiedad de navegación
        public ICollection<Pedido> Pedidos { get; set; }
    }
}
