using Acme.Core.Services;
using Microsoft.Maui.Controls;

namespace Acme.App.Maui.Utils
{
    internal class Dialog : IDialogService
    {
        private static Page CurrentPage => Application.Current?.Windows?.FirstOrDefault()?.Page 
                                         ?? Application.Current?.MainPage;

        public Task ShowMessageAsync(string title, string content)
        {
            var page = CurrentPage;
            return page?.DisplayAlertAsync(title, content, "OK") ?? Task.CompletedTask;
        }

        public async Task<bool> ShowDialogWithInputAsync(Core.Models.AddMovieParameters parameters)
        {
            // Minimal MAUI implementation: show a simple confirmation explaining the limitation.
            // On platforms without built-in single-line input prompts, richer dialog UX requires adding
            // CommunityToolkit.Maui.InputPrompt or similar - we keep scope tight per project constraints.
            var page = CurrentPage;
            if (page is null) return false;

            await page.DisplayAlertAsync(
                "Add new movie",
                "Mobile input forms are not available on this platform without external packages.\n\nUse the WPF desktop app to add movies.",
                "OK");

            return false;
        }
    }
}
