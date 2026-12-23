namespace SystemManagementSystem.Features.ProfileMedia.Interface;

public interface IProfileImageService
{
    Task<string> UploadAsync(IFormFile image, Guid userId, CancellationToken cancellationToken);
}
