using BffEduBook.Domain.Application.V1.DTO;
using BffEduBook.Domain.Application.V1.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BffEduBook.Infraestructure.Application.V1.Repository
{
    public class AlumnoRepository : IAlumnoRepository
    {
        public Task<IList<AlumnoDTO>> GetAll(string curso)
        {


            IList<AlumnoDTO> data = new List<AlumnoDTO> 
            {
               new AlumnoDTO{
                    Nombre= "Juanito",
                    Apellido = "Perez",
                    FechaNacimiento = "13/02/2005",
                    Edad = 13,
                    NroLista = 1
               },
               new AlumnoDTO{
                    Nombre= "Maria",
                    Apellido = "Parra",
                    FechaNacimiento = "11/05/2006",
                    Edad = 12,
                    NroLista = 2
               }
            };
            return Task.FromResult(data);
            
        }
    }
}
