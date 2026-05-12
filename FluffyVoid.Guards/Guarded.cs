namespace FluffyVoid.Guards
{
    /// <summary>
    ///     Guard class that defaults to throwing exceptions if a value does not meet
    ///     expected requirements
    /// </summary>
    public class Guarded
    {
        /// <summary>
        ///     Instance reference to the class for code readability
        /// </summary>
        public static Guarded Against { get; } = new Guarded();

        /// <summary>
        ///     Hidden constructor to ensure no other class tries to instantiate this class
        /// </summary>
        private Guarded() { }
    }
}
