using GSUPAXRADARCatalogs.Core.Interfaces;
using System.IdentityModel.Tokens.Jwt;

namespace GSUPAXRADARCatalogs.Core.Services;

/// <summary>
/// ExpirationValidateRule Class
/// </summary>
public class ExpirationValidateRule : IRule
{
    /// <summary>
    /// Método de validación de token expirado
    /// </summary>
    /// <param name="token"></param>
    /// <exception cref="Exception"></exception>
    public string Validate(string token)
    {
        var handler = new JwtSecurityTokenHandler();
        var jwtToken = handler.ReadJwtToken(token);
        if (jwtToken.ValidTo < DateTime.UtcNow)
        {
            return "Token has expired";
        }

        return string.Empty;
    }
}
