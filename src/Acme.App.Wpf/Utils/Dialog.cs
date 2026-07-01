using Acme.Core.Services;
using Acme.Core.ViewModels;
using System.Windows;

namespace Acme.App.Wpf.Utils
{
    internal class Dialog : IDialogService
    {
        public Task ShowMessageAsync(string title, string content)
        {
            MessageBox.Show(title, content);
            return Task.CompletedTask;
        }

        public async Task<bool> ShowDialogWithInputAsync(Core.Models.AddMovieParameters parameters)
        {
            var dialogWindow = new Pages.AddMovieDialog();
            var vm = (AddMovieDialogVM)dialogWindow.DataContext!;

            if (!string.IsNullOrEmpty(parameters.Title))         vm.Title       = parameters.Title;
            if (!string.IsNullOrEmpty(parameters.BulletText))     vm.BulletText  = parameters.BulletText;
            if (!string.IsNullOrEmpty(parameters.Description))    vm.Description = parameters.Description;
            vm.DurationMinutes = parameters.DurationMinutes;
            if (!string.IsNullOrEmpty(parameters.PosterUrl))      vm.PosterUrl   = parameters.PosterUrl;

            bool? result = dialogWindow.ShowDialog();
            var ok = (result == true) && !string.IsNullOrWhiteSpace(vm.Title);

            if (ok)
            {
                parameters.Title       = vm.ToParameters().Title;
                parameters.BulletText  = vm.ToParameters().BulletText;
                parameters.Description = vm.ToParameters().Description;
                parameters.DurationMinutes = vm.ToParameters().DurationMinutes;
                parameters.PosterUrl   = vm.ToParameters().PosterUrl;
            }

            return ok;
        }
    }
}
