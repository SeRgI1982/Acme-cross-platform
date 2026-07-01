using System.Collections.Generic;

namespace Acme.Core.Services
{
    public interface IDialogService
    {
        Task ShowMessageAsync(string title, string content);

        Task<AddMovieInputResult?> ShowAddVideoInputAsync(
            IEnumerable<AddVideoDialogField> fields,
            string confirmButtonText = "OK",
            string cancelButtonText = "Cancel");
    }
}
