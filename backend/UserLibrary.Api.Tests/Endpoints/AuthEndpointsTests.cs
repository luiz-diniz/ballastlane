using System.Net;
using System.Net.Http.Json;
using UserLibrary.Application.DTOs.Auth;
using UserLibrary.Infrastructure.Persistence;

namespace UserLibrary.Api.Tests.Endpoints
{
    public class AuthEndpointsTests : IClassFixture<ApiFactory>
    {
        private readonly HttpClient _client;

        public AuthEndpointsTests(ApiFactory factory)
        {
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task Login_WithTheSeededDemoCredentials_ReturnsAToken()
        {
            var response = await _client.PostAsJsonAsync("/api/auth/login", new
            {
                email = DatabaseSeeder.DemoEmail,
                password = DatabaseSeeder.DemoPassword
            });

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var body = await response.Content.ReadFromJsonAsync<AuthResponse>();

            Assert.False(string.IsNullOrWhiteSpace(body!.JwtToken));
        }

        [Fact]
        public async Task Login_IsCaseInsensitiveOnTheEmail()
        {
            var response = await _client.PostAsJsonAsync("/api/auth/login", new
            {
                email = DatabaseSeeder.DemoEmail.ToUpperInvariant(),
                password = DatabaseSeeder.DemoPassword
            });

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task Login_WithAWrongPassword_Returns401()
        {
            var response = await _client.PostAsJsonAsync("/api/auth/login", new
            {
                email = DatabaseSeeder.DemoEmail,
                password = "definitely-wrong"
            });

            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task Login_WithAnUnknownEmail_Returns401()
        {
            var response = await _client.PostAsJsonAsync("/api/auth/login", new
            {
                email = "ghost@example.com",
                password = DatabaseSeeder.DemoPassword
            });

            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task Login_WithAMalformedEmail_Returns400()
        {
            var response = await _client.PostAsJsonAsync("/api/auth/login", new
            {
                email = "not-an-email",
                password = DatabaseSeeder.DemoPassword
            });

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Fact]
        public async Task Login_WithoutAPassword_Returns400()
        {
            var response = await _client.PostAsJsonAsync("/api/auth/login", new { email = DatabaseSeeder.DemoEmail });

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }
    }
}
