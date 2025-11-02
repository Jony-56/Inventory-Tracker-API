using BLL.DTOs;
using BLL.Services;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Cors;

namespace Inventory_Tracker_API.Controllers
{
    [EnableCors("*", "*", "*")]
    [RoutePrefix("api/product")]
    public class ProductController : ApiController
    {
        [HttpGet]
        [Route("all")]
        public HttpResponseMessage GetAll()
        {
            var data = ProductServices.GetAll();
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }

        [HttpGet]
        [Route("{id}")]
        public HttpResponseMessage Get(int id)
        {
            var data = ProductServices.Get(id);
            if (data == null) return Request.CreateResponse(HttpStatusCode.NotFound, "Product not found");
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }

        [HttpPost]
        [Route("create")]
        public HttpResponseMessage Create(ProductDTO dto)
        {
            var data = ProductServices.Create(dto);
            return Request.CreateResponse(HttpStatusCode.Created, data);
        }

        [HttpPut]
        [Route("update/{id}")]
        public HttpResponseMessage Update(int id, ProductDTO dto)
        {
            dto.Id = id;
            var data = ProductServices.Update(dto);
            if (data == null) return Request.CreateResponse(HttpStatusCode.NotFound, "Product not found");
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }

        [HttpDelete]
        [Route("delete/{id}")]
        public HttpResponseMessage Delete(int id)
        {
            var data = ProductServices.Delete(id);
            if (data == null) return Request.CreateResponse(HttpStatusCode.NotFound, "Product not found");
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }

        // --------- Extra Features ---------

        [HttpGet]
        [Route("lowstock/{threshold}")]
        public HttpResponseMessage LowStock(int threshold)
        {
            var data = ProductServices.GetLowStock(threshold);
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }

        [HttpGet]
        [Route("value")]
        public HttpResponseMessage InventoryValue()
        {
            var total = ProductServices.GetTotalInventoryValue();
            return Request.CreateResponse(HttpStatusCode.OK, new { TotalValue = total });
        }

        [HttpGet]
        [Route("search/{keyword}")]
        public HttpResponseMessage Search(string keyword)
        {
            var data = ProductServices.SearchByName(keyword);
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }
    }
}
