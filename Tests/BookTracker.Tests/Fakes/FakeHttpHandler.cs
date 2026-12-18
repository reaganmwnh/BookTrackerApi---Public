
namespace BookTracker.Tests.Fakes
{
    public class FakeHttpHandler : HttpMessageHandler
    {
        private readonly Func<HttpRequestMessage, HttpResponseMessage> _function;

        public  HttpRequestMessage? LastRequest { get; private set;  }
        public FakeHttpHandler(Func<HttpRequestMessage, HttpResponseMessage> function)
        {
            _function = function;
        }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            LastRequest = request;
            return Task.FromResult(_function(LastRequest));
        }
    }
}
