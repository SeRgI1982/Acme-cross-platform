using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Acme.Core.ViewModels
{
    /// <summary>
    /// View-Model for the Add Movie input dialogue. Holds bound properties for each form field
    /// and exposes an observable IsValid flag so the OK button can be data-bound to it.
    /// </summary>
    internal partial class AddMovieDialogVM : ObservableObject
    {
        [ObservableProperty] private string _title = string.Empty;

        [ObservableProperty] private string _bulletText = string.Empty;

        [ObservableProperty] private string _description = string.Empty;

        [ObservableProperty] private int _durationMinutes;

        [ObservableProperty] private string _posterUrl = string.Empty;

        partial void OnTitleChanged(string value) => OnPropertyChanged(nameof(IsValid));

        /// <summary>True when Title contains a non-empty trimmed value.</summary>
        public bool IsValid => !string.IsNullOrWhiteSpace(Title);

        [RelayCommand(CanExecute = nameof(IsValid))]
        private void Ok() { /* Command placeholder; host captures the event via Click binding. */ }

        /// <summary>Pull every field out into an <see cref="Acme.Core.Models.AddMovieParameters"/> instance.</summary>
        public Acme.Core.Models.AddMovieParameters ToParameters()
        {
            return new Acme.Core.Models.AddMovieParameters
            {
                Title = Title ?? string.Empty,
                BulletText = BulletText ?? string.Empty,
                Description = Description ?? string.Empty,
                DurationMinutes = Math.Max(0, DurationMinutes),
                PosterUrl = PosterUrl ?? string.Empty
            };
        }
    }
}
