using UserLibrary.Infrastructure.Security;

namespace UserLibrary.Infrastructure.Tests.Security
{
    public class BCryptPasswordHasherTests
    {
        private readonly BCryptPasswordHasher _sut = new();

        [Fact]
        public void Hash_NeverReturnsThePlainPassword()
        {
            var hash = _sut.Hash("super-secret");

            Assert.NotEqual("super-secret", hash);
        }

        [Fact]
        public void Hash_UsesASaltSoEqualPasswordsProduceDifferentHashes()
        {
            var first = _sut.Hash("super-secret");
            var second = _sut.Hash("super-secret");

            Assert.NotEqual(first, second);
        }

        [Fact]
        public void Verify_WithTheCorrectPassword_ReturnsTrue()
        {
            var hash = _sut.Hash("super-secret");

            Assert.True(_sut.Verify("super-secret", hash));
        }

        [Fact]
        public void Verify_WithAWrongPassword_ReturnsFalse()
        {
            var hash = _sut.Hash("super-secret");

            Assert.False(_sut.Verify("wrong-password", hash));
        }

        [Fact]
        public void Verify_IsCaseSensitive()
        {
            var hash = _sut.Hash("super-secret");

            Assert.False(_sut.Verify("SUPER-SECRET", hash));
        }

        [Fact]
        public void Verify_WithAMalformedHash_ReturnsFalseInsteadOfThrowing()
        {
            Assert.False(_sut.Verify("super-secret", "not-a-bcrypt-hash"));
        }
    }
}
