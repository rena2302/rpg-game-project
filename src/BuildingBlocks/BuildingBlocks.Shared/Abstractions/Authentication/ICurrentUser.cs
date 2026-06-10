namespace BuildingBlocks.Shared.Abstractions.Authentication;

public interface ICurrentUser
{
    string? Id { get; }
    string? Name { get; }
    string? Email { get; }
    bool IsAuthenticated { get; }
}