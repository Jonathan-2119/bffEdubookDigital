using System.Net;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace BffEduBook.API.Application.V1.ViewModel
{
    public class BaseResponseViewModel
    {
        [JsonPropertyName("httpCode")]
        public int HttpCode { get; set; }

        [JsonPropertyName("httpMessage")]
        public string HttpMessage { get; set; }

        [JsonPropertyName("internal_id")]
        public string InternalId { get; set; }

        [JsonPropertyName("userFriendlyError")]
        public string UserFriendlyError { get; set; }

        [JsonPropertyName("moreInformation")]
        public string MoreInformation { get; set; }

        public BaseResponseViewModel()
        {
            HttpCode = 200;
            HttpMessage = HttpStatusCode.OK.ToString();
            UserFriendlyError = "";
            MoreInformation = "";
            InternalId = "-";
        }

        public override string ToString()
        {
            return JsonSerializer.Serialize(this);
        }
    }
}
