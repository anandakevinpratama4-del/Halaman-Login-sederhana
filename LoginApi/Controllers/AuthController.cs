// Controllers/AuthController.cs
using Microsoft.AspNetCore.Mvc;

namespace LoginApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginRequest request)
    {
        // Validasi input
        if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
        {
            return BadRequest(new { message = "Username dan password wajib diisi!" });
        }

        //   Login statis (tanpa database)
        if (request.Username == "admin" && request.Password == "123456")
        {
            // 💡 Kirim respons yang jelas saat berhasil
            return Ok(new 
            { 
                success = true,
                message = "Login berhasil!",
                token = "fake-jwt-token-12345", // nanti bisa ganti dengan token asli
                username = request.Username
            });
        }

        //  Jika salah
        return Unauthorized(new 
        { 
            success = false,
            message = "Username atau password salah!" 
        });
    }
}

public class LoginRequest
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}