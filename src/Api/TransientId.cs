namespace Api;

public sealed class TransientId
{
    public Guid Id { get; } = Guid.NewGuid();
}