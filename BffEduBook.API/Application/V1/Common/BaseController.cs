using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace BffEduBook.API.Application.V1.Common
{
    public abstract class BaseController : ControllerBase
    {
        private readonly IMediator _mediator;

        protected BaseController(IMediator mediator)
        {
            _mediator = mediator;
        }

        protected async Task<IActionResult> RunHandler<TResponse>(IRequest<TResponse> request)
        {
            var response = await _mediator.Send(request);
            return Ok(response);
        }
    }
}