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
