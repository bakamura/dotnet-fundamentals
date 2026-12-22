namespace Api;

public sealed class ScopedId
{
    public Guid Id { get; } = Guid.NewGuid();
}