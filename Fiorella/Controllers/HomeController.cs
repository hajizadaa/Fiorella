using System.Diagnostics;
using Fiorella.Model;
using Fiorella.ViewModels;
using Microsoft.AspNetCore.Mvc;


namespace Fiorella.Controllers;

public class HomeController : Controller
{
    public ActionResult Index()
    {
        Model.Product product1 = new Product()
        {
            Name = "Palma",
            ImageUrl = "shop-14-img.jpg",
            Price = 12
        };
        Model.Product product2 = new Product()
        {
            Name = "Palma",
            ImageUrl = "shop-14-img.jpg",
            Price = 12
        };
        Model.Product product3 = new Product()
        {
            Name = "Palma",
            ImageUrl = "shop-14-img.jpg",
            Price = 12
        };
        Model.Product product4 = new Product()
        {
            Name = "Palma",
            ImageUrl = "shop-14-img.jpg",
            Price = 12
        };
        Model.Product product5 = new Product()
        {
            Name = "Palma",
            ImageUrl = "shop-14-img.jpg",
            Price = 12
        };
        List<Model.Product> products = [product1, product2, product3, product4, product5];
        ViewModels.HomeVM homeVm = new HomeVM();
        homeVm.Products = products;
        return View(homeVm);
    }

    public IActionResult Detail()
    {
        
    }
}