using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ECommerceApi.Data;

namespace ECommerceApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ECommerceApiController : ControllerBase
    {
        private ApplicationDbContext _context; 

        public ECommerceApiController (ApplicationDbContext context)
        {
            _context = context;
        }




    }
}
