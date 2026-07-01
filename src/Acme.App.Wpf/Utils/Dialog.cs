using Acme.Core.Services;
using Acme.Core.Models;
using System.Windows;
using System.Windows.Controls;

namespace Acme.App.Wpf.Utils
{
    internal class Dialog : IDialogService
    {
        public Task ShowMessageAsync(string title, string content)
        {
            MessageBox.Show(title, content);
            return Task.CompletedTask;
        }

        public Task<CreateVideoRequest?> ShowAddMovieAsync()
        {
            var titleTextBox = new TextBox();
            var bulletTextBox = new TextBox();
            var descriptionTextBox = new TextBox
            {
                AcceptsReturn = true,
                Height = 80,
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto
            };
            var durationTextBox = new TextBox();
            var posterUrlTextBox = new TextBox();

            var okButton = new Button
            {
                Content = "OK",
                IsDefault = true,
                IsEnabled = false,
                MinWidth = 90,
                Margin = new Thickness(0, 0, 8, 0)
            };
            var cancelButton = new Button
            {
                Content = "Cancel",
                IsCancel = true,
                MinWidth = 90
            };

            var grid = new Grid
            {
                Margin = new Thickness(16)
            };

            for (var i = 0; i < 10; i++)
            {
                grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            }

            void AddLabeledControl(string label, Control control, int row)
            {
                var textBlock = new TextBlock
                {
                    Text = label,
                    Margin = new Thickness(0, 0, 0, 4)
                };
                Grid.SetRow(textBlock, row);
                grid.Children.Add(textBlock);

                control.Margin = new Thickness(0, 0, 0, 10);
                Grid.SetRow(control, row + 1);
                grid.Children.Add(control);
            }

            AddLabeledControl("Title", titleTextBox, 0);
            AddLabeledControl("Bullet Text", bulletTextBox, 2);
            AddLabeledControl("Description", descriptionTextBox, 4);
            AddLabeledControl("Duration in Minutes", durationTextBox, 6);
            AddLabeledControl("URL to Movie Poster", posterUrlTextBox, 8);

            var buttonPanel = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                HorizontalAlignment = HorizontalAlignment.Right,
                Children = { okButton, cancelButton }
            };
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            Grid.SetRow(buttonPanel, 10);
            grid.Children.Add(buttonPanel);

            var dialog = new Window
            {
                Title = "Add new movie",
                Content = grid,
                SizeToContent = SizeToContent.WidthAndHeight,
                ResizeMode = ResizeMode.NoResize,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Owner = Application.Current?.MainWindow
            };

            CreateVideoRequest? result = null;

            titleTextBox.TextChanged += (_, _) => okButton.IsEnabled = !string.IsNullOrWhiteSpace(titleTextBox.Text);
            okButton.Click += (_, _) =>
            {
                _ = int.TryParse(durationTextBox.Text, out var durationMinutes);
                result = new CreateVideoRequest
                {
                    Title = titleTextBox.Text.Trim(),
                    BulletText = bulletTextBox.Text,
                    Description = descriptionTextBox.Text,
                    DurationMinutes = durationMinutes,
                    PosterUrl = posterUrlTextBox.Text
                };

                dialog.DialogResult = true;
                dialog.Close();
            };
            cancelButton.Click += (_, _) =>
            {
                dialog.DialogResult = false;
                dialog.Close();
            };

            dialog.ShowDialog();

            return Task.FromResult(result);
        }
    }
}
