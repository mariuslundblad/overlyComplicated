namespace OverlyComplicated.Arcanum;

/// <summary>
/// The serpent that consumes its own tail. Provides recursion for functions
/// that, by design, are forbidden from naming themselves.
/// </summary>
public static class Ouroboros
{
    /// <summary>
    /// A function that, when shown itself, yields itself transformed.
    /// The self-reference every recursive act ultimately requires.
    /// </summary>
    public delegate Func<TArgument, TResult> SelfReferential<TArgument, TResult>(
        SelfReferential<TArgument, TResult> self);

    /// <summary>
    /// The fixed-point ritual. Given a generator that expects a "future self"
    /// to delegate to, produces a function capable of invoking that future self
    /// without ever being told its own name.
    /// </summary>
    public static Func<TArgument, TResult> Fix<TArgument, TResult>(
        Func<Func<TArgument, TResult>, Func<TArgument, TResult>> generator)
    {
        SelfReferential<TArgument, TResult> serpent = self => argument => generator(self(self))(argument);
        return serpent(serpent);
    }
}

/// <summary>
/// The absence that stands in for absence. Used wherever a rite must be
/// performed for its effect alone, yet the calculus of functions demands
/// a value be returned regardless.
/// </summary>
public readonly struct Unit
{
    public static readonly Unit Value = default;
}
