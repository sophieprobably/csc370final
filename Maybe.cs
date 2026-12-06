// Bulding Maybe class and take T as a placeholder for the type.
public class Maybe<T> where T : notnull
{
    // store a value. Note: it can't be reassigned after te object is created.
    private readonly T? storedvalue;
    //True or False if a value is present, even if the grade is 0
    public bool Hasvalue {get;}
    //creating an empty Maybe
    private Maybe()
    {
        Hasvalue = false;
    }
    //Creating a Maybe with a value
    private Maybe(T value)
    {
        //prevent Some(null) situation.
        ArgumentNullException.ThrowIfNull(value);
        storedvalue = value;
        Hasvalue = true;
    }
    //using some when a value is available
    public static Maybe<T> Some(T value)
    {
        return new Maybe<T>(value);
    }
    //using None when a value is missing.
    public static Maybe<T> None()
    {
        return new Maybe<T>();
    }
    //run the next step if we only have actual stored value
    public Maybe<Tresult> Bind<Tresult>(Func<T, Maybe<Tresult>> nextstep) 
    where Tresult : notnull
    {
        if (Hasvalue)
        {
            return nextstep(storedvalue!);
        }
        // skipping the next step method because maybe is empty 
        return Maybe<Tresult>.None();
    }
    public override string ToString()
    {
        if (Hasvalue)
        {
            return $"some({storedvalue})";
        }
        return "None";
    }

}