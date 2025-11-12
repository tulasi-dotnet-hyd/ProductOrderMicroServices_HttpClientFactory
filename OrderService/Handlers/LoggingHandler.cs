using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace OrderService.Handlers
{
    public class LoggingHandler : DelegatingHandler
    {
        private readonly ILogger<LoggingHandler> _logger;

        public LoggingHandler(ILogger<LoggingHandler> logger)
        {
            _logger = logger;
        }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            _logger.LogInformation("➡ Sending HTTP request: {method} {url}", request.Method, request.RequestUri);

            var response = await base.SendAsync(request, cancellationToken);

            _logger.LogInformation("⬅ Received HTTP response: {statusCode} for {url}",
                response.StatusCode,
                request.RequestUri); // ✅ fixed here

            return response;
        }
    }
}
