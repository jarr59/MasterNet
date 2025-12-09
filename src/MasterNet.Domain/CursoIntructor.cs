namespace MasterNet.Domain
{
    public class CursoIntructor
    {
        public Guid CursoId { get; set; }
        public Curso? Curso { get; set; }
        public Guid InstructorId { get; set; }
        public Instructor? Instructor { get; set; }

    }
}
