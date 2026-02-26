using System;
using System.Collections.Generic;

namespace Claims.Application.Exceptions
{
    public sealed class ValidationException : Exception
    {
        public IDictionary<string, string[]> Errors { get; }

        public ValidationException(IDictionary<string, string[]> errors, string message = "Validation failed.")
            : base(message)
        {
            Errors = errors ?? new Dictionary<string, string[]>();
        }

        public static ValidationException Single(string key, string message)
        {
            return new ValidationException(new Dictionary<string, string[]>
            {
                { key, new[] { message } }
            });
        }
    }
}