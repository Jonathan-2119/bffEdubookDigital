using BffEduBook.API.Application.V1.ViewModel;
using BffEduBook.API.Application.V1.ViewModel.GetAlumnos;

namespace BffEduBook.API.Application.V1.Query.GetAlumnos
{
    public class GetAlumnosResponse : BaseResponseViewModel
    {
        public string curso { get; set; }

        public IList<Alumno> Alumnos { get; set; }

    }
}
