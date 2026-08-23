using MediatR;
using RTH_MonitoringSystem.Application.Common;
using RTH_MonitoringSystem.Application.DTO_s;
using RTH_MonitoringSystem.Application.Interfaces;
using RTH_MonitoringSystem.Domain.Exceptions;
using RTH_MonitoringSystem.Domain.Repositories;
using RTH_MonitoringSystem.Domain.ValueObjects;

namespace RTH_MonitoringSystem.Application.Features.Admin.CreateStaffUser
{
    public class CreateStaffUserCommandHandler : IRequestHandler<CreateStaffUserCommand, Result<UserResponseDto>>
    {
        private readonly IUserRepository _userRepository;
        private readonly IRoleRepository _roleRepository;
        private readonly IGenderRepository _genderRepository;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IUnitOfWork _unitOfWork;

        public CreateStaffUserCommandHandler(IUserRepository userRepository, IPasswordHasher passwordHasher, IRoleRepository roleRepository, IUnitOfWork unitOfWork, IGenderRepository genderRepository)
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
            _roleRepository = roleRepository;
            _unitOfWork = unitOfWork;
            _genderRepository = genderRepository;
        }

        public async Task<Result<UserResponseDto>> Handle(CreateStaffUserCommand request, CancellationToken cancellationToken)
        {
            var existsByUsername = await _userRepository.ExistsByUsernameAsync(request.Username, cancellationToken);
            if (existsByUsername)
            {
                return Result<UserResponseDto>.Failure(ErrorCode.UserNameAlreadyExists, $"'{request.Username}' istifadəçi adı artıq istifadə olunub.");
            }

            var email = Email.Create(request.Email);
            var existsByEmail = await _userRepository.ExistsByEmailAsync(email, cancellationToken);
            if (existsByEmail)
            {
                return Result<UserResponseDto>.Failure(ErrorCode.UserAlreadyExists, $"'{request.Email}' email-i ilə istifadəçi artıq mövcuddur.");
            }

            var gender = await _genderRepository.GetByIdAsync(request.GenderId, cancellationToken);
            if (gender == null)
            {
                return Result<UserResponseDto>.Failure(ErrorCode.ValidationError, "Seçilmiş cins dəyəri etibarsızdır.");
            }

            var role = await _roleRepository.GetByIdAsync(request.RoleId, cancellationToken);
            if (role == null)
            {
                return Result<UserResponseDto>.Failure(ErrorCode.ValidationError, "Seçilmiş rol etibarsızdır.");
            }

            var user = UserMapper.ToEntity(request.FullName, request.Username, email.Value, _passwordHasher.HashPassword(request.Password), request.DateOfBirth, gender, role);

            _userRepository.Add(user);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result<UserResponseDto>.Success(UserMapper.ToDto(user));
        }
    }
}
