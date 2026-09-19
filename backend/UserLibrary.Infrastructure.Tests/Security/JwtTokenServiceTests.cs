using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using UserLibrary.Domain.Entities;
using UserLibrary.Infrastructure.Security;

namespace UserLibrary.Infrastructure.Tests.Security
{
    public class JwtTokenServiceTests
    {
        private const string SecretKey = "a-very-long-development-only-signing-key-0123456789";

        private readonly JwtOptions _options = new()
        {
            Issuer = "UserLibrary",
            Audience = "UserLibraryClient",
            SecretKey = SecretKey,
            ExpirationMinutes = 60
        };

        private readonly JwtTokenService _sut;

        public JwtTokenServiceTests()
        {
            _sut = new JwtTokenService(Options.Create(_options));
        }

        private static User ExistingUser() => new(42, "Luiz", "luiz@example.com", "hashed");

        private TokenValidationParameters ValidationParameters() => new()
        {
            ValidIssuer = _options.Issuer,
            ValidAudience = _options.Audience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(SecretKey)),
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateIssuerSigningKey = true,
            ValidateLifetime = true
        };

        [Fact]
        public async Task GenerateToken_ProducesATokenValidForTheConfiguredIssuerAndAudience()
        {
            var token = _sut.GenerateToken(ExistingUser());

            var result = await new JsonWebTokenHandler().ValidateTokenAsync(token, ValidationParameters());

            Assert.True(result.IsValid);
        }

        [Fact]
        public async Task GenerateToken_CarriesTheUserIdentityInTheClaims()
        {
            var token = _sut.GenerateToken(ExistingUser());

            var result = await new JsonWebTokenHandler().ValidateTokenAsync(token, ValidationParameters());

            Assert.Equal("42", result.Claims[JwtRegisteredClaimNames.Sub]);
            Assert.Equal("luiz@example.com", result.Claims[JwtRegisteredClaimNames.Email]);
            Assert.Equal("Luiz", result.Claims[JwtRegisteredClaimNames.Name]);
        }

        [Fact]
        public void GenerateToken_NeverLeaksThePasswordHash()
        {
            var token = _sut.GenerateToken(ExistingUser());

            Assert.DoesNotContain("hashed", new JsonWebTokenHandler().ReadJsonWebToken(token).EncodedPayload);
        }

        [Fact]
        public async Task GenerateToken_IsRejectedWhenSignedWithAnotherKey()
        {
            var token = _sut.GenerateToken(ExistingUser());

            var tamperedParameters = ValidationParameters();
            tamperedParameters.IssuerSigningKey =
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes("a-completely-different-signing-key-9876543210"));

            var result = await new JsonWebTokenHandler().ValidateTokenAsync(token, tamperedParameters);

            Assert.False(result.IsValid);
        }

        [Fact]
        public async Task GenerateToken_IsRejectedOnceExpired()
        {
            _options.ExpirationMinutes = -1;

            var token = new JwtTokenService(Options.Create(_options)).GenerateToken(ExistingUser());

            var result = await new JsonWebTokenHandler().ValidateTokenAsync(token, ValidationParameters());

            Assert.False(result.IsValid);
        }

        [Fact]
        public void GenerateToken_GivesEachTokenAUniqueIdentifier()
        {
            var first = new JsonWebTokenHandler().ReadJsonWebToken(_sut.GenerateToken(ExistingUser()));
            var second = new JsonWebTokenHandler().ReadJsonWebToken(_sut.GenerateToken(ExistingUser()));

            Assert.NotEqual(
                first.GetClaim(JwtRegisteredClaimNames.Jti).Value,
                second.GetClaim(JwtRegisteredClaimNames.Jti).Value);
        }
    }
}
