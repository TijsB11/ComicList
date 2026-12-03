using Logic.Interfaces;
using Logic.Models;
using Logic.Services;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;

namespace Logic.Tests;

[TestClass]
public class SeriesServiceTests
{
    private Mock<ISeriesRepository> _seriesRepositoryMock = null!;
    private Mock<IUserRepository> _userRepositoryMock = null!;
    private SeriesService _seriesService = null!;

    [TestInitialize]
    public void Setup()
    {
        _seriesRepositoryMock = new Mock<ISeriesRepository>();
        _userRepositoryMock = new Mock<IUserRepository>();

        _seriesService = new SeriesService(_seriesRepositoryMock.Object, _userRepositoryMock.Object);
    }

    private Series CreateTestSeries(int seriesId)
    {
        return new Series(
            seriesId,
            true,
            "Test Comic",
            "Test Description",
            "Action",
            8,
            null,
            DateTime.Now,
            10,
            null,
            null,
            9
        );
    }

    [TestMethod]
    public async Task ConnectSeriesToUserAsync_ThrowsException_WhenAlreadyConnected()
    {
        // Arrange
        int userId = 1;
        int seriesId = 5;

        var existingSeries = new List<Series> { CreateTestSeries(seriesId) };

        _seriesRepositoryMock
            .Setup(x => x.GetSeriesByUserIdAsync(userId))
            .ReturnsAsync(existingSeries);

        // Act and Assert
        await Assert.ThrowsExactlyAsync<Exception>(
            () => _seriesService.ConnectSeriesToUserAsync(userId, seriesId));

        _seriesRepositoryMock.Verify(
            x => x.PostUserSeriesAsync(It.IsAny<int>(), It.IsAny<int>()),
            Times.Never
        );
    }

    [TestMethod]
    public async Task ConnectSeriesToUserAsync_AddsSeries_WhenNotAlreadyConnected()
    {
        // Arrange
        int userId = 1;
        int seriesId = 5;

        _seriesRepositoryMock
            .Setup(x => x.GetSeriesByUserIdAsync(userId))
            .ReturnsAsync(new List<Series>());

        // Act
        await _seriesService.ConnectSeriesToUserAsync(userId, seriesId);

        // Assert
        _seriesRepositoryMock.Verify(
            x => x.PostUserSeriesAsync(userId, seriesId),
            Times.Once
        );
    }

    [TestMethod]
    public async Task GetSeriesPageInformationAsync_ThrowsException_WhenSeriesNotFound()
    {
        // Arrange
        int userId = 1;
        int seriesId = 1;

        _seriesRepositoryMock
            .Setup(x => x.GetSeriesByIdsAsync(userId, seriesId))
            .ThrowsAsync(new Exception("Series not found"));

        // Act and Assert
        await Assert.ThrowsExactlyAsync<Exception>(
            () => _seriesService.GetSeriesPageInformationAsync(userId, seriesId));
    }

    [TestMethod]
    public async Task GetSeriesPageInformationAsync_ReturnsSeries_WhenSeriesIsFound()
    {
        // Arrange
        int userId = 1;
        int seriesId = 1;

        var existingSeries = CreateTestSeries(seriesId);

        _seriesRepositoryMock
            .Setup(x => x.GetSeriesByIdsAsync(userId, seriesId))
            .ReturnsAsync(existingSeries);

        // Act
        Series series = await _seriesService.GetSeriesPageInformationAsync(userId, seriesId);

        // Assert
        Assert.AreEqual(existingSeries, series);
    }
}