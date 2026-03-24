using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BffEduBook.Domain.Application.V1.DTO
{
    public class AlumnoDTO
    {
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string FechaNacimiento { get; set; }
        public int Edad { get; set; }
        public int NroLista { get; set; }
    }
}
