using BLL.DTOs;
using BLL.Services;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Cors;

namespace Inventory_Tracker_API.Controllers
{
    [EnableCors("*", "*", "*")]
    [RoutePrefix("api/supplier")]
    public class SupplierController : ApiController
    {
        [HttpGet]
        [Route("all")]
        public HttpResponseMessage GetAll()
        {
            var data = SupplierServices.GetAll();
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }

        [HttpGet]
        [Route("{id}")]
        public HttpResponseMessage Get(int id)
        {
            var data = SupplierServices.Get(id);
            if (data == null) return Request.CreateResponse(HttpStatusCode.NotFound, "Supplier not found");
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }

        [HttpPost]
        [Route("create")]
        public HttpResponseMessage Create(SupplierDTO dto)
        {
            var data = SupplierServices.Create(dto);
            return Request.CreateResponse(HttpStatusCode.Created, data);
        }

        [HttpPut]
        [Route("update/{id}")]
        public HttpResponseMessage Update(int id, SupplierDTO dto)
        {
            dto.Id = id;
            var data = SupplierServices.Update(dto);
            if (data == null) return Request.CreateResponse(HttpStatusCode.NotFound, "Supplier not found");
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }

        [HttpDelete]
        [Route("delete/{id}")]
        public HttpResponseMessage Delete(int id)
        {
            var data = SupplierServices.Delete(id);
            if (data == null) return Request.CreateResponse(HttpStatusCode.NotFound, "Supplier not found");
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }
    }
}
