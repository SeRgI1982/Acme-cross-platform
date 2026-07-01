using System;
using System.Threading.Tasks;
using Acme.Core.Models;

namespace Acme.Core.Services
{
    public interface IDialogService
    {
        // Abstract method to show a modal dialogue and wait for user input/result.
        Task<MovieDto?> ShowAddMovieDialogAsync(string title, Action<MovieDto> onOkCancelled);
    }
}
