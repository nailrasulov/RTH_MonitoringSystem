using RTH_MonitoringSystem.Application.DTO_s;
using RTH_MonitoringSystem.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
            Role = user.Role,
            Gender = user.Gender.Name
        };
    }
}
