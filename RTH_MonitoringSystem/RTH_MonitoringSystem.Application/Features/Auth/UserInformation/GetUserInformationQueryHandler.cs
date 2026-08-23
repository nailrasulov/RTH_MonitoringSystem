using MediatR;
using RTH_MonitoringSystem.Application.Common;
using RTH_MonitoringSystem.Application.DTO_s;
using RTH_MonitoringSystem.Domain.Exceptions;
using RTH_MonitoringSystem.Domain.Repositories;

namespace RTH_MonitoringSystem.Application.Features.Auth.Me
{
    public class GetUserInformationQueryHandler : IRequestHandler<GetUserInformationQuery, Result<UserResponseDto>>
    {
        private readonly  IUserRepository _userRepository;

        public GetUserInformationQueryHandler(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<Result<UserResponseDto>> Handle(GetUserInformationQuery request, CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetByIdAsync(request.UserId, cancellationToken);

            if (user == null)
                return Result<UserResponseDto>.Failure(ErrorCode.InvalidCredentials, "İstifadəçi tapılmadı.");

            return Result<UserResponseDto>.Success(UserMapper.ToDto(user));
        }
    }
}
