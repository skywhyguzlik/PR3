using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.BearerToken;
static class TokenService
{
    public static IResult Issue(Customer c)
    {
        var identity = new ClaimsIdentity(new[] {
        new Claim(ClaimTypes.NameIdentifier,c.Id.ToString()), new Claim(ClaimTypes.Role,c.Role)
    }, BearerTokenDefaults.AuthenticationScheme);
        return Results.SignIn(new ClaimsPrincipal(identity), authenticationScheme: BearerTokenDefaults.AuthenticationScheme);
    }
}

