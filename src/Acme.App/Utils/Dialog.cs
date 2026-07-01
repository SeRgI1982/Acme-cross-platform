using Acme.Core.Services;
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

        public async Task<bool> ShowDialogWithInputAsync(Core.Models.AddMovieParameters parameters)
        {
            var titleBox    = new TextBox { PlaceholderText = "Title *" };
            var bulletBox   = new TextBox { PlaceholderText = "Bullet Text" };
            var descBox     = new TextBox { PlaceholderText = "Description", AcceptsReturn = true, Height = 80 };
            var durBox      = new NumberBox { SmallChange = 1, Minimum = 0 };
            var posterBox   = new TextBox { PlaceholderText = "URL to Movie Poster" };

            titleBox.Text     = parameters.Title;
            bulletBox.Text    = parameters.BulletText;
            descBox.Text      = parameters.Description;
            durBox.Value      = Math.Max(0, parameters.DurationMinutes);
            posterBox.Text    = parameters.PosterUrl;

            // Layout: each field gets two rows (Label row + Control row).
            var formGrid = new Grid { RowSpacing = 12 };
            for (var i = 0; i < 7; i++)
                formGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            AddField(formGrid, 0, "Title *",         titleBox);       // rows 0-1
            AddField(formGrid, 2, "Bullet Text",     bulletBox);      // rows 2-3
            AddField(formGrid, 4, "Description",     descBox);        // rows 4-5 (multi-line)
            AddDurationRow(formGrid, 6, durBox);                            // row 6 (inline)
            AddField(formGrid, 8, "URL to Movie Poster", posterBox);         // rows 8-9

            var outerStack = new StackPanel { Spacing = 12 };
            outerStack.Children.Add(new TextBlock { Text = "Add a movie" });
            outerStack.Children.Add(formGrid);

            var dialog = new ContentDialog
            {
                XamlRoot              = _ownerWindow.Content.XamlRoot!,
                Title                 = "Add new movie",
                Content               = outerStack,
                PrimaryButtonText     = "OK",
                CloseButtonText       = "Cancel"
            };

            // Disable OK until Title has at least one non-whitespace character.
            void ApplyOkEnabled() => dialog.IsPrimaryButtonEnabled = !string.IsNullOrWhiteSpace(titleBox.Text);

            titleBox.TextChanged += (_, _) => ApplyOkEnabled();
            dialog.Opened  += (_, _) => ApplyOkEnabled();

            var result = await dialog.ShowAsync();
            if (result == ContentDialogResult.Primary && !string.IsNullOrWhiteSpace(titleBox.Text))
            {
                parameters.Title       = titleBox.Text ?? string.Empty;
                parameters.BulletText  = bulletBox.Text   ?? string.Empty;
                parameters.Description = descBox.Text     ?? string.Empty;
                parameters.DurationMinutes = durBox.Value > 0 ? (int)durBox.Value : 0;
                parameters.PosterUrl   = posterBox.Text ?? string.Empty;
            }

            return result == ContentDialogResult.Primary && !string.IsNullOrWhiteSpace(parameters.Title);
        }

        private static void AddField(Grid g, int labelRow, string label, UIElement control)
        {
            var lbl = new TextBlock { Text = label };
            Grid.SetRow(lbl, labelRow);
            g.Children.Add(lbl);

            if (control is TextBox t) t.Height = 32;
            Grid.SetRow(control as FrameworkElement, labelRow + 1);
            g.Children.Add(control);
        }

        private static void AddDurationRow(Grid g, int row, NumberBox durBox)
        {
            var lbl = new TextBlock { Text = "Duration in Minutes" };
            Grid.SetRow(lbl, row);
            g.Children.Add(lbl);

            durBox.Width = 120;
            Grid.SetRow(durBox, row);
            g.Children.Add(durBox);
        }

        public void SetOwnerWindow(Window window)
        {
            Guard.IsNotNull(window, nameof(window));
            _ownerWindow = window;
        }
    }
}
