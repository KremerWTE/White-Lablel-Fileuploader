using Xunit;
using Moq;
using FluentAssertions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using WTEFileUploader.Services;

namespace WTEFileUploader.Tests.Services;

public class S3ServiceTests
{
    private readonly Mock<IConfiguration> _mockConfiguration;
    private readonly Mock<ILogger<S3Service>> _mockLogger;

    public S3ServiceTests()
    {
        _mockConfiguration = new Mock<IConfiguration>();
        _mockLogger = new Mock<ILogger<S3Service>>();

        // Setup mock configuration
        _mockConfiguration.Setup(c => c["AWS:AccessKey"]).Returns("test-access-key");
        _mockConfiguration.Setup(c => c["AWS:SecretKey"]).Returns("test-secret-key");
        _mockConfiguration.Setup(c => c["AWS:Region"]).Returns("us-east-1");
        _mockConfiguration.Setup(c => c["AWS:S3:BucketName"]).Returns("test-bucket");
        _mockConfiguration.Setup(c => c["AWS:S3:Folder"]).Returns("assets");
    }

    [Fact]
    public async Task GeneratePreSignedUploadUrlAsync_ValidInput_ReturnsUrlWithGuid()
    {
        // Arrange
        var service = new S3Service(_mockConfiguration.Object, _mockLogger.Object);
        var fileName = "test-file.pdf";
        var contentType = "application/pdf";

        // Act
        var result = await service.GeneratePreSignedUploadUrlAsync(fileName, contentType);

        // Assert
        result.Should().NotBeNull();
        result.PresignedUrl.Should().NotBeNullOrEmpty();
        result.S3Path.Should().NotBeNullOrEmpty();
        result.FileName.Should().NotBeNullOrEmpty();
        result.FileName.Should().Contain("-"); // Should contain GUID separator
        result.FileName.Should().EndWith(".pdf");
    }

    [Fact]
    public async Task GeneratePreSignedUploadUrlAsync_PreservesFileExtension()
    {
        // Arrange
        var service = new S3Service(_mockConfiguration.Object, _mockLogger.Object);
        var fileName = "document.docx";
        var contentType = "application/vnd.openxmlformats-officedocument.wordprocessingml.document";

        // Act
        var result = await service.GeneratePreSignedUploadUrlAsync(fileName, contentType);

        // Assert
        result.FileName.Should().EndWith(".docx");
        result.S3Path.Should().EndWith(".docx");
    }

    [Fact]
    public async Task GeneratePreSignedUploadUrlAsync_S3PathIncludesDateStructure()
    {
        // Arrange
        var service = new S3Service(_mockConfiguration.Object, _mockLogger.Object);
        var fileName = "test.pdf";
        var contentType = "application/pdf";

        // Act
        var result = await service.GeneratePreSignedUploadUrlAsync(fileName, contentType);

        // Assert
        var today = DateTime.UtcNow;
        result.S3Path.Should().Contain($"assets/{today:yyyy}/{today:MM}/{today:dd}/");
    }

    [Theory]
    [InlineData("")]
    [InlineData(null)]
    [InlineData("   ")]
    public async Task GeneratePreSignedUploadUrlAsync_EmptyFileName_ThrowsArgumentException(string invalidFileName)
    {
        // Arrange
        var service = new S3Service(_mockConfiguration.Object, _mockLogger.Object);
        var contentType = "application/pdf";

        // Act
        Func<Task> act = async () => await service.GeneratePreSignedUploadUrlAsync(invalidFileName, contentType);

        // Assert
        await act.Should().ThrowAsync<ArgumentException>();
    }

    [Theory]
    [InlineData("")]
    [InlineData(null)]
    [InlineData("   ")]
    public async Task GeneratePreSignedUploadUrlAsync_EmptyContentType_ThrowsArgumentException(string invalidContentType)
    {
        // Arrange
        var service = new S3Service(_mockConfiguration.Object, _mockLogger.Object);
        var fileName = "test.pdf";

        // Act
        Func<Task> act = async () => await service.GeneratePreSignedUploadUrlAsync(fileName, invalidContentType);

        // Assert
        await act.Should().ThrowAsync<ArgumentException>();
    }

    [Fact]
    public async Task GeneratePreSignedUploadUrlAsync_FileNameWithPathTraversal_SanitizesPath()
    {
        // Arrange
        var service = new S3Service(_mockConfiguration.Object, _mockLogger.Object);
        var fileName = "../../etc/passwd";
        var contentType = "text/plain";

        // Act
        var result = await service.GeneratePreSignedUploadUrlAsync(fileName, contentType);

        // Assert
        result.FileName.Should().StartWith("passwd-"); // Filename starts with "passwd" (sanitized)
        result.FileName.Should().Contain("-"); // Contains GUID separator
        result.S3Path.Should().NotContain(".."); // No path traversal in S3 path
    }

    [Fact]
    public void GeneratePreSignedDownloadUrl_ValidInput_ReturnsUrl()
    {
        // Arrange
        var service = new S3Service(_mockConfiguration.Object, _mockLogger.Object);
        var s3Path = "assets/2025/11/10/test-file.pdf";
        var originalFileName = "test-file.pdf";

        // Act
        var result = service.GeneratePreSignedDownloadUrl(s3Path, originalFileName);

        // Assert
        result.Should().NotBeNullOrEmpty();
        result.Should().Contain(s3Path);
    }

    [Theory]
    [InlineData("")]
    [InlineData(null)]
    [InlineData("   ")]
    public void GeneratePreSignedDownloadUrl_EmptyS3Path_ThrowsArgumentException(string invalidS3Path)
    {
        // Arrange
        var service = new S3Service(_mockConfiguration.Object, _mockLogger.Object);

        // Act
        Action act = () => service.GeneratePreSignedDownloadUrl(invalidS3Path);

        // Assert
        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Constructor_MissingAWSAccessKey_ThrowsInvalidOperationException()
    {
        // Arrange
        var mockConfig = new Mock<IConfiguration>();
        mockConfig.Setup(c => c["AWS:AccessKey"]).Returns((string)null);
        mockConfig.Setup(c => c["AWS:SecretKey"]).Returns("test-secret-key");
        mockConfig.Setup(c => c["AWS:Region"]).Returns("us-east-1");
        mockConfig.Setup(c => c["AWS:S3:BucketName"]).Returns("test-bucket");

        // Act
        Action act = () => new S3Service(mockConfig.Object, _mockLogger.Object);

        // Assert
        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*AccessKey*");
    }

    [Fact]
    public void Constructor_ValidConfiguration_CreatesService()
    {
        // Arrange
        var mockConfig = new Mock<IConfiguration>();
        mockConfig.Setup(c => c["AWS:AccessKey"]).Returns("test-access-key");
        mockConfig.Setup(c => c["AWS:SecretKey"]).Returns("test-secret-key");
        mockConfig.Setup(c => c["AWS:Region"]).Returns("us-east-1");
        mockConfig.Setup(c => c["AWS:S3:BucketName"]).Returns("test-bucket");
        mockConfig.Setup(c => c["AWS:S3:Folder"]).Returns("assets");

        // Act
        var service = new S3Service(mockConfig.Object, _mockLogger.Object);

        // Assert
        service.Should().NotBeNull();
    }
}
