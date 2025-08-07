using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using StoreApp.Entities.Models;
using StoreApp.Infastructure.Extensions;
using StoreApp.Services.Contracts;
using System.Dynamic;

namespace StoreApp.Pages
{

    // razor pages kullanýldý...
    public class CartModel : PageModel
    {
        private readonly IServiceManager _serviceManager;
        public Cart Cart { get; set; }

        public CartModel(IServiceManager serviceManager, Cart cartService) // cartService SessionCart olarak inject edilecek. ServiceExtension.ConfigureServiceRegistration() içinde yapýldý. 32.satýr
        {
            _serviceManager = serviceManager;
            Cart = cartService;
        }
        
        public string ReturnUrl { get; set; } = "/";

        public void OnGet(string returnUrl)
        {
            ReturnUrl = returnUrl ?? "/";
         // Cart = HttpContext.Session.GetJson<Cart>("Cart") ?? new Cart();
        }

        public IActionResult OnPost(int productId, string returnUrl)
        {
           Product? product = _serviceManager.ProductService.GetOneProduct(productId, false);
            
            if(product is not null)
            {
                // Cart = HttpContext.Session.GetJson<Cart>("Cart") ?? new Cart();       -> SessionCart içinde zaten yapýlýyor.
                Cart.AddItem(product, 1);
                // HttpContext.Session.SetJson("Cart", Cart);        -> SessionCart içinde zaten yapýlýyor.
            }
            return RedirectToPage(new {returnUrl = returnUrl}); // returnUrl
        }

        public IActionResult OnPostRemove(int id, string returnUrl)
        {
         // Cart = HttpContext.Session.GetJson<Cart>("Cart") ?? new Cart();
            Cart.RemoveLine(Cart.Lines.First(cl => cl.Product.ProductId.Equals(id)).Product);
         // HttpContext.Session.SetJson("Cart", Cart);
            return Page(); 
        }

    }
}
