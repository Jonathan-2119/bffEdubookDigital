using Microsoft.AspNetCore.Mvc;
using System.Net;
using MediatR;
using BffEduBook.API.Application.V1.Query.GetAlumnos;
using BffEduBook.API.Application.V1.Common;

namespace BffEduBook.API.Application.V1.Controllers
{
    [ApiController]
    [Route("api/alumno")]
    public class AlumnoController : BaseController
    {
        public AlumnoController(IMediator mediator) : base(mediator)
        {
        }

        /// <summary>
        /// Obtener alumnos por curso
        /// </summary>
        /// <remarks>
        /// Este endpoint permite obtener la lista de alumnos filtrados por curso.
        /// 
        /// ### Sample request:
        ///     GET /api/alumno?curso=5A
        /// </remarks>
        /// <response code="200">Respuesta correcta</response>
        /// <response code="400">Parámetros inválidos</response>
        /// <response code="500">Error interno</response>
        [HttpGet("{curso}")]
        [ProducesResponseType(typeof(GetAlumnosResponse), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetAlumnos([FromQuery] GetAlumnosRequest request)
        {
            return await RunHandler(request);
        }
    }
}