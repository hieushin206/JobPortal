using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using Model;

namespace BLL;

/// <summary>Tạo JWT ký bằng HS256. Các claim dùng tên ngắn: sub, name, email, role.</summary>
public class TokenService : ITokenService
{
    private readonly CauHinhJwt _cauHinh;

    public TokenService(CauHinhJwt cauHinh)
    {
        if (string.IsNullOrWhiteSpace(cauHinh.Secret) || cauHinh.Secret.Length < 32)
            throw new InvalidOperationException("Jwt:Secret phải có ít nhất 32 ký tự.");
        _cauHinh = cauHinh;
    }

    public (string Token, DateTime HetHanLuc) TaoToken(NguoiDung nd)
    {
        var hetHan = DateTime.UtcNow.AddHours(_cauHinh.GioHetHan);

        var descriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new[]
            {
                new Claim("sub", nd.ma_nguoi_dung),
                new Claim("jti", Guid.NewGuid().ToString("N")),
                new Claim("name", nd.ho_ten ?? ""),
                new Claim("email", nd.email ?? ""),
                new Claim("role", nd.vai_tro)
            }),
            Expires = hetHan,
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_cauHinh.Secret)),
                SecurityAlgorithms.HmacSha256)
        };

        var handler = new JwtSecurityTokenHandler();
        var token = handler.WriteToken(handler.CreateToken(descriptor));
        return (token, hetHan);
    }
}