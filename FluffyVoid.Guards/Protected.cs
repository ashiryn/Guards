namespace FluffyVoid.Guards
{
    /// <summary>
    ///     Guard class that defaults to logging exceptions if a value does not meet
    ///     expected requirements
    /// </summary>
    public class Protected
    {
        /// <summary>
        ///     Instance reference to the class for code readability
        /// </summary>
        public static Protected Against { get; } = new Protected();

        /// <summary>
        ///     Hidden constructor to ensure no other class tries to instantiate this class
        /// </summary>
        private Protected() { }
    }
}
