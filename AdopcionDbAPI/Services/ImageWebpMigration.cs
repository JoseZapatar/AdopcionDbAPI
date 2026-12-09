using AdopcionDbAPI.Context;
using Microsoft.EntityFrameworkCore;

namespace AdopcionDbAPI.Services;

public sealed record ImageWebpMigrationResult(
    int PetImagesConverted,
    int IdentificationImagesConverted,
    IReadOnlyList<string> SkippedRecords);

public static class ImageWebpMigration
{
    private const int BatchSize = 25;

    public static async Task<ImageWebpMigrationResult> RunAsync(
        AppDbContext context,
        CancellationToken cancellationToken = default)
    {
        var skippedRecords = new List<string>();
        var petImages = await ConvertPetImagesAsync(context, skippedRecords, cancellationToken);
        var identificationImages =
            await ConvertIdentificationImagesAsync(context, skippedRecords, cancellationToken);

        return new ImageWebpMigrationResult(petImages, identificationImages, skippedRecords);
    }

    private static async Task<int> ConvertPetImagesAsync(
        AppDbContext context,
        ICollection<string> skippedRecords,
        CancellationToken cancellationToken)
    {
        var lastId = 0;
        var convertedCount = 0;

        while (true)
        {
            var images = await context.PetImages
                .Where(image => image.id > lastId && image.imageContentType != ImageWebpConverter.ContentType)
                .OrderBy(image => image.id)
                .Take(BatchSize)
                .ToListAsync(cancellationToken);

            if (images.Count == 0)
                return convertedCount;

            var batchConvertedCount = 0;
            foreach (var image in images)
            {
                try
                {
                    image.imageData = ImageWebpConverter.Convert(image.imageData);
                    image.imageContentType = ImageWebpConverter.ContentType;
                    batchConvertedCount++;
                }
                catch (ImageConversionException exception)
                {
                    skippedRecords.Add($"PetImages.id={image.id}: {exception.Message}");
                }
            }

            await context.SaveChangesAsync(cancellationToken);
            lastId = images[^1].id;
            convertedCount += batchConvertedCount;
        }
    }

    private static async Task<int> ConvertIdentificationImagesAsync(
        AppDbContext context,
        ICollection<string> skippedRecords,
        CancellationToken cancellationToken)
    {
        var lastId = 0;
        var convertedCount = 0;

        while (true)
        {
            var images = await context.PublisherRequests
                .Where(request =>
                    request.id > lastId &&
                    request.identificationImageContentType != ImageWebpConverter.ContentType)
                .OrderBy(request => request.id)
                .Take(BatchSize)
                .ToListAsync(cancellationToken);

            if (images.Count == 0)
                return convertedCount;

            var batchConvertedCount = 0;
            foreach (var request in images)
            {
                try
                {
                    request.identificationImageData =
                        ImageWebpConverter.Convert(request.identificationImageData);
                    request.identificationImageContentType = ImageWebpConverter.ContentType;
                    batchConvertedCount++;
                }
                catch (ImageConversionException exception)
                {
                    skippedRecords.Add(
                        $"PublisherRequests.id={request.id}: {exception.Message}");
                }
            }

            await context.SaveChangesAsync(cancellationToken);
            lastId = images[^1].id;
            convertedCount += batchConvertedCount;
        }
    }
}
