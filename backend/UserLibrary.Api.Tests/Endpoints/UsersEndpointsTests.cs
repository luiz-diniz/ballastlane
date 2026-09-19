using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using UserLibrary.Application.DTOs.Auth;
using UserLibrary.Application.DTOs.User;
using UserLibrary.Infrastructure.Persistence;

namespace UserLibrary.Api.Tests.Endpoints
{
    public class UsersEndpointsTests : IClassFixture<ApiFactory>
    {
        private readonly HttpClient _client;

        public UsersEndpointsTests(ApiFactory factory)
        {
            _client = factory.CreateClient();
        }

        private static object NewUserPayload(string email) => new
        {
            name = "New Reader",
            email,
            password = "super-secret-123"
        };

        [Fact]
        public async Task Register_CreatesTheUserAndReturns201()
        {
            var response = await _client.PostAsJsonAsync("/api/users", NewUserPayload("register-201@example.com"));

            Assert.Equal(HttpStatusCode.Created, response.StatusCode);

            var body = await response.Content.ReadFromJsonAsync<UserResponse>();

            Assert.True(body!.Id > 0);
            Assert.Equal("register-201@example.com", body.Email);
        }

        [Fact]
        public async Task Register_NeverEchoesThePassword()
        {
            var response = await _client.PostAsJsonAsync("/api/users", NewUserPayload("register-echo@example.com"));

            var raw = await response.Content.ReadAsStringAsync();

            Assert.DoesNotContain("super-secret-123", raw);
            Assert.DoesNotContain("passwordHash", raw, StringComparison.OrdinalIgnoreCase);
        }

        [Fact]
        public async Task Register_WithAnAlreadyUsedEmail_Returns409()
        {
            await _client.PostAsJsonAsync("/api/users", NewUserPayload("duplicated@example.com"));

            var response = await _client.PostAsJsonAsync("/api/users", NewUserPayload("duplicated@example.com"));

            Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        }

        [Fact]
        public async Task Register_WithAShortPassword_Returns400()
        {
            var response = await _client.PostAsJsonAsync("/api/users", new
            {
                name = "New Reader",
                email = "short-password@example.com",
                password = "123"
            });

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Fact]
        public async Task Register_ThenLogin_Works()
        {
            await _client.PostAsJsonAsync("/api/users", NewUserPayload("round-trip@example.com"));

            var login = await _client.PostAsJsonAsync("/api/auth/login", new
            {
                email = "round-trip@example.com",
                password = "super-secret-123"
            });

            Assert.Equal(HttpStatusCode.OK, login.StatusCode);
        }

        [Fact]
        public async Task Me_WithoutAToken_Returns401()
        {
            var response = await _client.GetAsync("/api/users/me");

            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task Me_WithAValidToken_ReturnsTheAuthenticatedUser()
        {
            var login = await _client.PostAsJsonAsync("/api/auth/login", new
            {
                email = DatabaseSeeder.DemoEmail,
                password = DatabaseSeeder.DemoPassword
            });

            var token = (await login.Content.ReadFromJsonAsync<AuthResponse>())!.JwtToken;

            using var request = new HttpRequestMessage(HttpMethod.Get, "/api/users/me");
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var response = await _client.SendAsync(request);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var body = await response.Content.ReadFromJsonAsync<UserResponse>();

            Assert.Equal(DatabaseSeeder.DemoEmail, body!.Email);
            Assert.Equal(DatabaseSeeder.DemoName, body.Name);
        }

        [Fact]
        public async Task Me_WithATamperedToken_Returns401()
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, "/api/users/me");
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", "not.a.valid.token");

            var response = await _client.SendAsync(request);

            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }
    }
}
