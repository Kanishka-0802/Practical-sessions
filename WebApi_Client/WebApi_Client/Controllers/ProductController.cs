using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using WebApi_Client.Models;
using Newtonsoft.Json;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;

namespace WebApi_Client.Controllers
{
    public class ProductController : Controller
    {
        private readonly string baseUrl = "https://localhost:44340/api/";


        // GET: Product
        public ActionResult Index()
        {
            return View();
        }

        // Display all products
        public async Task<ActionResult> DisplayProducts()
        {
            IEnumerable<MVCProduct> productslist = null;

            using (var webclient = new HttpClient())
            {
                webclient.BaseAddress = new Uri(baseUrl);
                var response = await webclient.GetAsync("product");

                if (response.IsSuccessStatusCode)
                {
                    var resultdata = await response.Content.ReadAsStringAsync();
                    productslist = JsonConvert.DeserializeObject<List<MVCProduct>>(resultdata);
                }
                else
                {
                    productslist = Enumerable.Empty<MVCProduct>();
                    ModelState.AddModelError("", "Server error. Please contact administrator.");
                }
            }

            return View(productslist);
        }

        [HttpGet]
        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<ActionResult> Create(MVCProduct mvcprd)
        {
            if (!ModelState.IsValid)
            {
                return View(mvcprd);
            }

            using (var webclient = new HttpClient())
            {
                webclient.BaseAddress = new Uri(baseUrl);
                var response = await webclient.PostAsJsonAsync("product", mvcprd);

                if (response.IsSuccessStatusCode)
                {
                    return RedirectToAction("DisplayProducts");
                }

                ModelState.AddModelError("", "Insertion Failed.. try again later");
                return View(mvcprd);
            }
        }

        [HttpGet]
        public async Task<ActionResult> Edit(int id)
        {
            if (id == 0)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            MVCProduct product = null;
            using (var webclient = new HttpClient())
            {
                webclient.BaseAddress = new Uri(baseUrl);
                var response = await webclient.GetAsync("product/" + id);

                if (response.IsSuccessStatusCode)
                {
                    var resultdata = await response.Content.ReadAsStringAsync();
                    product = JsonConvert.DeserializeObject<MVCProduct>(resultdata);
                }
                else
                {
                    ModelState.AddModelError("", "Some Error Occurred..");
                }
            }

            if (product == null)
            {
                return HttpNotFound();
            }

            return View(product);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(MVCProduct p)
        {
            if (!ModelState.IsValid)
            {
                return View(p);
            }

            using (var webclient = new HttpClient())
            {
                webclient.BaseAddress = new Uri(baseUrl);
                var response = await webclient.PutAsJsonAsync("product/" + p.Id, p);

                if (response.IsSuccessStatusCode)
                {
                    return RedirectToAction("DisplayProducts");
                }

                ModelState.AddModelError("", "Error Occurred..");
                return View(p);
            }
        }

        [HttpGet]
        public async Task<ActionResult> Delete(int id)
        {
            if (id == 0)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            MVCProduct product = null;
            using (var webclient = new HttpClient())
            {
                webclient.BaseAddress = new Uri(baseUrl);
                var response = await webclient.GetAsync("product/" + id);

                if (response.IsSuccessStatusCode)
                {
                    var resultdata = await response.Content.ReadAsStringAsync();
                    product = JsonConvert.DeserializeObject<MVCProduct>(resultdata);
                }
            }

            if (product == null)
            {
                return HttpNotFound();
            }

            return View(product);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteConfirmed(int id)
        {
            using (var webclient = new HttpClient())
            {
                webclient.BaseAddress = new Uri(baseUrl);
                var response = await webclient.DeleteAsync("product/" + id);

                if (response.IsSuccessStatusCode)
                {
                    return RedirectToAction("DisplayProducts");
                }

                ModelState.AddModelError("", "Error Occurred..");
                return RedirectToAction("Index");
            }
        }
        [HttpGet]
        public async Task<ActionResult> Details(int id)
        {
            if (id == 0)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            MVCProduct product = null;
            using (var webclient = new HttpClient())
            {
                webclient.BaseAddress = new Uri(baseUrl);
                var response = await webclient.GetAsync("product/" + id);

                if (response.IsSuccessStatusCode)
                {
                    var resultdata = await response.Content.ReadAsStringAsync();
                    product = JsonConvert.DeserializeObject<MVCProduct>(resultdata);
                }
                else
                {
                    ModelState.AddModelError("", "Some Error Occurred..");
                }
            }

            if (product == null)
            {
                return HttpNotFound();
            }

            return View(product);
        }

    }
}
