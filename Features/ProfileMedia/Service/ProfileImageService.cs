using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using SystemManagementSystem.Features.ProfileMedia.Interface;

namespace SystemManagementSystem.Features.ProfileMedia.Service;

public sealed class ProfileImageService : IProfileImageService
{
    private const long MaximumImageBytes = 5 * 1024 * 1024;
    private static readonly HashSet<string> AllowedImageTypes = new(StringComparer.OrdinalIgnoreCase)
    {
        "image/jpeg",
        "image/png",
        "image/webp"
    };

    private readonly IConfiguration _configuration;

    public ProfileImageService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public async Task<string> UploadAsync(IFormFile image, Guid userId, CancellationToken cancellationToken)
    {
        ValidateImage(image);

        var cloudName = _configuration["Cloudinary:CloudName"];
        var apiKey = _configuration["Cloudinary:ApiKey"];
        var apiSecret = _configuration["Cloudinary:ApiSecret"];
        if (string.IsNullOrWhiteSpace(cloudName) ||
            string.IsNullOrWhiteSpace(apiKey) ||
            string.IsNullOrWhiteSpace(apiSecret))
        {
            throw new InvalidOperationException(
                "Cloudinary is not configured. Set Cloudinary__CloudName, Cloudinary__ApiKey, and Cloudinary__ApiSecret.");
        }

        var cloudinary = new Cloudinary(new Account(cloudName, apiKey, apiSecret));
        cloudinary.Api.Secure = true;

        await using var stream = image.OpenReadStream();
        var result = await cloudinary.UploadAsync(new ImageUploadParams
        {
            File = new FileDescription(Path.GetFileName(image.FileName), stream),
            PublicId = $"profile-images/{userId:N}",
            Overwrite = true
        }, cancellationToken);

        if (result.Error is not null)
        {
            throw new InvalidOperationException($"Cloudinary image upload failed: {result.Error.Message}");
        }

        if (result.SecureUrl is null)
        {
            throw new InvalidOperationException("Cloudinary did not return a secure profile image URL.");
        }

        return result.SecureUrl.AbsoluteUri;
    }

    private static void ValidateImage(IFormFile image)
    {
        if (image.Length <= 0)
        {
            throw new InvalidOperationException("Select a non-empty profile image.");
        }

        if (image.Length > MaximumImageBytes)
        {
            throw new InvalidOperationException("Profile images must be 5 MB or smaller.");
        }

        if (!AllowedImageTypes.Contains(image.ContentType))
        {
            throw new InvalidOperationException("Profile images must be JPEG, PNG, or WebP files.");
        }
    }
}
