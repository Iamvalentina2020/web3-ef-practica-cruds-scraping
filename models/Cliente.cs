using System.ComponentModel.DataAnnotations;

namespace practica_web3.models
{
    public class Cliente
    {
        public int IdCliente { get; set; }
        [Required]
        [StringLength(100)]
        public string Nombre { get; set; }
        [Required]
        [EmailAddress]
        [StringLength(100)]
        public string Email { get; set; }
        [StringLength(200)]
        public string Direccion { get; set; }
        // Propiedad de navegación
        public ICollection<Pedido> Pedidos { get; set; }
    }
}
