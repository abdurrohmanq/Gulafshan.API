using Microsoft.AspNetCore.Http;

namespace Gulafshan.Client
{
    public class AuthenticationDelegatingHandler : DelegatingHandler
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public AuthenticationDelegatingHandler(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor ?? throw new ArgumentNullException("httpContextAccessor");
        }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            if (_httpContextAccessor.HttpContext.Request.Headers.TryGetValue("Authorization", out var accessToken))
            {
                request.Headers.Add("Authorization", $"{accessToken}");
            }

            return await base.SendAsync(request, cancellationToken);
        }
    }
}
