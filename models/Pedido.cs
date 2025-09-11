using System.ComponentModel.DataAnnotations;

namespace practica_web3.models
{
    public class Pedido
    {
        public int IdPedido { get; set; }
        [Required]
        public DateTime fechaPedido { get; set; }
        public int IdCliente { get; set; }
        [Required]
        [StringLength(20)]
        public string Estado { get; set; }
        [Range(0, 999999.99)]
        public decimal Total { get; set; }
        // Propiedades de navegación
        public Cliente Cliente { get; set; }
        public ICollection<DetallePedido> DetallePedidos { get; set; }
    }
}
