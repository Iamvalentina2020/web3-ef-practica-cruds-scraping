using System.ComponentModel.DataAnnotations;
using System.Collections.ObjectModel;

namespace practica_web3.models
{
    public class Producto
    {
        public int IdProducto { get; set; }
        [Required]
        [StringLength(100)]
        public string Nombre { get; set; }
        [StringLength(250)]
        public string Descripcion { get; set; }
        [Range(0, 99999.99)]
        public decimal Precio { get; set; }
        [Range(0, int.MaxValue)]
        public int Stock { get; set; }
        public ICollection<DetallePedido> DetallePedidos { get; set; }
    }
}
