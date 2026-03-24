namespace BffEduBook.API.Application.V1.ViewModel.GetAlumnos
{
    public class Curso
    {
        public int Id { get; set; }
        public string Descripcion { get; set; }

        public IList<Alumno> AlumnoList { get; set; }
    }
}
