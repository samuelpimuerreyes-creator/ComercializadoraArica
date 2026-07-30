namespace ComercializadoraArica.Models
{
    public class Producto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public int Stock { get; set; }
        public int Precio { get; set; }
        public string Categoria { get; set; } = string.Empty;
    }
}