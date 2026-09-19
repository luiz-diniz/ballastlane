using Microsoft.EntityFrameworkCore;
using UserLibrary.Domain.Entities;
using UserLibrary.Infrastructure.Persistence.Repositories;

namespace UserLibrary.Infrastructure.Tests.Persistence
{
    public class UserRepositoryTests : DatabaseTestBase
    {
        private readonly UserRepository _sut;

        public UserRepositoryTests()
        {
            _sut = new UserRepository(Context);
        }

        private static User NewUser(string email = "luiz@example.com") =>
            new("Luiz", email, "hashed-password");

        [Fact]
        public async Task AddAsync_AssignsGeneratedIdentity()
        {
            var user = await _sut.AddAsync(NewUser());

            Assert.True(user.Id > 0);
        }

        [Fact]
        public async Task AddAsync_PersistsTheUser()
        {
            await _sut.AddAsync(NewUser());
            Context.ChangeTracker.Clear();

            var persisted = await Context.Users.SingleAsync();

            Assert.Equal("Luiz", persisted.Name);
            Assert.Equal("luiz@example.com", persisted.Email);
            Assert.Equal("hashed-password", persisted.PasswordHash);
        }

        [Fact]
        public async Task AddAsync_WithDuplicatedEmail_ViolatesTheUniqueIndex()
        {
            await _sut.AddAsync(NewUser());
            Context.ChangeTracker.Clear();

            await Assert.ThrowsAsync<DbUpdateException>(() => _sut.AddAsync(NewUser()));
        }

        [Fact]
        public async Task GetByEmailAsync_ReturnsTheUser()
        {
            await _sut.AddAsync(NewUser());
            Context.ChangeTracker.Clear();

            var found = await _sut.GetByEmailAsync("luiz@example.com");

            Assert.NotNull(found);
            Assert.Equal("Luiz", found.Name);
        }

        [Fact]
        public async Task GetByEmailAsync_WhenEmailIsUnknown_ReturnsNull()
        {
            await _sut.AddAsync(NewUser());
            Context.ChangeTracker.Clear();

            Assert.Null(await _sut.GetByEmailAsync("ghost@example.com"));
        }

        [Fact]
        public async Task GetByIdAsync_ReturnsTheUser()
        {
            var created = await _sut.AddAsync(NewUser());
            Context.ChangeTracker.Clear();

            var found = await _sut.GetByIdAsync(created.Id);

            Assert.NotNull(found);
            Assert.Equal(created.Id, found.Id);
        }

        [Fact]
        public async Task GetByIdAsync_WhenIdIsUnknown_ReturnsNull()
        {
            Assert.Null(await _sut.GetByIdAsync(999));
        }

        [Theory]
        [InlineData("luiz@example.com", true)]
        [InlineData("ghost@example.com", false)]
        public async Task ExistsByEmailAsync_AnswersWhetherTheEmailIsTaken(string email, bool expected)
        {
            await _sut.AddAsync(NewUser());
            Context.ChangeTracker.Clear();

            Assert.Equal(expected, await _sut.ExistsByEmailAsync(email));
        }
    }
}
