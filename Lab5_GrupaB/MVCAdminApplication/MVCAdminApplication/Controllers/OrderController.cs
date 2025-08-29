using GemBox.Document;
using Microsoft.AspNetCore.Mvc;
using MVCAdminApplication.Models;
using Newtonsoft.Json;
using System.Text;

namespace MVCAdminApplication.Controllers
{
    public class OrderController : Controller
    {
        public OrderController() { 
            ComponentInfo.SetLicense("FREE-LIMITED-KEY");

        }
        public IActionResult Index()
        {
            HttpClient client = new HttpClient();
            string URL = "http://localhost:5054/api/Admin/GetAllOrders";
            HttpResponseMessage response = client.GetAsync(URL).Result;

            var data = response.Content.ReadAsAsync<List<Order>>().Result;
            return View(data);
        }

        public IActionResult Details(Guid Id)
        {
            HttpClient client = new HttpClient();
            string URL = "http://localhost:5054/api/Admin/GetDetailsForOrder";
            var model = new
            {
                Id = Id
            };
            HttpContent content = new StringContent(JsonConvert.SerializeObject(model), Encoding.UTF8, "application/json");

            HttpResponseMessage response = client.PostAsync(URL, content).Result;

            var data = response.Content.ReadAsAsync<Order>().Result;
            return View(data);
        }
        public IActionResult CreateInvoice(Guid Id)
        {
            HttpClient client = new HttpClient();
            string URL = "http://localhost:5054/api/Admin/GetDetailsForOrder";
            var model = new
            {
                Id = Id
            };
            HttpContent content = new StringContent(JsonConvert.SerializeObject(model), Encoding.UTF8, "application/json");

            HttpResponseMessage response = client.PostAsync(URL, content).Result;

            var data = response.Content.ReadAsAsync<Order>().Result;

            var templatePath = Path.Combine(Directory.GetCurrentDirectory(), "movies.odt");
            var document = DocumentModel.Load(templatePath);
            document.Content.Replace("{{ticketnumber}}", data.Id.ToString());
            document.Content.Replace("{{customerdetails}}", data.Owner.FirstName.ToString());
            StringBuilder sb = new StringBuilder();
            var total = 0.0;
            foreach (var item in data.ProductInOrders)
            {
                sb.AppendLine("Movie " + item.OrderedProduct.Movie + "has quantity " + item.Quantity + "with price " + item.OrderedProduct.Price);
                total += (item.Quantity * item.OrderedProduct.Price);
            }
            document.Content.Replace("{{listmovies}}", sb.ToString());
            document.Content.Replace("{{totalprice}}", total.ToString() + "$");
            var stream = new MemoryStream();
            document.Save(stream, new PdfSaveOptions());
            return File(stream.ToArray(), new PdfSaveOptions().ContentType, "movies.pdf");
            
        }
    }
}
