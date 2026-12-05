using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;
namespace DealerPortal.Api.Security;

// Local demonstration only. These fixed tokens are not production credentials.
public sealed class DemoAuthenticationHandler(IOptionsMonitor<AuthenticationSchemeOptions> options,
    ILoggerFactory logger, UrlEncoder encoder) : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
{
    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        var header = Request.Headers.Authorization.ToString();
        if (string.IsNullOrWhiteSpace(header)) return Task.FromResult(AuthenticateResult.NoResult());
        (string? id, string? role) = header switch
        {
            "Bearer dealer-one-demo" => ("1", "Dealer"),
            "Bearer dealer-two-demo" => ("2", "Dealer"),
            "Bearer admin-demo" => ("0", "Admin"),
            _ => (null, null)
        };
        if (id is null || role is null) return Task.FromResult(AuthenticateResult.Fail("Invalid demo token."));
        var claims = new[] { new Claim(ClaimTypes.NameIdentifier, id), new Claim("dealer_id", id), new Claim(ClaimTypes.Role, role) };
        var principal = new ClaimsPrincipal(new ClaimsIdentity(claims, Scheme.Name));
        return Task.FromResult(AuthenticateResult.Success(new AuthenticationTicket(principal, Scheme.Name)));
    }
}
