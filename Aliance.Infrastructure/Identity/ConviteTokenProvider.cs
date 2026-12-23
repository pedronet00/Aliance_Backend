using Aliance.Application.Auth;
using Aliance.Domain.Entities.Identity;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Aliance.Infrastructure.Identity;

/// <summary>Token do convite: mesma técnica do token de redefinição, com validade própria (mais longa).</summary>
public class ConviteTokenProviderOptions : DataProtectionTokenProviderOptions
{
    public ConviteTokenProviderOptions()
    {
        Name = TokenProviders.Convite;
        TokenLifespan = TimeSpan.FromMinutes(TokenProviders.ValidadeConviteMinutos);
    }
}

public class ConviteTokenProvider(IDataProtectionProvider dataProtectionProvider, IOptions<ConviteTokenProviderOptions> options, ILogger<DataProtectorTokenProvider<User>> logger)
    : DataProtectorTokenProvider<User>(dataProtectionProvider, options, logger);
