using Microsoft.AspNetCore.Mvc;
using RTH_MonitoringSystem.Domain.Exceptions;

namespace RTH_MonitoringSystem.Application.Common
{
    public static class ResultExtensions
    {
        public static IActionResult ToActionResult(this Result result)
        {
            if (result.IsSuccess)
                return new OkObjectResult(BaseResponse.SuccessResponse());

            return CreateErrorResult(result.ErrorCode!.Value, result.Error!);
        }

        public static IActionResult ToActionResult<T>(this Result<T> result)
        {
            if (result.IsSuccess)
                return new OkObjectResult(BaseResponse<T>.SuccessResponse(result.Value!));

            return CreateErrorResult(result.ErrorCode!.Value, result.Error!);
        }

        private static IActionResult CreateErrorResult(ErrorCode code, string message)
        {
            var statusCode = code switch
            {
                ErrorCode.UserAlreadyExists => 409,
                ErrorCode.UserNameAlreadyExists => 409,
                ErrorCode.InvalidCredentials => 401,
                ErrorCode.AccountLockedOut => 401,
                ErrorCode.InvalidRefreshToken => 401,
                ErrorCode.RefreshTokenReuse => 401,
                ErrorCode.InvalidResetToken => 400,
                ErrorCode.ValidationError => 400,
                ErrorCode.NotFound => 404,
                ErrorCode.EmailNotConfirmed => 403,
                ErrorCode.InvalidConfirmationToken => 400,
                ErrorCode.EmailAlreadyConfirmed => 400,
                _ => 400
            };

            return new ObjectResult(BaseResponse.FailResponse(message)) { StatusCode = statusCode };
        }
    }
}
