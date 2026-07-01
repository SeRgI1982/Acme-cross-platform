using Acme.Core.Services;
using Acme.Core.Models;
using Microsoft.Maui.Controls;

namespace Acme.App.Maui.Utils
{
    internal class Dialog : IDialogService
    {
        public Task ShowMessageAsync(string title, string content)
        {
            var page = Application.Current?.Windows.FirstOrDefault()?.Page;
            return page?.DisplayAlertAsync(title, content, "OK") ?? Task.CompletedTask;
        }

        public async Task<CreateVideoRequest?> ShowAddMovieAsync()
        {
            var page = Application.Current?.Windows.FirstOrDefault()?.Page;
            if (page is null)
            {
                return null;
            }

            var title = await page.DisplayPromptAsync("Add new movie", "Title", "OK", "Cancel", keyboard: Keyboard.Text);
            if (title is null)
            {
                return null;
            }

            if (string.IsNullOrWhiteSpace(title))
            {
                await page.DisplayAlert("Validation failed", "Title is required.", "OK");
                return null;
            }

            var bulletText = await page.DisplayPromptAsync("Add new movie", "Bullet Text", "OK", "Cancel", keyboard: Keyboard.Text) ?? string.Empty;
            var description = await page.DisplayPromptAsync("Add new movie", "Description", "OK", "Cancel", keyboard: Keyboard.Text) ?? string.Empty;
            var duration = await page.DisplayPromptAsync("Add new movie", "Duration in Minutes", "OK", "Cancel", keyboard: Keyboard.Numeric) ?? "0";
            var posterUrl = await page.DisplayPromptAsync("Add new movie", "URL to Movie Poster", "OK", "Cancel", keyboard: Keyboard.Url) ?? string.Empty;

            _ = int.TryParse(duration, out var durationMinutes);

            return new CreateVideoRequest
            {
                Title = title.Trim(),
                BulletText = bulletText,
                Description = description,
                DurationMinutes = durationMinutes,
                PosterUrl = posterUrl
            };
        }
    }
}
