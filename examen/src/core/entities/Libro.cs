namespace examen.src.core.entities
{
    public class Libro
    {
        public int Id { get; set; }
        public required string Nombre { get; set; }
        public required string ISBN { get; set; }
        public required string Editorial { get; set; }
        public int AnioPublicacion { get; set; }
        public decimal Precio { get; set; }
        public ICollection<Autor> Autores { get; set; } = new List<Autor>();
        public required string Genero { get; set; }
    }
}