using BLL.DTOs;
using BLL.Services;
using System;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Cors;

namespace Inventory_Tracker_API.Controllers
{
    [EnableCors("*", "*", "*")]
    [RoutePrefix("api/transaction")]
    public class TransactionController : ApiController
    {
        [HttpGet]
        [Route("all")]
        public HttpResponseMessage GetAll()
        {
            var data = TransactionServices.GetAll();
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }

        [HttpGet]
        [Route("product/{id}")]
        public HttpResponseMessage GetByProduct(int id)
        {
            var data = TransactionServices.GetByProduct(id);
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }

        [HttpGet]
        [Route("range")]
        public HttpResponseMessage GetByDateRange([FromUri] DateTime from, [FromUri] DateTime to)
        {
            var data = TransactionServices.GetByDateRange(from, to);
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }

        [HttpPost]
        [Route("create")]
        public HttpResponseMessage Create(StockTransactionDTO dto)
        {
            var data = TransactionServices.Create(dto);
            if (data == null)
                return Request.CreateResponse(HttpStatusCode.BadRequest, "Invalid transaction or insufficient stock");

            return Request.CreateResponse(HttpStatusCode.Created, data);
        }
    }
}
