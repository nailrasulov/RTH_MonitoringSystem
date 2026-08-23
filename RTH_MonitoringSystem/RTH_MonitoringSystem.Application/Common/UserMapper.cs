using RTH_MonitoringSystem.Application.DTO_s;
using RTH_MonitoringSystem.Domain.Entities;

namespace RTH_MonitoringSystem.Application.Common
{
    public static class UserMapper
    {
        public static UserResponseDto ToDto(User user) => new()
        {
            Id = user.Id,
            FullName = user.FullName,
            Username = user.UserName,
            Email = user.Email,
            DateOfBirth = user.DateOfBirth,
            Role = user.Role.Name,
            Gender = user.Gender.Name
        };

        public static User ToEntity(string fullName, string username, string email, string passwordHash, DateTime dateOfBirth, Gender gender, Role role, bool emailConfirmed = false)
        {
            return new User
            {
                FullName = fullName,
                UserName = username,
                Email = email,
                PasswordHash = passwordHash,
                DateOfBirth = dateOfBirth,
                GenderId = gender.Id,   
                RoleId = role.Id,
                IsActive = true,
                CreatedAt = DateTime.UtcNow,    
                EmailConfirmed = emailConfirmed
            };

        }
    }
}
