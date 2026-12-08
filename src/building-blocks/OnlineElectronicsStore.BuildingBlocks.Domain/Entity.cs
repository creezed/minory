namespace OnlineElectronicsStore.BuildingBlocks.Domain;

/// <summary>Базовая сущность с идентификатором-значением. Равенство — по типу и идентификатору.</summary>
public abstract class Entity<TId>(TId id)
    where TId : struct
{
    public TId Id { get; protected set; } = id;

    public override bool Equals(object? obj)
        => obj is Entity<TId> other
           && GetType() == other.GetType()
           && EqualityComparer<TId>.Default.Equals(Id, other.Id);

    public override int GetHashCode() => HashCode.Combine(GetType(), Id);
}
