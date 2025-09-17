using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace SignalRNotify.Controllers
{
    public class NotifyController : ApiController
    {
        [HttpGet]
        [Route("api/Notify/Send")]
        public bool SendNotification(string name, string message)
        {
            try
            {
                NotifyHub oHub = new NotifyHub();
                oHub.Send(name, message);
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
