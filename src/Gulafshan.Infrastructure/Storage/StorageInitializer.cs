using Gulafshan.Infrastructure.Settings;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Minio;
using Minio.DataModel.Args;

namespace Gulafshan.Infrastructure.Storage;

internal sealed class StorageInitializer(
    IMinioClient minio,
    IOptions<StorageSettings> settings,
    ILogger<StorageInitializer> logger) : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        try
        {
            var bucket = settings.Value.BucketName;

            var exists = await minio.BucketExistsAsync(
                new BucketExistsArgs().WithBucket(bucket),
                cancellationToken);

            if (exists) return;

            await minio.MakeBucketAsync(
                new MakeBucketArgs().WithBucket(bucket),
                cancellationToken);

            var policy = $$"""
                {
                    "Version": "2012-10-17",
                    "Statement": [{
                        "Effect": "Allow",
                        "Principal": {"AWS": ["*"]},
                        "Action": ["s3:GetObject"],
                        "Resource": ["arn:aws:s3:::{{bucket}}/*"]
                    }]
                }
                """;

            await minio.SetPolicyAsync(
                new SetPolicyArgs().WithBucket(bucket).WithPolicy(policy),
                cancellationToken);

            logger.LogInformation("Created bucket '{Bucket}' with public read policy", bucket);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "MinIO is unavailable. Storage features will not work until MinIO is running");
        }
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
