using BffEduBook.Domain.Application.V1.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BffEduBook.Domain.Application.V1.Repository
{
    public interface IAlumnoRepository
    {
        public Task<IList<AlumnoDTO>> GetAll(string curso);
    }
}
