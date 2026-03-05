using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebApplication8.Models;

namespace WebApplication8.Controllers
{
    public class NorthwindController : Controller
    {
        public ActionResult Orders()
        {
            NorthwindDbManager mgr = new NorthwindDbManager(Properties.Settings.Default.ConStr);
            OrdersViewModel vm = new OrdersViewModel
            {
                Orders = mgr.GetOrders()
            };

            return View(vm);
        }

        public ActionResult OrderDetailsIndex()
        {
            return View();
        }

        public ActionResult OrderDetails(int year = 1997)
        {
            NorthwindDbManager mgr = new NorthwindDbManager(Properties.Settings.Default.ConStr);

            OrderDetailsViewModel vm = new OrderDetailsViewModel
            {
                OrderDetails = mgr.GetOrderDetails(year),
                TodaysDate = DateTime.Today
            };
            return View(vm);
        }

        public ActionResult OrderByYear(int year, string country)
        {
            NorthwindDbManager mgr = new NorthwindDbManager(Properties.Settings.Default.ConStr);
            OrdersViewModel vm = new OrdersViewModel
            {
                Orders = mgr.GetOrdersByYear(year, country)
            };
            return View(vm);
        }

        public ActionResult Categories()
        {
            NorthwindDbManager mgr = new NorthwindDbManager(Properties.Settings.Default.ConStr);
            CategoriesViewModel vm = new CategoriesViewModel
            {
                Categories = mgr.GetCategories()
            };
            return View(vm);
        }

        public ActionResult Products(int categoryId)
        {
            NorthwindDbManager mgr = new NorthwindDbManager(Properties.Settings.Default.ConStr);
            ProductsViewModel vm = new ProductsViewModel
            {
                Products = mgr.GetProductsForCategory(categoryId),
               CategoryName = mgr.GetCategoryName(categoryId)
            };

            return View(vm);
        }

        public ActionResult SearchProducts()
        {
            return View();
        }

        public ActionResult SearchResults(string searchText)
        {
            NorthwindDbManager mgr = new NorthwindDbManager(Properties.Settings.Default.ConStr);
            SearchResultsViewModel vm = new SearchResultsViewModel
            {
                Products = mgr.SearchProducts(searchText),
                SearchText = searchText
            };

            return View(vm);
        }
    }
}

//Create an application that has two pages:
// /northwind/categories
// /northwind/products

//On the categories page, display a list of all categories in the northwind database
//(id, name, description). The name of the category should be a link, that when clicked
//takes the user to the products page. On the products page, only the products
//for the category that was clicked on should be displayed. Additionally, on top of
//the products page, have an H1 that says "Products for Category {CategoryName}"