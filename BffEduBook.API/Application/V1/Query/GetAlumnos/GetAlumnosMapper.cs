using BffEduBook.API.Application.V1.ViewModel.GetAlumnos;
using BffEduBook.Domain.Application.V1.DTO;

namespace BffEduBook.API.Application.V1.Query.GetAlumnos
{
    public class GetAlumnosMapper
    {
        public static GetAlumnosResponse MapToGetAlumnosResponse(IList<AlumnoDTO> dataRepository) {



            return new GetAlumnosResponse {
                Alumnos = dataRepository.Select(a => 
                    new Alumno {
                        NroLista = a.NroLista,
                        Apellido = a.Apellido,
                        Nombre = a.Nombre,
                        Edad = a.Edad
                    }
                ).ToList()

            };
        
        }
    }
}
