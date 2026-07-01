using Acme.Core.Models;
using Acme.Core.Services;
using CommunityToolkit.Diagnostics;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Logging;

namespace Acme.Core.ViewModels
{
    internal partial class ShellViewModel : ObservableObject, IShellViewModel
    {
        private readonly ILogger _logger;
        private readonly IDialogService _dialogService;
        private readonly IVideoService _service;

        [ObservableProperty]
        private bool _isBusy;

        [ObservableProperty]
        private Video _selectedVideo;

        [ObservableProperty]
        private int _selectedVideoIndex;

        [ObservableProperty]
        private IEnumerable<Video> _videos;

        public ShellViewModel(IVideoService service, ILoggerProvider loggerProvider, IDialogService dialogService)
        {
            Guard.IsNotNull(nameof(loggerProvider));
            Guard.IsNotNull(nameof(service));
            Guard.IsNotNull(nameof(dialogService));

            _service = service;
            _logger = loggerProvider.CreateLogger(nameof(ShellViewModel));
            _dialogService = dialogService;
        }

        [RelayCommand]
        private async Task InitializeAsync()
        {
            try
            {
                IsBusy = true;

                var videos = await _service.GetVideosAsync();

                // Simulate long loading
                await Task.Delay(2000);

                Videos = videos;
                SelectedVideo = Videos.FirstOrDefault();
                MovePrevCommand.NotifyCanExecuteChanged();
                MoveNextCommand.NotifyCanExecuteChanged();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unable to load videos.");
                await _dialogService.ShowMessageAsync("Error", "Unable to load videos.");
            }
            finally
            {
                IsBusy = false;
            }
        }

        private bool CanMoveNext(int index) => Videos is not null && index + 1 < Videos.Count();

        private bool CanMovePrev(int index) => Videos is not null && index - 1 >= 0;

        [RelayCommand(CanExecute = nameof(CanMoveNext))]
        private void MoveNext(int index) => SelectedVideo = Videos.ElementAtOrDefault(index + 1);

        [RelayCommand(CanExecute = nameof(CanMovePrev))]
        private void MovePrev(int index) => SelectedVideo = Videos.ElementAtOrDefault(index - 1);

        partial void OnSelectedVideoChanged(Video value)
        {
            SelectedVideoIndex = Videos.Select((v, i) => new { Video = v, Index = i })
                                       .FirstOrDefault(v => v.Video == value)?.Index ?? -1;
        }

        [RelayCommand]
        private async Task AddMovieAsync()
        {
            var fields = new[]
            {
                new AddVideoDialogField { Name = "Title", Placeholder = "Enter movie title", IsRequired = true },
                new AddVideoDialogField { Name = "Bullet Text", Placeholder = "Short description", IsRequired = false },
                new AddVideoDialogField { Name = "Description", Placeholder = "Full description", IsRequired = false },
                new AddVideoDialogField { Name = "Duration (Minutes)", Placeholder = "e.g. 120", IsRequired = false },
                new AddVideoDialogField { Name = "Poster URL", Placeholder = "https://example.com/poster.jpg", IsRequired = false },
            };

            var result = await _dialogService.ShowAddVideoInputAsync(
                fields,
                confirmButtonText: "OK",
                cancelButtonText: "Cancel");

            if (result is null || !result.Confirmed)
            {
                return;
            }

            IsBusy = true;

            try
            {
                var video = new Video
                {
                    Title = result.Values.GetValueOrDefault("Title", string.Empty),
                    BulletText = result.Values.GetValueOrDefault("Bullet Text", string.Empty),
                    Description = result.Values.GetValueOrDefault("Description", string.Empty),
                    Duration = int.TryParse(result.Values.GetValueOrDefault("Duration (Minutes)", "0"), out var duration) ? duration * 60 : 0,
                    ArtUrl = result.Values.GetValueOrDefault("Poster URL", string.Empty)
                };

                await _service.AddVideoAsync(video);

                // Refresh videos from server and append the new one
                Videos = (Videos ?? Array.Empty<Video>()).Concat(new[] { video });

                SelectedVideo = video;
                MovePrevCommand.NotifyCanExecuteChanged();
                MoveNextCommand.NotifyCanExecuteChanged();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unable to add movie.");

                var errorMessage = ex.Message ?? "Failed to add the movie.";
                await _dialogService.ShowMessageAsync("Error", errorMessage);
            }
            finally
            {
                IsBusy = false;
            }
        }
    }
}
