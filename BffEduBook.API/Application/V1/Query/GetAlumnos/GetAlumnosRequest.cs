using BffEduBook.API.Application.V1.ViewModel;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using MediatR;

namespace BffEduBook.API.Application.V1.Query.GetAlumnos
{
    public class GetAlumnosRequest : IRequest<GetAlumnosResponse>
    {
        public GetAlumnosRequest(){}
        public GetAlumnosRequest(HeaderViewModel header) {
            Header = header;
        }

        /// <summary>
        /// Header necesarios para la solicitud
        /// </summary>
        internal HeaderViewModel Header { get; set; }

        /// <summary>
        /// Curso a consultar
        /// </summary>
        [FromRoute(Name = "curso")]
        [Required]
        public string Curso { get; set; }

    }
}
