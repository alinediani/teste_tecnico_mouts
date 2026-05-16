namespace Ambev.DeveloperEvaluation.Common.Exceptions;

public class NotFoundException : Exception
{
    public NotFoundException(string resource, object key)
        : base($"{resource} com identificador '{key}' não encontrado.") { }
}
