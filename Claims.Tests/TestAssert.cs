using Claims.Application.Exceptions;
using Xunit;

namespace Claims.Tests
{
    internal static class TestAssert
    {
        public static void HasError(ValidationException ex, string key, string containsMessagePart)
        {
            Assert.True(ex.Errors.ContainsKey(key), $"Expected error key '{key}'.");

            var msg = ex.Errors[key]?.FirstOrDefault() ?? "";
            Assert.Contains(containsMessagePart, msg);
        }
    }
}