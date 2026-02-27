namespace Claims.Application.Interfaces
{
    public interface IValidator<T>
    {
        Task ValidateAndThrowAsync(T model);
    }
}