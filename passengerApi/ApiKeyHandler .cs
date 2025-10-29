using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using System.Linq;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;
using Newtonsoft.Json;

namespace PassengerApi
{
    public class ApiKeyHandler : DelegatingHandler
    {
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            if (!request.Headers.Contains("X-API-KEY"))
            {
                return request.CreateResponse(HttpStatusCode.Unauthorized, "Missing API Key");
            }

            string apiKey = request.Headers.GetValues("X-API-KEY").FirstOrDefault();
            string content = await request.Content.ReadAsStringAsync();

            if (string.IsNullOrWhiteSpace(content))
            {
                return request.CreateResponse(HttpStatusCode.Unauthorized, "Empty request body");
            }

            dynamic json = JsonConvert.DeserializeObject(content);
            string companyId = json?.CompanyId;

            var validKeys = new Dictionary<string, string>
        {
            { "BusCompanyX", "keyX123" },
            { "BusCompanyY", "keyY456" },
            { "BusCompanyZ", "keyZ789" }
        };

            string expectedKey;
            if (!validKeys.TryGetValue(companyId, out expectedKey) || apiKey != expectedKey)
            {
                return request.CreateResponse(HttpStatusCode.Unauthorized, "Invalid API Key");
            }

            // إذا كل شيء صحيح، تابع الطلب
            return await base.SendAsync(request, cancellationToken);
        }
    }
}

