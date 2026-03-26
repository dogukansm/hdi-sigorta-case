using HDI.Frameworks.Business.Abstract;
using HDI.Frameworks.Core.Utility.Results.Abstract;
using HDI.Frameworks.Core.Utility.Results.Concrete;
using HDI.Frameworks.Entity.Dto.Auth;
using HDI.Frameworks.Entity.Model;
using HDI.Frameworks.Core.Security;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using HDI.Frameworks.Repository.Context;

namespace HDI.Frameworks.Business.Concrete
{ 
    public class AuthManagement : IAuthService
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly JwtOptions _jwtOptions;
        private readonly DataContext _context;

        public AuthManagement(
            UserManager<AppUser> userManager,
            IOptions<JwtOptions> jwtOptions,
            DataContext context)
        {
            _userManager = userManager;
            _jwtOptions = jwtOptions.Value;
            _context = context;
        }

        public async Task<IDataResult<AuthResponseDto>> LoginAsync(LoginRequestDto dto)
        {
            try
            {
                var user = await _userManager.FindByEmailAsync(dto.Email);
                if (user == null || !await _userManager.CheckPasswordAsync(user, dto.Password))
                    return new ErrorDataResult<AuthResponseDto>("Geçersiz e-posta veya şifre.");

                if (!user.Status)
                    return new ErrorDataResult<AuthResponseDto>("Hesabınız aktif değil.");

                var response = await GenerateAuthResponseAsync(user);
                return new SuccessDataResult<AuthResponseDto>(response);
            }
            catch (Exception e) { return new ErrorDataResult<AuthResponseDto>(e.Message); }
        }

        public async Task<IDataResult<AuthResponseDto>> RegisterAsync(RegisterRequestDto dto)
        {
            try
            {
                var user = new AppUser
                {
                    Firstname = dto.FirstName,
                    Lastname = dto.LastName,
                    Email = dto.Email,
                    UserName = dto.Email,
                    TenantId = dto.TenantId
                };

                var result = await _userManager.CreateAsync(user, dto.Password);
                if (!result.Succeeded)
                    return new ErrorDataResult<AuthResponseDto>(
                        string.Join(", ", result.Errors.Select(e => e.Description)));

                var response = await GenerateAuthResponseAsync(user);
                return new SuccessDataResult<AuthResponseDto>(response);
            }
            catch (Exception e) { return new ErrorDataResult<AuthResponseDto>(e.Message); }
        }

        public async Task<IDataResult<AuthResponseDto>> RefreshTokenAsync(string refreshToken)
        {
            try
            {
                var token = await _context.RefreshTokens
                    .Include(r => r.AppUser)
                    .FirstOrDefaultAsync(r => r.Token == refreshToken && !r.IsRevoked);

                if (token == null || token.ExpiresAt < DateTime.UtcNow)
                    return new ErrorDataResult<AuthResponseDto>("Geçersiz veya süresi dolmuş token.");

                token.IsRevoked = true;
                await _context.SaveChangesAsync();

                var response = await GenerateAuthResponseAsync(token.AppUser);
                return new SuccessDataResult<AuthResponseDto>(response);
            }
            catch (Exception e) { return new ErrorDataResult<AuthResponseDto>(e.Message); }
        }

        public async Task<IResult> RevokeTokenAsync(string refreshToken)
        {
            try
            {
                var token = await _context.RefreshTokens
                    .FirstOrDefaultAsync(r => r.Token == refreshToken);

                if (token == null)
                    return new ErrorResult("Token bulunamadı.");

                token.IsRevoked = true;
                await _context.SaveChangesAsync();
                return new SuccessResult(true, "Token iptal edildi.");
            }
            catch (Exception e) { return new ErrorResult(e.Message); }
        }
        public async Task<IResult> ChangePasswordAsync(Guid userId, ChangePasswordRequestDto dto)
        {
            try
            {
                var user = await _userManager.FindByIdAsync(userId.ToString());
                if (user == null)
                    return new ErrorResult("Kullanıcı bulunamadı.");

                if (dto.NewPassword != dto.ConfirmPassword)
                    return new ErrorResult("Yeni şifreler eşleşmiyor.");

                var result = await _userManager.ChangePasswordAsync(user, dto.CurrentPassword, dto.NewPassword);
                if (!result.Succeeded)
                {
                    return new ErrorResult(string.Join(", ", result.Errors.Select(e => e.Description)));
                }

                return new SuccessResult(true, "Şifreniz başarıyla güncellendi.");
            }
            catch (Exception e) { return new ErrorResult(e.Message); }
        }

        public async Task<IResult> UpdateProfileAsync(Guid userId, UpdateProfileRequestDto dto)
        {
            try
            {
                var user = await _userManager.FindByIdAsync(userId.ToString());
                if (user == null)
                    return new ErrorResult("Kullanıcı bulunamadı.");

                user.Firstname = dto.FirstName;
                user.Lastname = dto.LastName;
                user.Email = dto.Email;
                user.UserName = dto.Email;

                var result = await _userManager.UpdateAsync(user);
                if (!result.Succeeded)
                    return new ErrorResult(string.Join(", ", result.Errors.Select(e => e.Description)));

                return new SuccessResult(true, "Profiliniz başarıyla güncellendi.");
            }
            catch (Exception e) { return new ErrorResult(e.Message); }
        }

        // --- Private Yardımcı Metodlar ---

        private async Task<AuthResponseDto> GenerateAuthResponseAsync(AppUser user)
        {
            var roles = await _userManager.GetRolesAsync(user);
            var accessToken = GenerateJwtToken(user, roles);
            var refreshToken = await GenerateRefreshTokenAsync(user);

            return new AuthResponseDto
            {
                AccessToken = accessToken.Token,
                AccessTokenExpires = accessToken.Expires,
                RefreshToken = refreshToken,
                Email = user.Email,
                FullName = $"{user.Firstname} {user.Lastname}",
                FirstName = user.Firstname,
                LastName = user.Lastname,
                Roles = roles
            };
        }

        private (string Token, DateTime Expires) GenerateJwtToken(AppUser user, IList<string> roles)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtOptions.SecretKey));
            var expires = DateTime.UtcNow.AddMinutes(_jwtOptions.ExpireMinutes);

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Name, $"{user.Firstname} {user.Lastname}"),
                new Claim("TenantId", user.TenantId.ToString())
            };

            claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r)));

            var token = new JwtSecurityToken(
                issuer: _jwtOptions.Issuer,
                audience: _jwtOptions.Audience,
                claims: claims,
                expires: expires,
                signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
            );

            return (new JwtSecurityTokenHandler().WriteToken(token), expires);
        }

        private async Task<string> GenerateRefreshTokenAsync(AppUser user)
        {
            var randomBytes = RandomNumberGenerator.GetBytes(64);
            var refreshToken = Convert.ToBase64String(randomBytes);

            _context.RefreshTokens.Add(new RefreshToken
            {
                Token = refreshToken,
                AppUserId = user.Id,
                ExpiresAt = DateTime.UtcNow.AddDays(_jwtOptions.RefreshTokenExpireDays)
            });

            await _context.SaveChangesAsync();
            return refreshToken;
        }
    }
}