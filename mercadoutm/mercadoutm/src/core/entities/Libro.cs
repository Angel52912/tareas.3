namespace mercadoutm.src.core.entities
{
    public class Libro
    {
        public required string Nombre { get; set; }
        public required string ISBN { get; set; }
        public required string Editorial { get; set; }
        public required int AnoPublicacion { get; set; }
        public required decimal Precio { get; set; }
        public required List<Autor> Autores { get; set; }
        public required string Genero { get; set; }
    }
}