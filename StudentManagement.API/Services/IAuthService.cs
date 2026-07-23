using StudentManagement.API.DTOs;

namespace StudentManagement.API.Services;

public interface IAuthService
{
    LoginResponse? Login(LoginRequest request);
}