using Microsoft.AspNetCore.Mvc;
using Orders.Core.ViewModels;
using Orders.Infrastructure.Services.HttpRequests;
using static System.Net.WebRequestMethods;

namespace Orders.API.Controllers
{
    public class PostController : Controller
    {
        private readonly IHttpRequestService _http;
        public PostController(IHttpRequestService http)
        {
            _http = http;
        }

        public async Task<IActionResult> Index()
        {
            //object is the what will be sent if sth wrong happens
            //List of PostVm is the data received and then we send the link and the httpmethod which in  our case is get
            var result =await _http.SendRequest<List<PostViewModel>,object>("https://jsonplaceholder.typicode.com/posts",HttpMethod.Get);
                
            return View(result.SuccessResult);
        }
    }
}
