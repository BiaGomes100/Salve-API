using UserCrud.Api.DTOs;
using UserCrud.Api.Models;
using UserCrud.Api.Repositories;

namespace UserCrud.Api.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _repository;
    private readonly ILogger<UserService> _logger;

    public UserService(IUserRepository repository, ILogger<UserService> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task<UserDto?> GetByIdAsync(Guid id)
    {
        var user = await _repository.GetByIdAsync(id);
        return user is null ? null : MapToDto(user);
    }

    public async Task<UserDto?> UpdateAsync(Guid id, UpdateUserDto dto)
    {
        var user = await _repository.GetByIdAsync(id);
        if (user is null)
            return null;

        var emailOwner = await _repository.GetByEmailAsync(dto.Email);
        if (emailOwner is not null && emailOwner.Id != id)
        {
            _logger.LogWarning("Attempt to update user {UserId} with duplicate email {Email}", id, Sanitize(dto.Email));
            throw new InvalidOperationException($"A user with email '{dto.Email}' already exists.");
        }

        user.Name = dto.Name;
        user.Email = dto.Email;
        user.UpdatedAt = DateTime.UtcNow;

        if (!string.IsNullOrWhiteSpace(dto.Password))
        {
            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);
        }

        var updated = await _repository.UpdateAsync(user);
        _logger.LogInformation("Updated user {UserId}", updated.Id);
        return MapToDto(updated);
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var user = await _repository.GetByIdAsync(id);
        if (user is null)
            return false;

        await _repository.DeleteAsync(user);
        _logger.LogInformation("Deleted user {UserId}", id);
        return true;
    }

    private static UserDto MapToDto(User user) => new()
    {
        Id = user.Id,
        Name = user.Name,
        Email = user.Email,
        CreatedAt = user.CreatedAt,
        UpdatedAt = user.UpdatedAt
    };

    private static string Sanitize(string value) =>
        value.Replace("\r", string.Empty).Replace("\n", string.Empty);
}
