using Acme.Core.Services;
using Microsoft.Maui.Controls;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Acme.App.Maui.Utils
{
    internal class Dialog : IDialogService
    {
        public Task ShowMessageAsync(string title, string content)
        {
            var page = Application.Current?.Windows.FirstOrDefault()?.Page;
            return page?.DisplayAlertAsync(title, content, "OK") ?? Task.CompletedTask;
        }

        public async Task<AddMovieInputResult?> ShowAddVideoInputAsync(
            IEnumerable<AddVideoDialogField> fields,
            string confirmButtonText = "OK",
            string cancelButtonText = "Cancel")
        {
            var page = Application.Current?.Windows.FirstOrDefault()?.Page;
            if (page == null) return null;

            var result = new AddMovieInputResult();
            var entryValues = new Dictionary<string, Entry>();
            var fieldList = fields.ToList();

            var stackLayout = new StackLayout
            {
                Spacing = 8,
                Padding = 20
            };

            foreach (var field in fieldList)
            {
                var label = new Label
                {
                    Text = field.Name,
                    FontSize = 13,
                    FontAttributes = FontAttributes.Bold,
                    Margin = new Thickness(0, 6, 0, 2)
                };
                stackLayout.Children.Add(label);

                var entry = new Entry
                {
                    Placeholder = field.Placeholder,
                    Margin = new Thickness(0, 0, 0, 4)
                };
                entryValues[field.Name] = entry;
                stackLayout.Children.Add(entry);
            }

            // Divider
            var divider = new BoxView
            {
                HeightRequest = 1,
                Color = Colors.Gray,
                Margin = new Thickness(0, 8, 0, 12)
            };
            stackLayout.Children.Add(divider);

            // Button container
            var buttonContainer = new Grid
            {
                ColumnDefinitions = {
                    new ColumnDefinition { Width = GridLength.Star },
                    new ColumnDefinition { Width = GridLength.Star }
                }
            };

            var confirmButton = new Button
            {
                Text = confirmButtonText,
                BackgroundColor = Colors.Blue,
                TextColor = Colors.White,
                HorizontalOptions = LayoutOptions.Fill,
                Margin = new Thickness(0, 8, 4, 0)
            };
            confirmButton.Clicked += (s, e) => 
            { 
                result.Confirmed = true; 
                result.Values = entryValues.ToDictionary(kvp => kvp.Key, kvp => kvp.Value.Text ?? string.Empty); 
                //dialogPage.Close();
             };

            var cancelButton = new Button
            {
                Text = cancelButtonText,
                BackgroundColor = Colors.Gray,
                TextColor = Colors.White,
                HorizontalOptions = LayoutOptions.Fill,
                Margin = new Thickness(4, 8, 0, 0)
            };
            //cancelButton.Clicked += (s, e) => { dialogPage.Close(); };

            Grid.SetColumn(confirmButton, 0);
            Grid.SetColumn(cancelButton, 1);

            buttonContainer.Children.Add(confirmButton);
            buttonContainer.Children.Add(cancelButton);
            stackLayout.Children.Add(buttonContainer);

            var dialogPage = new ContentPage
            {
                Content = stackLayout
            };

            //await page.DisplayModalAsync(dialogPage);

            return result.Confirmed ? result : null;
        }
    }
}
