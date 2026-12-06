namespace SantasToolbox;

public class UniqueFactory<T, U>
    where T : notnull
    where U : notnull
{
    private readonly Dictionary<T, U> allCreatedInstances = new();
    private readonly Func<T, U> constructingFunc;

    public UniqueFactory(Func<T, U> constructingFunc)
    {
        this.constructingFunc = constructingFunc;
    }

    public IReadOnlyList<U> AllCreatedInstances => this.allCreatedInstances.Values.ToList().AsReadOnly();

    public U GetOrCreateInstance(T identifier)
    {
        if (!this.allCreatedInstances.ContainsKey(identifier))
        {
            this.allCreatedInstances[identifier] = this.constructingFunc(identifier);
        }

        return this.allCreatedInstances[identifier];
    }

    public U GetInstanceOrThrow(T identifier)
    {
        if (!InstanceForIdentifierExists(identifier)) 
            throw new ArgumentException("Value for this identifier does not exist");

        return this.allCreatedInstances[identifier];
    }

    public U? GetInstanceOrDeafult(T identifier)
    {
        if (!InstanceForIdentifierExists(identifier))
            return default(U);

        return this.allCreatedInstances[identifier];
    }

    public bool InstanceForIdentifierExists(T identifier)
        => this.allCreatedInstances.ContainsKey(identifier);

    public void InsertSpecialInstance(T key, U value)
    {
        this.allCreatedInstances[key] = value;
    }
}
