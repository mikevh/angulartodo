using System.Security.Claims;
using Microsoft.AspNetCore.Http.HttpResults;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Azure.Core;

namespace todo;

public static class AuthEndpoints
{
    
    public static void MapAuthEndpoints(this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/api/auth");
        group.MapGet("/me", Me);
        group.MapPost("/register/options", RegisterOptions);
    }

    private static async Task<Results<ContentHttpResult, Conflict, StatusCodeHttpResult>> RegisterOptions(
        RegisterOptionsRequest req,
        IConfiguration config,
        UserManager<AppUser> users,
        SignInManager<AppUser> signIn)
    {
        if(!config.GetValue<bool>("Registration:Enabled")) {
            return TypedResults.StatusCode(StatusCodes.Status403Forbidden);
        }

        if(await users.FindByNameAsync(req.UserName) is not null)
        {
            return TypedResults.Conflict();
        }

        var options = await signIn.MakePasskeyCreationOptionsAsync(new PasskeyUserEntity()
        {
            Id = Guid.NewGuid().ToString(),
            Name = req.UserName,
            DisplayName = req.UserName
        });

        return TypedResults.Content(options, "application/json");
    }

    private static Ok<MeResponse> Me(ClaimsPrincipal user, IConfiguration config)
    {
        var registrationEnabled = config.GetValue<bool>("Registration:Enabled");
        var rv = new MeResponse(user.Identity?.Name ?? "", registrationEnabled);
        return TypedResults.Ok(rv);
    }
}

public record MeResponse(string Username, bool? RegistrationEnabled);
public record RegisterOptionsRequest([Required, MaxLength(64), RegularExpression(@"^[a-zA-Z0-9._@+-]+$")] string UserName);