using UserLibrary.Domain.Entities;

namespace UserLibrary.Domain.Tests.Entities
{
    public class UserTests
    {
        [Fact]
        public void Constructor_WithValidData_SetsProperties()
        {
            var user = new User("Luiz", "luiz@example.com", "hashed-password");

            Assert.Equal(0, user.Id);
            Assert.Equal("Luiz", user.Name);
            Assert.Equal("luiz@example.com", user.Email);
            Assert.Equal("hashed-password", user.PasswordHash);
        }

        [Fact]
        public void Constructor_NormalizesEmailToLowercaseAndTrims()
        {
            var user = new User("Luiz", "  LUIZ@Example.COM  ", "hashed-password");

            Assert.Equal("luiz@example.com", user.Email);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void Constructor_WithoutName_Throws(string? name)
        {
            Assert.ThrowsAny<ArgumentException>(() =>
                new User(name!, "luiz@example.com", "hashed-password"));
        }

        [Fact]
        public void Constructor_WithNameLongerThanAllowed_Throws()
        {
            var name = new string('a', User.NameMaxLength + 1);

            Assert.ThrowsAny<ArgumentException>(() =>
                new User(name, "luiz@example.com", "hashed-password"));
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData("not-an-email")]
        [InlineData("missing@domain")]
        [InlineData("@example.com")]
        [InlineData("luiz@")]
        [InlineData("luiz @example.com")]
        public void Constructor_WithInvalidEmail_Throws(string? email)
        {
            Assert.ThrowsAny<ArgumentException>(() =>
                new User("Luiz", email!, "hashed-password"));
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void Constructor_WithoutPasswordHash_Throws(string? passwordHash)
        {
            Assert.ThrowsAny<ArgumentException>(() =>
                new User("Luiz", "luiz@example.com", passwordHash!));
        }

        [Fact]
        public void Constructor_WithId_SetsId()
        {
            var user = new User(42, "Luiz", "luiz@example.com", "hashed-password");

            Assert.Equal(42, user.Id);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void Constructor_WithNonPositiveId_Throws(int id)
        {
            Assert.ThrowsAny<ArgumentException>(() =>
                new User(id, "Luiz", "luiz@example.com", "hashed-password"));
        }
    }
}
