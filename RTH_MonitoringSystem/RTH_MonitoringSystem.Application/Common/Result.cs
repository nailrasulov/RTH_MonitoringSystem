using RTH_MonitoringSystem.Domain.Exceptions;

namespace RTH_MonitoringSystem.Application.Common
{
    public class Result
    {
        public bool IsSuccess { get;  } 
        public ErrorCode? ErrorCode { get;  }
        public string? Error {  get;  } 

        protected Result(bool isSuccess, ErrorCode? errorCode, string? error)
        {
            IsSuccess = isSuccess;
            ErrorCode = errorCode;
            Error = error;
        }
        public static Result Success() => new(true, null, null);
        public static Result Failure(ErrorCode code, string error) => new(false, code, error);

    }

    public class Result<T> : Result
    {
        public T? Value { get; }  
        private Result(T? value, bool isSuccess, ErrorCode? errorCode, string? error) : base(isSuccess, errorCode, error)
        {
            Value = value;
        }

        public static Result<T> Success(T value) => new(value, true, null, null);
        public static new Result<T> Failure(ErrorCode code, string error) => new(default, false, code, error);
    }
}
