using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using UserLibrary.Application.DTOs.Auth;
using UserLibrary.Application.DTOs.Book;
using UserLibrary.Domain.Entities.Enums;

namespace UserLibrary.Api.Tests.Endpoints
{
    public class BooksEndpointsTests : IClassFixture<ApiFactory>
    {
        private readonly ApiFactory _factory;
        private readonly HttpClient _anonymousClient;

        public BooksEndpointsTests(ApiFactory factory)
        {
            _factory = factory;
            _anonymousClient = factory.CreateClient();
        }

        private async Task<HttpClient> CreateAuthenticatedClientAsync(string email)
        {
            var client = _factory.CreateClient();

            await client.PostAsJsonAsync("/api/users", new
            {
                name = "Reader",
                email,
                password = "super-secret-123"
            });

            var login = await client.PostAsJsonAsync("/api/auth/login", new { email, password = "super-secret-123" });
            var token = (await login.Content.ReadFromJsonAsync<AuthResponse>())!.JwtToken;

            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            return client;
        }

        private static object BookPayload(string title = "Dune") => new
        {
            title,
            author = "Frank Herbert",
            genre = nameof(Genre.ScienceFiction),
            status = nameof(ReadingStatus.Reading)
        };

        private static async Task<BookResponse> CreateBookAsync(HttpClient client, string title = "Dune")
        {
            var response = await client.PostAsJsonAsync("/api/books", BookPayload(title));

            return (await response.Content.ReadFromJsonAsync<BookResponse>(ApiFactory.Json))!;
        }

