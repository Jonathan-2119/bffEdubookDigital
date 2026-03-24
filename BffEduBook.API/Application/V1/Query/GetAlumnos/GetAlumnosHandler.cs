using BffEduBook.Domain.Application.V1.DTO;
using BffEduBook.Domain.Application.V1.Repository;
using MediatR;

namespace BffEduBook.API.Application.V1.Query.GetAlumnos
{
    public class GetAlumnosHandler(IAlumnoRepository alumnoRepository) : IRequestHandler<GetAlumnosRequest, GetAlumnosResponse>
    {
        public async Task<GetAlumnosResponse> Handle(GetAlumnosRequest request, CancellationToken cancellationToken)
        {
            if (request == null) { throw new BadHttpRequestException("Request no puede ser nulo"); };
            if (string.IsNullOrWhiteSpace(request.Curso)) { throw new BadHttpRequestException("Parametro curso no puede ser nulo"); }

            IList<AlumnoDTO> dataRepository = await alumnoRepository.GetAll(request.Curso);

            GetAlumnosResponse data = GetAlumnosMapper.MapToGetAlumnosResponse(dataRepository);
            data.curso = request.Curso;
            return data;
      
        }
    }
}
