using GeriCare.Api.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
namespace GeriCare.Api.Controllers;
[ApiController, Route("api/auth")]
public class AuthController(UserManager<ApplicationUser> users, SignInManager<ApplicationUser> signIn) : ControllerBase
{
    public record RegisterDto(string FullName,string Email,string Password,string PhoneNumber);
    public record LoginDto(string Email,string Password);
    public record MfaDto(string Email,string Code);
    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterDto dto) {
        var user = new ApplicationUser { UserName=dto.Email, Email=dto.Email, FullName=dto.FullName, PhoneNumber=dto.PhoneNumber };
        var result = await users.CreateAsync(user,dto.Password);
        return result.Succeeded ? Ok(new { message="Account created. Sign in to configure MFA." }) : BadRequest(result.Errors);
    }
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto dto) {
        var user = await users.FindByEmailAsync(dto.Email);
        if (user is null || !await users.CheckPasswordAsync(user,dto.Password)) return Unauthorized();
        if (await users.GetTwoFactorEnabledAsync(user)) return Ok(new { requiresMfa=true, email=user.Email });
        return Ok(new { requiresMfa=false, accessToken=(await signIn.CreateUserPrincipalAsync(user)).Identity?.Name, message="Demo login: configure bearer-token issuance for production." });
    }
    [HttpPost("mfa/setup"), Microsoft.AspNetCore.Authorization.Authorize]
    public async Task<IActionResult> SetupMfa() {
        var user = await users.GetUserAsync(User); if(user is null) return Unauthorized();
        var key = await users.GetAuthenticatorKeyAsync(user);
        if(string.IsNullOrEmpty(key)){ await users.ResetAuthenticatorKeyAsync(user); key=await users.GetAuthenticatorKeyAsync(user); }
        return Ok(new { sharedKey=key, authenticatorUri=$"otpauth://totp/GERI%20Care:{Uri.EscapeDataString(user.Email!)}?secret={key}&issuer=GERI%20Care&digits=6" });
    }
    [HttpPost("mfa/enable"), Microsoft.AspNetCore.Authorization.Authorize]
    public async Task<IActionResult> EnableMfa(MfaDto dto) {
        var user=await users.GetUserAsync(User); if(user is null) return Unauthorized();
        var valid=await users.VerifyTwoFactorTokenAsync(user, users.Options.Tokens.AuthenticatorTokenProvider, dto.Code.Replace(" ","").Replace("-",""));
        if(!valid) return BadRequest(new { message="Invalid authenticator code." });
        await users.SetTwoFactorEnabledAsync(user,true); return Ok(new { message="MFA enabled." });
    }
    [HttpPost("mfa/verify")]
    public async Task<IActionResult> VerifyMfa(MfaDto dto) {
        var user=await users.FindByEmailAsync(dto.Email); if(user is null) return Unauthorized();
        var valid=await users.VerifyTwoFactorTokenAsync(user,users.Options.Tokens.AuthenticatorTokenProvider,dto.Code);
        if(!valid) return Unauthorized(new { message="Invalid MFA code." });
        return Ok(new { message="MFA verified. Configure a production token issuer before deployment." });
    }
}
