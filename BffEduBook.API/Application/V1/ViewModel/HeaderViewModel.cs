using Microsoft.AspNetCore.Mvc;

namespace BffEduBook.API.Application.V1.ViewModel
{
    public class HeaderViewModel
    {
        [FromHeader(Name = "Authorization")]
        public string Authorization { get; set; }
    }
}
