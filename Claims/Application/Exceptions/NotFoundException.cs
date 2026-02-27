namespace Claims.Application.Exceptions
{
    public sealed class NotFoundException : Exception
    {
        public NotFoundException(string entityName, string id)
            : base($"{entityName} with id '{id}' was not found.")
        {
        }
    }
}