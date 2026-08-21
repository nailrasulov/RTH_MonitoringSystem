using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RTH_MonitoringSystem.Application.Features.Auth.ResetPassword
{
    public record ResetPasswordCommand(int UserId, string Token, string NewPassword, string ConfirmNewPassword) : IRequest; 
}
