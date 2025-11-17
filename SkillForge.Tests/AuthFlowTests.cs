using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace SkillForge.Tests
{
    public class AuthFlowTests : IClassFixture<WebApplicationFactory<object>>
    {
        private readonly WebApplicationFactory<object> _factory;

        public AuthFlowTests(WebApplicationFactory<object> factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task Register_Then_Token_Then_Refresh_ReturnsAccessTokens()
        {
            var client = _factory.CreateClient();

            var register = new
            {
                Email = "test.user@example.com",
                Password = "P@ssw0rd!",
                FirstName = "Test",
                LastName = "User",
                DateOfBirth = "1990-01-01",
                Country = "US"
            };

            var regResp = await client.PostAsJsonAsync("/api/auth/register", register);
            regResp.IsSuccessStatusCode.Should().BeTrue();

            var login = new { Email = register.Email, Password = register.Password };
            var tokenResp = await client.PostAsJsonAsync("/api/auth/token", login);
            tokenResp.IsSuccessStatusCode.Should().BeTrue();

            var tokenJson = await tokenResp.Content.ReadFromJsonAsync<JsonElement>();
            tokenJson.TryGetProperty("accessToken", out var accessTokenProp).Should().BeTrue();
            tokenJson.TryGetProperty("refreshToken", out var refreshTokenProp).Should().BeTrue();

            var refreshReq = new { refreshToken = refreshTokenProp.GetString() };
            var refreshResp = await client.PostAsJsonAsync("/api/auth/refresh", refreshReq);
            refreshResp.IsSuccessStatusCode.Should().BeTrue();

            var refreshJson = await refreshResp.Content.ReadFromJsonAsync<JsonElement>();
            refreshJson.TryGetProperty("accessToken", out var access2).Should().BeTrue();
            refreshJson.TryGetProperty("refreshToken", out var refresh2).Should().BeTrue();

            access2.GetString().Should().NotBeNullOrWhiteSpace();
            refresh2.GetString().Should().NotBeNullOrWhiteSpace();
        }
    }
}
