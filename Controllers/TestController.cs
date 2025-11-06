using Microsoft.AspNetCore.Mvc;

namespace Core_OpenCloseCircuit.Controllers
{
    public class TestController : ControllerBase
    {
        private readonly IHttpClientFactory _factory;
        public TestController(IHttpClientFactory factory)
        {
            _factory = factory;
        }

        [HttpGet("call")]
        public async Task<IActionResult> CallApi()
        {
            var client = _factory.CreateClient("ExternalApi");

            try
            {
                // Change this URL to make it fail intentionally
                var response = await client.GetAsync("https://localhost:9999/fake-url");

                if (!response.IsSuccessStatusCode)
                {
                    return StatusCode((int)response.StatusCode, "External API returned an error");
                }

                return Ok(await response.Content.ReadAsStringAsync());
            }
            catch (Exception ex)
            {
                return StatusCode(503, $"Circuit breaker active or API failed: {ex.Message}");
            }
        }
        [HttpGet("call2")]
        public async Task<IActionResult> CallApi2()
        {
            var client = _factory.CreateClient("ExternalApi");

            var response = await client.GetAsync("https://localhost:9999/fake-url");

            return Ok(await response.Content.ReadAsStringAsync());
        }
    }
}
