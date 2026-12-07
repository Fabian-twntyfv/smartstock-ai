namespace SmartStockAPI.Models
{
    public class Producto
    {
        public int IdProducto { get; set; }
        public int IdCategoria { get; set; }
        public string NombreCategoria { get; set; }
        public string Nombre { get; set; }
        public decimal Precio { get; set; }
        public int StockActual { get; set; }
        public decimal PromedioVentaDiaria { get; set; }
        public int DiasReposicion { get; set; }
        public int StockSeguridad { get; set; }
        public int PuntoReorden { get; set; }
        public string EstadoStock { get; set; }
        public bool Estado { get; set; }
    }
}