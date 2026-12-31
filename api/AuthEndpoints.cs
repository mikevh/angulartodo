using System.Security.Claims;
using Microsoft.AspNetCore.Http.HttpResults;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Azure.Core;
using Microsoft.AspNetCore.Identity.Data;

namespace todo;

public static class AuthEndpoints
{
    public static void MapAuthEndpoints(this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/api/auth");
        group.MapGet("/me", Me);
        group.MapPost("/register/options", RegisterOptions);
        group.MapPost("/register", Register);
        group.MapPost("/login/options", LoginOptions);
        group.MapPost("/login", Login);
        group.MapPost("/logout", Logout);
    }

    private static async Task<ContentHttpResult> LoginOptions(SignInManager<AppUser> signIn)
    {
        var options = await signIn.MakePasskeyRequestOptionsAsync(null);
        return TypedResults.Content(options, "application/json");
    }

    private static async Task<NoContent> Logout(SignInManager<AppUser> signIn)
    {
        await signIn.SignOutAsync();
        return TypedResults.NoContent();
    }

    private static async Task<Results<NoContent, UnauthorizedHttpResult>> Login(LoginRequest req, SignInManager<AppUser> signIn)
    {
        var result = await signIn.PasskeySignInAsync(req.CredentialJson);
        return result.Succeeded ? TypedResults.NoContent() : TypedResults.Unauthorized();
    }

    private static async Task<Results<NoContent, BadRequest<string>, StatusCodeHttpResult>> Register(
        RegisterRequest req,
        IConfiguration config,
        UserManager<AppUser> users,
        SignInManager<AppUser> signIn)
    {
        if(!config.GetValue<bool>("Registration:Enabled"))
        {
            return TypedResults.StatusCode(StatusCodes.Status403Forbidden);
        }

        var attestation = await signIn.PerformPasskeyAttestationAsync(req.CredentialJson);
        if(!attestation.Succeeded)
        {
            return TypedResults.BadRequest(attestation.Failure.Message);
        }

        var user = new AppUser
        {
            Id = attestation.UserEntity.Id,
            UserName = attestation.UserEntity.Name
        };

        var created = await users.CreateAsync(user);
        if(!created.Succeeded)
        {
            return TypedResults.BadRequest(created.ToString());
        }

        var added = await users.AddOrUpdatePasskeyAsync(user, attestation.Passkey);
        if(!added.Succeeded)
        {
            await users.DeleteAsync(user);
            return TypedResults.BadRequest(added.ToString());
        }

        await signIn.SignInAsync(user, isPersistent:true);
        return TypedResults.NoContent();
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
public record RegisterRequest([Required] string CredentialJson);
public record LoginRequest([Required] string CredentialJson);