using System.Collections.Generic;

namespace Acme.Core.Services
{
    public class AddVideoDialogField
    {
        public string Name { get; set; } = string.Empty;

        public string Placeholder { get; set; } = string.Empty;

        public bool IsRequired { get; set; }
    }

    public class AddMovieInputResult
    {
        public bool Confirmed { get; set; }

        public Dictionary<string, string> Values { get; set; } = new();
    }
}
