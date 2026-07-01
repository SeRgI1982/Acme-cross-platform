using Acme.Core.Services;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Acme.App.Wpf.Utils
{
    internal class Dialog : IDialogService
    {
        public Task ShowMessageAsync(string title, string content)
        {
            MessageBox.Show(content, title);
            return Task.CompletedTask;
        }

        public async Task<AddMovieInputResult?> ShowAddVideoInputAsync(
            IEnumerable<AddVideoDialogField> fields,
            string confirmButtonText = "OK",
            string cancelButtonText = "Cancel")
        {
            var inputs = new Dictionary<string, TextBox>();
            var fieldList = fields.ToList();

            var stackPanel = new StackPanel { Margin = new Thickness(16) };

            foreach (var field in fieldList)
            {
                stackPanel.Children.Add(new TextBlock
                {
                    Text = field.Name,
                    Margin = new Thickness(0, 6, 0, 2),
                    FontSize = 13,
                    Foreground = Brushes.Black
                });

                var textBox = new TextBox
                {
                    Width = 350,
                    Margin = new Thickness(0, 0, 0, 8)
                };
                inputs[field.Name] = textBox;
                stackPanel.Children.Add(textBox);
            }

            var separator = new Border { Height = 1, Background = Brushes.Gray, Margin = new Thickness(0, 6, 0, 12) };
            stackPanel.Children.Add(separator);

            var buttonPanel = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                HorizontalAlignment = HorizontalAlignment.Right,
                Margin = new Thickness(0, 8, 0, 0)
            };

            var okButton = new Button
            {
                Content = confirmButtonText,
                Width = 80,
                Margin = new Thickness(0, 0, 8, 0),
                IsDefault = true
            };
            var cancelButton = new Button
            {
                Content = cancelButtonText,
                Width = 80,
                IsCancel = true
            };

            buttonPanel.Children.Add(okButton);
            buttonPanel.Children.Add(cancelButton);
            stackPanel.Children.Add(buttonPanel);

            var dialogWindow = new Window
            {
                Title = "Add new movie",
                Width = 400,
                Height = 350,
                ResizeMode = ResizeMode.NoResize,
                WindowStartupLocation = WindowStartupLocation.CenterScreen,
                Background = Brushes.White,
                Content = stackPanel
            };

            var result = dialogWindow.ShowDialog() == true;

            if (result)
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
    }
}
