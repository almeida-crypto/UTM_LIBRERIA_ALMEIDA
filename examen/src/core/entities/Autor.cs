namespace examen.src.core.entities
{
    public class Autor
    {
        public int Id { get; set; }
        public required string Nombre { get; set; }
        public required string Pais { get; set; }
        public int AnioNacimiento { get; set; }
        public ICollection<Libro> Libros { get; set; } = new List<Libro>();
    }
}