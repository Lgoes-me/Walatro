using System;

[Serializable]
public class ItemModel
{
    public string Id { get; set; }

    public ItemModel(string id)
    {
        Id = id;
    }

    protected bool Equals(ItemModel other)
    {
        return Id == other.Id;
    }

    public override bool Equals(object obj)
    {
        if (obj is null) return false;
        if (ReferenceEquals(this, obj)) return true;
        if (obj.GetType() != GetType()) return false;
        return Equals((ItemModel)obj);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Id);
    }
}