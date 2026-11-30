
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace Orders.Infrastructure.Services.HttpRequests
{
    public interface IBaseRequestBody
    {
    }

    public class JsonRequestBody : StringContent, IBaseRequestBody
    {
        public JsonRequestBody(object content)
            : this(JsonConvert.SerializeObject(content, new JsonSerializerSettings
            {
                ContractResolver = new CamelCasePropertyNamesContractResolver()
            }))
        {
        }

        public JsonRequestBody(string content)
            : base(content, Encoding.UTF8, "application/json")
        {
        }

        public JsonRequestBody(string content, Encoding encoding)
            : base(content, encoding)
        {
        }

        public JsonRequestBody(string content, Encoding encoding, string mediaType)
            : base(content, encoding, mediaType)
        {
        }
    }

    public class FormDataRequestBody : FormUrlEncodedContent, IBaseRequestBody
    {
        public FormDataRequestBody(IEnumerable<KeyValuePair<string, string>> nameValueCollection)
            : base(nameValueCollection)
        {
        }
    }

    public class Response
    {
        public bool Success { get; set; }
        public int StatusCode { get; set; }
    }

    public class UnionResponse<TSuccess, TError> : Response
    {
        public TSuccess SuccessResult { get; set; }
        public TError ErrorResult { get; set; }
    }

    public class HttpRequestService : IHttpRequestService
    {
        private readonly HttpClient _httpClient;
        private readonly JsonSerializerSettings _serializerSettings;
        private readonly Dictionary<string, string> _headers;
        private readonly Dictionary<string, string> _queryParams;

        public HttpRequestService(IHttpClientFactory clientFactory)
        {
            _httpClient = clientFactory.CreateClient();
            _headers = new Dictionary<string, string>();
            _queryParams = new Dictionary<string, string>();
            _serializerSettings = new JsonSerializerSettings
            {
                ContractResolver = new CamelCasePropertyNamesContractResolver()
            };
        }

        public void AddOrSetHeader(string key, string value)
        {
            _headers[key] = value;
        }

        public void AddOrSetQueryParams(string key, string value)
        {
            _queryParams[key] = value;
        }

        public async Task<UnionResponse<TSuccess, TError>> SendRequest<TSuccess, TError>(string url, HttpMethod method, IBaseRequestBody reqBody = null)
        {
            var result = await Send(url, method, reqBody);
            _headers.Clear();

            var resContent = await result.Content.ReadAsStringAsync();
            if (result.IsSuccessStatusCode)
            {
                return new UnionResponse<TSuccess, TError>
                {
                    StatusCode = (int)result.StatusCode,
                    Success = true,
                    SuccessResult = JsonConvert.DeserializeObject<TSuccess>(resContent, _serializerSettings)
                };
            }

            return new UnionResponse<TSuccess, TError>
            {
                ErrorResult = JsonConvert.DeserializeObject<TError>(resContent, _serializerSettings)
            };
        }

        public async Task<Response> SendRequest(string url, HttpMethod method, IBaseRequestBody reqBody = null)
        {
            var result = await Send(url, method, reqBody);
            _headers.Clear();
            if (result.IsSuccessStatusCode)
            {
                return new Response
                {
                    StatusCode = (int)result.StatusCode,
                    Success = true
                };
            }

            return new Response
            {
                StatusCode = (int)result.StatusCode,
                Success = false
            };
        }

        #region PrivateHelpers

        private async Task<HttpResponseMessage> Send(string url, HttpMethod method, IBaseRequestBody reqBody = null)
        {
            if (_queryParams.Any())
            {
                url = url + "?";

                foreach (var queryParam in _queryParams)
                {
                    url = url + queryParam.Key + "=" + queryParam.Value + "&";
                }

            }

            var message = new HttpRequestMessage
            {
                RequestUri = new Uri(url),
                Method = method
            };

            if (_headers.Any())
            {
                foreach (var header in _headers)
                {
                    message.Headers.Add(header.Key, header.Value);
                }
            }

            if (reqBody != null)
            {
                if (reqBody is JsonRequestBody body)
                {
                    message.Content = body;
                }
                else
                {
                    message.Content = (FormDataRequestBody)reqBody;
                }
            }

            return await _httpClient.SendAsync(message);
        }

        #endregion
    }
}
