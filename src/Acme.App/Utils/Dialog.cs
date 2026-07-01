using Acme.Core.Services;
using Acme.Core.Models;
using CommunityToolkit.Diagnostics;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Threading.Tasks;

namespace Acme.App.Utils
{
    internal class Dialog : IDialogService
    {
        private Window _ownerWindow;

        public async Task ShowMessageAsync(string title, string content)
        {
            ContentDialog contentDialog = new ContentDialog()
            {
                XamlRoot = _ownerWindow.Content.XamlRoot,
                Title = title,
                Content = content,
                CloseButtonText = "Ok"
            };

            await contentDialog.ShowAsync();
        }

        public async Task<CreateVideoRequest?> ShowAddMovieAsync()
        {
            var titleTextBox = new TextBox
            {
                Header = "Title",
                PlaceholderText = "Title"
            };

            var bulletTextBox = new TextBox
            {
                Header = "Bullet Text",
                PlaceholderText = "Bullet Text"
            };

            var descriptionTextBox = new TextBox
            {
                Header = "Description",
                PlaceholderText = "Description",
                TextWrapping = TextWrapping.Wrap,
                AcceptsReturn = true,
                MinHeight = 80
            };

            var durationTextBox = new TextBox
            {
                Header = "Duration in Minutes",
                PlaceholderText = "Duration in Minutes"
            };

            var posterUrlTextBox = new TextBox
            {
                Header = "URL to Movie Poster",
                PlaceholderText = "URL to Movie Poster"
            };

            var content = new StackPanel
            {
                Spacing = 12,
                Children =
                {
                    titleTextBox,
                    bulletTextBox,
                    descriptionTextBox,
                    durationTextBox,
                    posterUrlTextBox
                }
            };

            var contentDialog = new ContentDialog
            {
                XamlRoot = _ownerWindow.Content.XamlRoot,
                Title = "Add new movie",
                Content = content,
                PrimaryButtonText = "OK",
                CloseButtonText = "Cancel",
                DefaultButton = ContentDialogButton.Primary,
                IsPrimaryButtonEnabled = false
            };

            titleTextBox.TextChanged += (_, _) =>
            {
                contentDialog.IsPrimaryButtonEnabled = !string.IsNullOrWhiteSpace(titleTextBox.Text);
            };

            var result = await contentDialog.ShowAsync();
            if (result != ContentDialogResult.Primary)
            {
                return null;
            }

            _ = int.TryParse(durationTextBox.Text, out var durationMinutes);

            return new CreateVideoRequest
            {
                Title = titleTextBox.Text?.Trim() ?? string.Empty,
                BulletText = bulletTextBox.Text ?? string.Empty,
                Description = descriptionTextBox.Text ?? string.Empty,
                DurationMinutes = durationMinutes,
                PosterUrl = posterUrlTextBox.Text ?? string.Empty
            };
        }

        public void SetOwnerWindow(Window window)
        {
            Guard.IsNotNull(window, nameof(window));

            _ownerWindow = window;
        }
    }
}