        [Theory]
        [InlineData("GET", "/api/books")]
        [InlineData("GET", "/api/books/1")]
        [InlineData("POST", "/api/books")]
        [InlineData("PUT", "/api/books/1")]
        [InlineData("DELETE", "/api/books/1")]
        public async Task EveryBookEndpoint_RequiresAuthentication(string method, string route)
        {
            using var request = new HttpRequestMessage(new HttpMethod(method), route);

            var response = await _anonymousClient.SendAsync(request);

            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task Create_Returns201WithALocationHeader()
        {
            var client = await CreateAuthenticatedClientAsync("books-create@example.com");

            var response = await client.PostAsJsonAsync("/api/books", BookPayload());

            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
            Assert.NotNull(response.Headers.Location);

            var body = await response.Content.ReadFromJsonAsync<BookResponse>(ApiFactory.Json);

            Assert.True(body!.Id > 0);
            Assert.Equal("Dune", body.Title);
            Assert.Equal(Genre.ScienceFiction, body.Genre);
        }

        [Fact]
        public async Task Create_LocationHeaderPointsToTheCreatedBook()
        {
            var client = await CreateAuthenticatedClientAsync("books-location@example.com");

            var response = await client.PostAsJsonAsync("/api/books", BookPayload());
            var followUp = await client.GetAsync(response.Headers.Location);

            Assert.Equal(HttpStatusCode.OK, followUp.StatusCode);
        }

        [Fact]
        public async Task Create_WithoutATitle_Returns400()
        {
            var client = await CreateAuthenticatedClientAsync("books-no-title@example.com");

            var response = await client.PostAsJsonAsync("/api/books", new
            {
                author = "Frank Herbert",
                genre = nameof(Genre.ScienceFiction),
                status = nameof(ReadingStatus.Reading)
            });

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Fact]
        public async Task Create_WithAnUnknownGenre_Returns400()
        {
            var client = await CreateAuthenticatedClientAsync("books-bad-genre@example.com");

            var response = await client.PostAsJsonAsync("/api/books", new
            {
                title = "Dune",
                author = "Frank Herbert",
                genre = "Cyberpunk",
                status = nameof(ReadingStatus.Reading)
            });

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Fact]
        public async Task GetAll_ReturnsOnlyTheBooksOfTheAuthenticatedUser()
        {
            var owner = await CreateAuthenticatedClientAsync("books-owner@example.com");
            var stranger = await CreateAuthenticatedClientAsync("books-stranger@example.com");

            await CreateBookAsync(owner, "Dune");
            await CreateBookAsync(stranger, "Dracula");

            var books = await owner.GetFromJsonAsync<List<BookResponse>>("/api/books", ApiFactory.Json);

            Assert.Equal("Dune", Assert.Single(books!).Title);
        }

        [Fact]
        public async Task GetById_WhenTheBookBelongsToAnotherUser_Returns404()
        {
            var owner = await CreateAuthenticatedClientAsync("books-hidden-owner@example.com");
            var stranger = await CreateAuthenticatedClientAsync("books-hidden-stranger@example.com");

            var book = await CreateBookAsync(owner);

            var response = await stranger.GetAsync($"/api/books/{book.Id}");

            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Fact]
        public async Task GetById_WhenTheBookDoesNotExist_Returns404()
        {
            var client = await CreateAuthenticatedClientAsync("books-missing@example.com");

            var response = await client.GetAsync("/api/books/999999");

            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Fact]
        public async Task Update_Returns204AndPersistsTheChanges()
        {
            var client = await CreateAuthenticatedClientAsync("books-update@example.com");
            var book = await CreateBookAsync(client);

            var response = await client.PutAsJsonAsync($"/api/books/{book.Id}", new
            {
                id = book.Id,
                title = "Dracula",
                author = "Bram Stoker",
                genre = nameof(Genre.Horror),
                status = nameof(ReadingStatus.Read)
            });

            Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

            var updated = await client.GetFromJsonAsync<BookResponse>($"/api/books/{book.Id}", ApiFactory.Json);

            Assert.Equal("Dracula", updated!.Title);
            Assert.Equal(Genre.Horror, updated.Genre);
            Assert.Equal(ReadingStatus.Read, updated.Status);
        }

        [Fact]
        public async Task Update_WhenTheRouteIdDoesNotMatchTheBody_Returns400()
        {
            var client = await CreateAuthenticatedClientAsync("books-id-mismatch@example.com");
            var book = await CreateBookAsync(client);

            var response = await client.PutAsJsonAsync($"/api/books/{book.Id}", new
            {
                id = book.Id + 1,
                title = "Dracula",
                author = "Bram Stoker",
                genre = nameof(Genre.Horror),
                status = nameof(ReadingStatus.Read)
            });

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Fact]
        public async Task Update_WhenTheBookBelongsToAnotherUser_Returns404()
        {
            var owner = await CreateAuthenticatedClientAsync("books-update-owner@example.com");
            var stranger = await CreateAuthenticatedClientAsync("books-update-stranger@example.com");

            var book = await CreateBookAsync(owner);

            var response = await stranger.PutAsJsonAsync($"/api/books/{book.Id}", new
            {
                id = book.Id,
                title = "Hijacked",
                author = "Nobody",
                genre = nameof(Genre.Horror),
                status = nameof(ReadingStatus.Read)
            });

            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Fact]
        public async Task Delete_Returns204AndRemovesTheBook()
        {
            var client = await CreateAuthenticatedClientAsync("books-delete@example.com");
            var book = await CreateBookAsync(client);

            var response = await client.DeleteAsync($"/api/books/{book.Id}");

            Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
            Assert.Equal(HttpStatusCode.NotFound, (await client.GetAsync($"/api/books/{book.Id}")).StatusCode);
        }

        [Fact]
        public async Task Delete_WhenTheBookBelongsToAnotherUser_Returns404AndKeepsIt()
        {
            var owner = await CreateAuthenticatedClientAsync("books-delete-owner@example.com");
            var stranger = await CreateAuthenticatedClientAsync("books-delete-stranger@example.com");

            var book = await CreateBookAsync(owner);

            var response = await stranger.DeleteAsync($"/api/books/{book.Id}");

            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
            Assert.Equal(HttpStatusCode.OK, (await owner.GetAsync($"/api/books/{book.Id}")).StatusCode);
        }
    }
}
