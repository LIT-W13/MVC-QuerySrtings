using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebApplication8.Models;

namespace WebApplication8.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult FormPost(string firstName, string lastName)
        {
            FormPostViewModel vm = new FormPostViewModel
            {
                FirstName = firstName,
                LastName = lastName
            };
            return View(vm);
        }
    }
}