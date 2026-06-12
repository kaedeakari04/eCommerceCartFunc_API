using eCommerceCartFunc_AppService_;
using eCommerceCartFunc_Models_;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace eCommerceCartFunc_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CartController : ControllerBase
    {
        private readonly CartAppService appService;
        
        public CartController()
        {
            appService = new CartAppService();
        }

        [HttpGet]
        public ActionResult<IEnumerable<Product>> GetAllCartItems()
        {
            var product = appService.viewMyCart();
            return Ok(product);
        }

        [HttpGet("fashion")]
        public IActionResult GetFashionProducts()
        {
            var items = appService.getFashionProducts();

            if (items == null || items.Count == 0)
                return NotFound();

            return Ok(items);
        }
    }
}
