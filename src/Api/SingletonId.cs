namespace Api;

public sealed class SingletonId
{
    public Guid Id { get; } = Guid.NewGuid();
}