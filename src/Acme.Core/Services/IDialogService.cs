namespace Acme.Core.Services
{
    public interface IDialogService
    {
        Task ShowMessageAsync(string title, string content);

        /// <summary>
        /// Shows the "Add Movie" input dialog. Mutates <paramref name="parameters"/> with the
        /// user-entered values; returns true if OK was pressed (and Title is non-empty), or false
        /// if the user cancelled.
        /// </summary>
        Task<bool> ShowDialogWithInputAsync(Models.AddMovieParameters parameters);
    }
}
