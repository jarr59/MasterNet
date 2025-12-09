namespace MasterNet.Domain
{
    public class Curso : BaseEntity
    {
        public string? Titulo { get; set; }
        public string? Descripcion { get; set; }
        public ICollection<Calificacion> Calificaciones { get; set; }
        
        public ICollection<Precio> Precio { get; set; }
        public ICollection<CursoPrecio> CursoPrecios { get; set; }

        public ICollection<Instructor> Instructors { get; set; }
        public ICollection<CursoIntructor> CursoIntructores { get; set; }

        public ICollection<Photo> Photos { get; set; }
    }
}
