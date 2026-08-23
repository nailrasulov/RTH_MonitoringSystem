using MediatR;
using Microsoft.Extensions.Options;
using RTH_MonitoringSystem.Application.Common;
using RTH_MonitoringSystem.Application.DTO_s;
using RTH_MonitoringSystem.Application.Interfaces;
using RTH_MonitoringSystem.Domain.Exceptions;
using RTH_MonitoringSystem.Domain.Repositories;
using RTH_MonitoringSystem.Domain.ValueObjects;

namespace RTH_MonitoringSystem.Application.Features.Auth.Register
{
    public class RegisterUserCommandHandler : IRequestHandler<RegisterUserCommand, Result<UserResponseDto>>
    {
        private readonly IUserRepository _userRepository;
        private readonly IRoleRepository _roleRepository;
        private readonly IGenderRepository _genderRepository;
        private readonly IEmailService _emailService;   
        private readonly IPasswordHasher _passwordHasher;
        private readonly ISecureTokenGenerator _secureTokenGenerator;  
        private readonly IUnitOfWork _unitOfWork;    
        private readonly ClientAppSettings _clientAppSettings;
        public RegisterUserCommandHandler(IUserRepository repository, IPasswordHasher passwordHasher, IEmailService emailService, IOptions<ClientAppSettings> clientAppSettings, IRoleRepository roleRepository, ISecureTokenGenerator secureTokenGenerator, IUnitOfWork unitOfWork, IGenderRepository genderRepository)
        {
            _userRepository = repository;
            _passwordHasher = passwordHasher;
            _emailService = emailService;
            _clientAppSettings = clientAppSettings.Value;
            _roleRepository = roleRepository;
            _secureTokenGenerator = secureTokenGenerator;
            _unitOfWork = unitOfWork;
            _genderRepository = genderRepository;
        }

        public async Task<Result<UserResponseDto>> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
        {
            var email = Email.Create(request.Email);
            var existsByEmail = await _userRepository.ExistsByEmailAsync(email, cancellationToken);
            if (existsByEmail)
            {
                return Result<UserResponseDto>.Failure(ErrorCode.UserAlreadyExists, $"'{request.Email}' istifadəçi adı artıq mövcuddur.");
            }

            var existsByUsername = await _userRepository.ExistsByUsernameAsync(request.Username, cancellationToken);  
            if(existsByUsername)
            {
                return Result<UserResponseDto>.Failure(ErrorCode.UserNameAlreadyExists, $"'{request.Username}' email-i ilə istifadəçi artıq mövcuddur.");
            }

            var gender = await _genderRepository.GetByIdAsync(request.GenderId, cancellationToken);
            if (gender == null)
            {
                return Result<UserResponseDto>.Failure(ErrorCode.ValidationError, "Seçilmiş cins dəyəri etibarsızdır.");
            }

            var role = await _roleRepository.GetByNameAsync(Roles.Patient, cancellationToken);
            if(role == null)
            {
                return Result<UserResponseDto>.Failure(ErrorCode.ValidationError, "Rol tapılmadı.");
            }

            var confirmationToken = _secureTokenGenerator.GenerateToken();

            var user = UserMapper.ToEntity(request.Fullname, request.Username, email.Value, _passwordHasher.HashPassword(request.Password), request.DateOfBirth, gender, role);

            _userRepository.Add(user);
            await _unitOfWork.SaveChangesAsync();   

            var confirmationLink = $"{_clientAppSettings.BaseUrl}/confirm-email?userId={user.Id}&token={Uri.EscapeDataString(confirmationToken)}";

            await _emailService.SendEmailConfirmationAsync(user.Email, user.FullName, confirmationLink);

            return Result<UserResponseDto>.Success(UserMapper.ToDto(user));
        }

        
    }
}
