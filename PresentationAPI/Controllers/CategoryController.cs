using BLL.DTOs;
using BLL.Services;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Cors;

namespace Inventory_Tracker_API.Controllers
{
    [EnableCors("*", "*", "*")]
    [RoutePrefix("api/category")]
    public class CategoryController : ApiController
    {
        [HttpGet]
        [Route("all")]
        public HttpResponseMessage GetAll()
        {
            var data = CategoryServices.GetAll();
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }

        [HttpGet]
        [Route("{id}")]
        public HttpResponseMessage Get(int id)
        {
            var data = CategoryServices.Get(id);
            if (data == null) return Request.CreateResponse(HttpStatusCode.NotFound, "Category not found");
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }

        [HttpPost]
        [Route("create")]
        public HttpResponseMessage Create(CategoryDTO dto)
        {
            var data = CategoryServices.Create(dto);
            return Request.CreateResponse(HttpStatusCode.Created, data);
        }

        [HttpPut]
        [Route("update/{id}")]
        public HttpResponseMessage Update(int id, CategoryDTO dto)
        {
            dto.Id = id;
            var data = CategoryServices.Update(dto);
            if (data == null) return Request.CreateResponse(HttpStatusCode.NotFound, "Category not found");
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }

        [HttpDelete]
        [Route("delete/{id}")]
        public HttpResponseMessage Delete(int id)
        {
            var data = CategoryServices.Delete(id);
            if (data == null) return Request.CreateResponse(HttpStatusCode.NotFound, "Category not found");
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }
    }
}
