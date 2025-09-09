using System.Collections.ObjectModel;

namespace practica_web3.models
{
    public class Producto
    {

        public int IdProducto { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public decimal Precio { get; set; }
        public int Stock { get; set; }
        public ICollection<DetallePedido> DetallePedidos { get; set; }

    }
}
