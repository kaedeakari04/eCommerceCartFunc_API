using eCommerceCartFunc_AppService_;
using eCommerceCartFunc_Models_;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using eCommerceCartFunc_API.Models;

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
            if (!appService.cartHasItems())
            {
                return Ok("Your Cart is Empty.");
            }

            var product = appService.viewMyCart();
            return Ok(product);
        }

        [HttpPost]
        public IActionResult AddItemToCart([FromBody] AddToCartReq cartReq)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }

            if (!appService.isProductValid(cartReq.ProductCode))
            {
                return NotFound($"'{cartReq.ProductCode}' is not a valid product code.");
            }

            bool success = appService.addToCart(cartReq.ProductCode, cartReq.Quantity);
            
            if (!success)
            {
                string checkQuantity = cartReq.Quantity <= 0 ? "Quantity must be greater than 0"
                                                             : "Your cart has reached its maximum limit";

                return BadRequest(checkQuantity);
            }

            string productName = appService.GetProductName(cartReq.ProductCode);
            return StatusCode(201, $"{productName} successfully added to cart.");
        }

        [HttpDelete("{productCode}")]
        public IActionResult RemoveItem(string productCode)
        {
            if (!appService.cartHasItems())
            {
                return BadRequest("Cart is already empty.");
            }

            if (!appService.validateRemove(productCode, 0))
            {
                return NotFound($"'{productCode}' is not in the cart or is an invalid product code.");
            }

            string productName = appService.GetProductName(productCode);
            appService.removeItem(productCode);

            return Ok($"{productName} successfully removed from cart.");
        }

        [HttpDelete]
        public IActionResult ClearCart()
        {
            if (!appService.cartHasItems()) 
            { 
                return BadRequest("Cart is already empty."); 
            }

            appService.clearCart();
            return Ok("Cart has been successfully cleared.");
        }

    }
}
