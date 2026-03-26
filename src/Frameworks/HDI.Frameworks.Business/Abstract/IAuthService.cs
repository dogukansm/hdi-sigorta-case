using System;
using HDI.Frameworks.Core.Utility.Results.Abstract;
using HDI.Frameworks.Entity.Dto.Auth;

namespace HDI.Frameworks.Business.Abstract
{
    public interface IAuthService
    {
        Task<IDataResult<AuthResponseDto>> LoginAsync(LoginRequestDto dto);
        Task<IDataResult<AuthResponseDto>> RegisterAsync(RegisterRequestDto dto);
        Task<IDataResult<AuthResponseDto>> RefreshTokenAsync(string refreshToken);
        Task<IResult> RevokeTokenAsync(string refreshToken);
        Task<IResult> ChangePasswordAsync(Guid userId, ChangePasswordRequestDto dto);
        Task<IResult> UpdateProfileAsync(Guid userId, UpdateProfileRequestDto dto);
    }
}

