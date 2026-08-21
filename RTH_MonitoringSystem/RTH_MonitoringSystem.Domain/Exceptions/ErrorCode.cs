using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RTH_MonitoringSystem.Domain.Exceptions
{
    public enum ErrorCode
    {
        UserAlreadyExists,
        UserNameAlreadyExists,
        InvalidCredentials,
        AccountLockedOut,
        InvalidRefreshToken,
        RefreshTokenReuse,
        InvalidResetToken,
        ValidationError,
        NotFound,
        EmailNotConfirmed,
        InvalidConfirmationToken,
        EmailAlreadyConfirmed
    }
}
