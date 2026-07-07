using Application.Commands;
using Application.Common.Interfaces;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Moq;

namespace Application.Tests;

public class CreateShortUrlHandlerTests
{
    [Fact]
    public async Task Should_Create_ShortUrl()
    {
        // Arrange

        var shortUrls = new List<ShortUrl>();

        var mockContext = new Mock<IApplicationDbContext>();

        mockContext
            .Setup(x => x.ShortUrls)
            .Returns(
                GetDbSetMock(shortUrls));

        mockContext
            .Setup(x => x.SaveChangesAsync(
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);


        var handler = new CreateShortUrlHandler(
            mockContext.Object);


        var command = new CreateShortUrlCommand(
            "https://google.com");


        // Act

        var result = await handler.Handle(
            command,
            CancellationToken.None);


        // Assert

        Assert.NotEqual(
            Guid.Empty,
            result);

        Assert.Single(shortUrls);

        Assert.Equal(
            "https://google.com",
            shortUrls[0].OriginalUrl);


        mockContext.Verify(
            x => x.SaveChangesAsync(
                It.IsAny<CancellationToken>()),
            Times.Once);
    }


    private static DbSet<ShortUrl> GetDbSetMock(
    List<ShortUrl> data)
    {
        var mockSet = new Mock<DbSet<ShortUrl>>();

        mockSet
            .Setup(x => x.AddAsync(
                It.IsAny<ShortUrl>(),
                It.IsAny<CancellationToken>()))
            .Callback<ShortUrl, CancellationToken>(
                (entity, _) =>
                {
                    data.Add(entity);
                })
            .ReturnsAsync(
                (ShortUrl entity, CancellationToken _) =>
                    null!);

        return mockSet.Object;
    }
}
