using Acme.Core.Services;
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
    }
}
