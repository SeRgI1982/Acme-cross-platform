using Acme.Core.Models;
using Acme.Core.Services;
using Acme.Core.ViewModels;
using Microsoft.Extensions.Logging.Debug;
using Moq;
using Xunit;

namespace Acme.Core.Tests.ViewModels
{
    public class ShellViewModelTests
    {
        [Fact]
        public async Task ShouldContainsVideosAfterInitialization()
        {
            // Arrange
            var videos = new List<Video> { new Video { Title = "Test Video" } };
            var dialogServiceMock = new Mock<IDialogService>();
            var videoServiceMock = new Mock<IVideoService>();
            videoServiceMock.Setup(x => x.GetVideosAsync()).ReturnsAsync(videos);
            var loggerProvider = new DebugLoggerProvider();
            var shellViewModel = new ShellViewModel(videoServiceMock.Object, loggerProvider, dialogServiceMock.Object);

            // Act
            await shellViewModel.InitializeCommand.ExecuteAsync(null);

            // Assert
            Assert.NotNull(shellViewModel.Videos);
            Assert.Collection(shellViewModel.Videos, video => Assert.Equal("Test Video", video.Title));
        }

        [Fact]
        public async Task ShouldAppendCreatedMovieAfterAddCommand()
        {
            var videos = new List<Video> { new Video { Id = "1", Title = "Existing" } };
            var createRequest = new CreateVideoRequest
            {
                Title = "New Movie",
                BulletText = "Bullet",
                Description = "Description",
                DurationMinutes = 120,
                PosterUrl = "https://example.com/poster.png"
            };
            var createdVideo = new Video { Id = "2", Title = "New Movie" };

            var dialogServiceMock = new Mock<IDialogService>();
            dialogServiceMock.Setup(x => x.ShowAddMovieAsync()).ReturnsAsync(createRequest);

            var videoServiceMock = new Mock<IVideoService>();
            videoServiceMock.Setup(x => x.GetVideosAsync()).ReturnsAsync(videos);
            videoServiceMock.Setup(x => x.CreateVideoAsync(createRequest)).ReturnsAsync(createdVideo);

            var loggerProvider = new DebugLoggerProvider();
            var shellViewModel = new ShellViewModel(videoServiceMock.Object, loggerProvider, dialogServiceMock.Object);

            await shellViewModel.InitializeCommand.ExecuteAsync(null);
            await shellViewModel.AddMovieCommand.ExecuteAsync(null);

            Assert.Equal(2, shellViewModel.Videos.Count());
            Assert.Equal("New Movie", shellViewModel.Videos.Last().Title);
            videoServiceMock.Verify(x => x.CreateVideoAsync(createRequest), Times.Once);
        }

        [Fact]
        public async Task ShouldNotCreateMovieWhenAddDialogCanceled()
        {
            var videos = new List<Video> { new Video { Id = "1", Title = "Existing" } };
            var dialogServiceMock = new Mock<IDialogService>();
            dialogServiceMock.Setup(x => x.ShowAddMovieAsync()).ReturnsAsync((CreateVideoRequest?)null);

            var videoServiceMock = new Mock<IVideoService>();
            videoServiceMock.Setup(x => x.GetVideosAsync()).ReturnsAsync(videos);

            var loggerProvider = new DebugLoggerProvider();
            var shellViewModel = new ShellViewModel(videoServiceMock.Object, loggerProvider, dialogServiceMock.Object);

            await shellViewModel.InitializeCommand.ExecuteAsync(null);
            await shellViewModel.AddMovieCommand.ExecuteAsync(null);

            Assert.Single(shellViewModel.Videos);
            videoServiceMock.Verify(x => x.CreateVideoAsync(It.IsAny<CreateVideoRequest>()), Times.Never);
        }
    }
}
