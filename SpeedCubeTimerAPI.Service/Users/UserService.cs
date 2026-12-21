using SpeedCubeTimerAPI.Contracts.User;
using SpeedCubeTimerAPI.Domain.Entities;
using SpeedCubeTimerAPI.Domain.Exceptions;
using SpeedCubeTimerAPI.Domain.Interfaces;

namespace SpeedCubeTimerAPI.Service.Users;

public sealed class UserService(IUserRepository userRepository, ICurrentUser currentUser, IUnitOfWork unitOfWork, TimeProvider clock)
{
    public async Task<User> CreateAsync(UserCreateRequest request, CancellationToken ct)
    {
        if (await userRepository.FindBySubjectAsync(currentUser.Subject, ct) is not null)
            throw new ProfileExistsException();
        
        var user = User.Create(currentUser.Subject, request.Name, clock.GetUtcNow());
        
        userRepository.Add(user);
        
        await unitOfWork.SaveChangesAsync(ct);
        return user;
    }

    public async Task<User> GetCurrentAsync(CancellationToken ct)
    {
        var user = await userRepository.FindBySubjectAsync(currentUser.Subject, ct);
        return user ?? throw new ProfileRequiredException();
    }
}