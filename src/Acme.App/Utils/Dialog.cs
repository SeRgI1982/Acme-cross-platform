using Acme.Core.Services;
using CommunityToolkit.Diagnostics;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Collections.Generic;
using System.Linq;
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

            contentDialog.ShowAsync();
        }

        public async Task<AddMovieInputResult?> ShowAddVideoInputAsync(
            IEnumerable<AddVideoDialogField> fields,
            string confirmButtonText = "OK",
            string cancelButtonText = "Cancel")
        {
            var stackPanel = new StackPanel();

            // Convert to list to allow multiple enumerations
            var fieldList = fields.ToList();

            var inputs = new Dictionary<string, TextBox>();

            foreach (var field in fieldList)
            {
                var textBlock = new TextBlock
                {
                    Text = field.Name,
                    Margin = new Thickness(0, 6, 0, 2),
                    FontSize = 13
                };
                stackPanel.Children.Add(textBlock);

                var textBox = new TextBox
                {
                    PlaceholderText = field.Placeholder,
                    MinWidth = 300,
                    Margin = new Thickness(0, 0, 0, 6)
                };
                inputs[field.Name] = textBox;
                stackPanel.Children.Add(textBox);
            }

            var contentDialog = new ContentDialog()
            {
                XamlRoot = _ownerWindow.Content.XamlRoot,
                Title = "Add new movie",
                Content = stackPanel,
                PrimaryButtonText = confirmButtonText,
                SecondaryButtonText = cancelButtonText,
                DefaultButton = ContentDialogButton.Primary,
            };

            var result = await contentDialog.ShowAsync().AsTask();

            if (result == ContentDialogResult.Primary)
            {
                return new AddMovieInputResult
                {
                    Confirmed = true,
                    Values = inputs.ToDictionary(
                        kvp => kvp.Key,
                        kvp => kvp.Value.Text ?? string.Empty)
                };
            }

            return null;
        }

        public void SetOwnerWindow(Window window)
        {
            Guard.IsNotNull(window, nameof(window));

            _ownerWindow = window;
        }
    }
}
