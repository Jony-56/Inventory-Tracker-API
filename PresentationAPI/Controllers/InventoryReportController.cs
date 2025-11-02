using BLL.Services;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Cors;

namespace Inventory_Tracker_API.Controllers
{
    [EnableCors("*", "*", "*")]
    [RoutePrefix("api/report")]
    public class InventoryReportController : ApiController
    {
        [HttpGet]
        [Route("summary")]
        public HttpResponseMessage GetSummary()
        {
            var summary = InventoryReportServices.GetSummary();
            return Request.CreateResponse(HttpStatusCode.OK, summary);
        }
    }
}
