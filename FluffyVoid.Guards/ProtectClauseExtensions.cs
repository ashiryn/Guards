using FluffyVoid.Logging;

// ReSharper disable MemberCanBePrivate.Global

namespace FluffyVoid.Guards
{
    /// <summary>
    ///     Extension methods for use with the Protect system
    /// </summary>
    public static class ProtectClauseExtensions
    {
        /// <summary>
        ///     Const string for the guard category
        /// </summary>
        private const string GuardCategory = "Guard";
        /// <summary>
        ///     Checks if the passed in value is the default value
        /// </summary>
        /// <param name="guardClause">Reference to the guard clause calling this function</param>
        /// <param name="input">The value to check against null</param>
        /// <param name="parameterName">The name of the parameter</param>
        /// <param name="message">Custom message to use if the value is null</param>
        /// <typeparam name="T">The type of value</typeparam>
        /// <returns>True if the value was valid, otherwise false</returns>
        public static bool Default<T>(this Protected guardClause,
                                      T              input,
                                      string         parameterName,
                                      string?        message = null)
        {
            if (EqualityComparer<T>.Default.Equals(input, default!) ||
                input == null)
            {
                LogManager
                    .LogGuard(
                        $"Required parameter {parameterName} is Empty, {message ?? "unable to proceed"}",
                        GuardCategory);

                return false;
            }

            return true;
        }

        /// <summary>
        ///     Checks if the passed in Enum is a valid value for a declared Enum
        /// </summary>
        /// <param name="guardClause">Reference to the guard clause calling this function</param>
        /// <param name="input">The Enum to check if it exists</param>
        /// <param name="parameterName">The name of the parameter</param>
        /// <param name="message">Custom message to use if the value is null</param>
        /// <typeparam name="T">The type of Enum to check</typeparam>
        /// <returns>True if the value was valid, otherwise false</returns>
        public static bool EnumOutOfRange<T>(this Protected guardClause,
                                             int            input,
                                             string         parameterName,
                                             string?        message = null)
            where T : struct, Enum
        {
            if (!Enum.IsDefined(typeof(T), input))
            {
                LogManager
                    .LogGuard(
                        $"Required parameter {parameterName} contains no definition for {input}, {message ?? "unable to proceed"}",
                        GuardCategory);

                return false;
            }

            return true;
        }
        /// <summary>
        ///     Checks if the passed in Enum is a valid value for a declared Enum
        /// </summary>
        /// <param name="guardClause">Reference to the guard clause calling this function</param>
        /// <param name="input">The Enum to check if it exists</param>
        /// <param name="parameterName">The name of the parameter</param>
        /// <param name="message">Custom message to use if the value is null</param>
        /// <typeparam name="T">The type of Enum to check</typeparam>
        /// <returns>True if the value was valid, otherwise false</returns>
        public static bool EnumOutOfRange<T>(this Protected guardClause,
                                             T              input,
                                             string         parameterName,
                                             string?        message = null)
            where T : struct, Enum
        {
            if (!Enum.IsDefined(typeof(T), input))
            {
                LogManager
                    .LogGuard(
                        $"Required parameter {parameterName} contains no definition for {input}, {message ?? "unable to proceed"}",
                        GuardCategory);

                return false;
            }

            return true;
        }

        /// <summary>
        ///     Checks if the value satisfies the passed in expression
        /// </summary>
        /// <param name="guardClause">Reference to the guard clause calling this function</param>
        /// <param name="func">The expression to validate the input</param>
        /// <param name="input">The value to check if against the expression</param>
        /// <param name="parameterName">The name of the parameter</param>
        /// <param name="message">Custom message to use if the value is null</param>
        /// <typeparam name="T">The type of the value to check</typeparam>
        /// <returns>True if the value was valid, otherwise false</returns>
        public static bool Expression<T>(this Protected guardClause,
                                         Func<T, bool>  func,
                                         T              input,
                                         string         parameterName,
                                         string?        message = null)
        {
            if (!Protected.Against.Null(input, parameterName, message))
            {
                return false;
            }

            if (!func(input))
            {
                LogManager
                    .LogGuard(
                        $"Required parameter {parameterName} did not pass Expression test, {message ?? "unable to proceed"}",
                        GuardCategory);

                return false;
            }

            return true;
        }

        /// <summary>
        ///     Checks if the passed in value is not a Negative number
        /// </summary>
        /// <param name="guardClause">Reference to the guard clause calling this function</param>
        /// <param name="input">The value to check against Negative number</param>
        /// <param name="parameterName">The name of the parameter</param>
        /// <param name="message">Custom message to use if the value is null</param>
        /// <returns>True if the value was valid, otherwise false</returns>
        public static bool Negative(this Protected guardClause,
                                    int            input,
                                    string         parameterName,
                                    string?        message = null)
        {
            return Negative<int>(guardClause, input, parameterName, message);
        }
        /// <summary>
        ///     Checks if the passed in value is not a Negative number
        /// </summary>
        /// <param name="guardClause">Reference to the guard clause calling this function</param>
        /// <param name="input">The value to check against Negative number</param>
        /// <param name="parameterName">The name of the parameter</param>
        /// <param name="message">Custom message to use if the value is null</param>
        /// <returns>True if the value was valid, otherwise false</returns>
        public static bool Negative(this Protected guardClause,
                                    long           input,
                                    string         parameterName,
                                    string?        message = null)
        {
            return Negative<long>(guardClause, input, parameterName, message);
        }
        /// <summary>
        ///     Checks if the passed in value is not a Negative number
        /// </summary>
        /// <param name="guardClause">Reference to the guard clause calling this function</param>
        /// <param name="input">The value to check against Negative number</param>
        /// <param name="parameterName">The name of the parameter</param>
        /// <param name="message">Custom message to use if the value is null</param>
        /// <returns>True if the value was valid, otherwise false</returns>
        public static bool Negative(this Protected guardClause,
                                    decimal        input,
                                    string         parameterName,
                                    string?        message = null)
        {
            return Negative<decimal>(guardClause, input, parameterName,
                                     message);
        }
        /// <summary>
        ///     Checks if the passed in value is not a Negative number
        /// </summary>
        /// <param name="guardClause">Reference to the guard clause calling this function</param>
        /// <param name="input">The value to check against Negative number</param>
        /// <param name="parameterName">The name of the parameter</param>
        /// <param name="message">Custom message to use if the value is null</param>
        /// <returns>True if the value was valid, otherwise false</returns>
        public static bool Negative(this Protected guardClause,
                                    float          input,
                                    string         parameterName,
                                    string?        message = null)
        {
            return Negative<float>(guardClause, input, parameterName, message);
        }
        /// <summary>
        ///     Checks if the passed in value is not a Negative number
        /// </summary>
        /// <param name="guardClause">Reference to the guard clause calling this function</param>
        /// <param name="input">The value to check against Negative number</param>
        /// <param name="parameterName">The name of the parameter</param>
        /// <param name="message">Custom message to use if the value is null</param>
        /// <returns>True if the value was valid, otherwise false</returns>
        public static bool Negative(this Protected guardClause,
                                    double         input,
                                    string         parameterName,
                                    string?        message = null)
        {
            return Negative<double>(guardClause, input, parameterName, message);
        }
        /// <summary>
        ///     Checks if the passed in value is not a Negative number
        /// </summary>
        /// <param name="guardClause">Reference to the guard clause calling this function</param>
        /// <param name="input">The value to check against Negative number</param>
        /// <param name="parameterName">The name of the parameter</param>
        /// <param name="message">Custom message to use if the value is null</param>
        /// <returns>True if the value was valid, otherwise false</returns>
        public static bool Negative(this Protected guardClause,
                                    TimeSpan       input,
                                    string         parameterName,
                                    string?        message = null)
        {
            return Negative<TimeSpan>(guardClause, input, parameterName,
                                      message);
        }
        /// <summary>
        ///     Checks if the passed in value is not a Negative number
        /// </summary>
        /// <param name="guardClause">Reference to the guard clause calling this function</param>
        /// <param name="input">The value to check against Negative number</param>
        /// <param name="parameterName">The name of the parameter</param>
        /// <param name="message">Custom message to use if the value is null</param>
        /// <typeparam name="T">The type of value</typeparam>
        /// <returns>True if the value was valid, otherwise false</returns>
        public static bool Negative<T>(this Protected guardClause,
                                       T              input,
                                       string         parameterName,
                                       string?        message = null)
            where T : struct, IComparable
        {
            if (input.CompareTo(default(T)) < 0)
            {
                LogManager
                    .LogGuard(
                        $"Required parameter {parameterName} cannot be Negative, {message ?? "unable to proceed"}",
                        GuardCategory);

                return false;
            }

            return true;
        }
        /// <summary>
        ///     Checks if the passed in value is not a Negative number or Zero
        /// </summary>
        /// <param name="guardClause">Reference to the guard clause calling this function</param>
        /// <param name="input">The value to check against Negative or Zero</param>
        /// <param name="parameterName">The name of the parameter</param>
        /// <param name="message">Custom message to use if the value is null</param>
        /// <returns>True if the value was valid, otherwise false</returns>
        public static bool NegativeOrZero(this Protected guardClause,
                                          int            input,
                                          string         parameterName,
                                          string?        message = null)
        {
            return NegativeOrZero<int>(guardClause, input, parameterName,
                                       message);
        }
        /// <summary>
        ///     Checks if the passed in value is not a Negative number or Zero
        /// </summary>
        /// <param name="guardClause">Reference to the guard clause calling this function</param>
        /// <param name="input">The value to check against Negative or Zero</param>
        /// <param name="parameterName">The name of the parameter</param>
        /// <param name="message">Custom message to use if the value is null</param>
        /// <returns>True if the value was valid, otherwise false</returns>
        public static bool NegativeOrZero(this Protected guardClause,
                                          long           input,
                                          string         parameterName,
                                          string?        message = null)
        {
            return NegativeOrZero<long>(guardClause, input, parameterName,
                                        message);
        }
        /// <summary>
        ///     Checks if the passed in value is not a Negative number or Zero
        /// </summary>
        /// <param name="guardClause">Reference to the guard clause calling this function</param>
        /// <param name="input">The value to check against Negative or Zero</param>
        /// <param name="parameterName">The name of the parameter</param>
        /// <param name="message">Custom message to use if the value is null</param>
        /// <returns>True if the value was valid, otherwise false</returns>
        public static bool NegativeOrZero(this Protected guardClause,
                                          decimal        input,
                                          string         parameterName,
                                          string?        message = null)
        {
            return NegativeOrZero<decimal>(guardClause, input, parameterName,
                                           message);
        }
        /// <summary>
        ///     Checks if the passed in value is not a Negative number or Zero
        /// </summary>
        /// <param name="guardClause">Reference to the guard clause calling this function</param>
        /// <param name="input">The value to check against Negative or Zero</param>
        /// <param name="parameterName">The name of the parameter</param>
        /// <param name="message">Custom message to use if the value is null</param>
        /// <returns>True if the value was valid, otherwise false</returns>
        public static bool NegativeOrZero(this Protected guardClause,
                                          float          input,
                                          string         parameterName,
                                          string?        message = null)
        {
            return NegativeOrZero<float>(guardClause, input, parameterName,
                                         message);
        }
        /// <summary>
        ///     Checks if the passed in value is not a Negative number or Zero
        /// </summary>
        /// <param name="guardClause">Reference to the guard clause calling this function</param>
        /// <param name="input">The value to check against Negative or Zero</param>
        /// <param name="parameterName">The name of the parameter</param>
        /// <param name="message">Custom message to use if the value is null</param>
        /// <returns>True if the value was valid, otherwise false</returns>
        public static bool NegativeOrZero(this Protected guardClause,
                                          double         input,
                                          string         parameterName,
                                          string?        message = null)
        {
            return NegativeOrZero<double>(guardClause, input, parameterName,
                                          message);
        }
        /// <summary>
        ///     Checks if the passed in value is not a Negative number or Zero
        /// </summary>
        /// <param name="guardClause">Reference to the guard clause calling this function</param>
        /// <param name="input">The value to check against Negative or Zero</param>
        /// <param name="parameterName">The name of the parameter</param>
        /// <param name="message">Custom message to use if the value is null</param>
        /// <returns>True if the value was valid, otherwise false</returns>
        public static bool NegativeOrZero(this Protected guardClause,
                                          TimeSpan       input,
                                          string         parameterName,
                                          string?        message = null)
        {
            return NegativeOrZero<TimeSpan>(guardClause, input, parameterName,
                                            message);
        }
        /// <summary>
        ///     Checks if the passed in value is not a Negative number or Zero
        /// </summary>
        /// <param name="guardClause">Reference to the guard clause calling this function</param>
        /// <param name="input">The value to check against Negative or Zero</param>
        /// <param name="parameterName">The name of the parameter</param>
        /// <param name="message">Custom message to use if the value is null</param>
        /// <typeparam name="T">The type of value</typeparam>
        /// <returns>True if the value was valid, otherwise false</returns>
        public static bool NegativeOrZero<T>(this Protected guardClause,
                                             T              input,
                                             string         parameterName,
                                             string?        message = null)
            where T : struct, IComparable
        {
            if (input.CompareTo(default(T)) <= 0)
            {
                LogManager
                    .LogGuard(
                        $"Required parameter {parameterName} cannot be Negative or Zero, {message ?? "unable to proceed"}",
                        GuardCategory);

                return false;
            }

            return true;
        }

        /// <summary>
        ///     Checks if the passed in input is Null
        /// </summary>
        /// <param name="guardClause">Reference to the guard clause calling this function</param>
        /// <param name="input">The value to check against null</param>
        /// <param name="parameterName">The name of the parameter</param>
        /// <param name="message">Custom message to use if the value is null</param>
        /// <typeparam name="T">The type of value that input is</typeparam>
        /// <returns>True if the value was valid, otherwise false</returns>
        public static bool Null<T>(this Protected guardClause,
                                   T              input,
                                   string         parameterName,
                                   string?        message = null)
        {
            if (input != null)
            {
                return true;
            }

            if (string.IsNullOrEmpty(message))
            {
                LogManager
                    .LogGuard(
                        $"Required parameter {parameterName} is Null, unable to proceed",
                        GuardCategory);

                return false;
            }

            LogManager
                .LogGuard(
                    $"Required parameter {parameterName} is Null, {message}",
                    GuardCategory);

            return false;
        }
        /// <summary>
        ///     Checks if the passed in string is Null or Empty
        /// </summary>
        /// <param name="guardClause">Reference to the guard clause calling this function</param>
        /// <param name="input">The value to check against Null or Empty</param>
        /// <param name="parameterName">The name of the parameter</param>
        /// <param name="message">Custom message to use if the value is null</param>
        /// <returns>True if the value was valid, otherwise false</returns>
        public static bool NullOrEmpty(this Protected guardClause,
                                       string         input,
                                       string         parameterName,
                                       string?        message = null)
        {
            if (!Protected.Against.Null(input, parameterName, message))
            {
                return false;
            }

            if (string.IsNullOrEmpty(input))
            {
                LogManager
                    .LogGuard(
                        $"Required parameter {parameterName} is Empty, {message ?? "unable to proceed"}",
                        GuardCategory);

                return false;
            }

            return true;
        }
        /// <summary>
        ///     Checks if the passed in Guid is Null or Empty
        /// </summary>
        /// <param name="guardClause">Reference to the guard clause calling this function</param>
        /// <param name="input">The value to check against Null or Empty</param>
        /// <param name="parameterName">The name of the parameter</param>
        /// <param name="message">Custom message to use if the value is null</param>
        /// <returns>True if the value was valid, otherwise false</returns>
        public static bool NullOrEmpty(this Protected guardClause,
                                       Guid           input,
                                       string         parameterName,
                                       string?        message = null)
        {
            if (!Protected.Against.Null(input, parameterName, message))
            {
                return false;
            }

            if (input == Guid.Empty)
            {
                LogManager
                    .LogGuard(
                        $"Required parameter {parameterName} is Empty, {message ?? "unable to proceed"}",
                        GuardCategory);

                return false;
            }

            return true;
        }
        /// <summary>
        ///     Checks if the passed in enumerable is Null or Empty
        /// </summary>
        /// <param name="guardClause">Reference to the guard clause calling this function</param>
        /// <param name="input">The enumerable to check against null</param>
        /// <param name="parameterName">The name of the parameter</param>
        /// <param name="message">Custom message to use if the value is null</param>
        /// <typeparam name="T">The type of value that is contained within the enumerable</typeparam>
        /// <returns>True if the value was valid, otherwise false</returns>
        public static bool NullOrEmpty<T>(this Protected guardClause,
                                          IEnumerable<T> input,
                                          string         parameterName,
                                          string?        message = null)
        {
            IEnumerable<T> enumerable = input.ToList();
            if (!Protected.Against.Null(enumerable, parameterName, message))
            {
                return false;
            }

            if (!enumerable.Any())
            {
                LogManager
                    .LogGuard(
                        $"Required parameter {parameterName} is Empty, {message ?? "unable to proceed"}",
                        GuardCategory);

                return false;
            }

            return true;
        }
        /// <summary>
        ///     Checks if the passed in string is Null or contains only Whitespace
        /// </summary>
        /// <param name="guardClause">Reference to the guard clause calling this function</param>
        /// <param name="input">The string to check against null or whitespace</param>
        /// <param name="parameterName">The name of the parameter</param>
        /// <param name="message">Custom message to use if the value is null</param>
        /// <returns>True if the value was valid, otherwise false</returns>
        public static bool NullOrWhitespace(this Protected guardClause,
                                            string         input,
                                            string         parameterName,
                                            string?        message = null)
        {
            if (!Protected.Against.NullOrEmpty(input, parameterName, message))
            {
                return false;
            }

            if (string.IsNullOrWhiteSpace(input))
            {
                LogManager
                    .LogGuard(
                        $"Required parameter {parameterName} contains only whitespace, {message ?? "unable to proceed"}",
                        GuardCategory);

                return false;
            }

            return true;
        }
        /// <summary>
        ///     Checks if the passed range is valid for the passed in enumerable
        /// </summary>
        /// <param name="guardClause">Reference to the guard clause calling this function</param>
        /// <param name="input">The enumerable to check if it contains the desired range</param>
        /// <param name="parameterName">The name of the parameter</param>
        /// <param name="rangeFrom">The starting value within the enumerable</param>
        /// <param name="rangeTo">The ending value within the enumerable</param>
        /// <param name="message">Custom message to use if the value is null</param>
        /// <returns>True if the value was valid, otherwise false</returns>
        public static bool OutOfRange<T>(this Protected guardClause,
                                         IEnumerable<T> input,
                                         string         parameterName,
                                         T              rangeFrom,
                                         T              rangeTo,
                                         string?        message = null)
            where T : IComparable, IComparable<T>
        {
            if (rangeFrom.CompareTo(rangeTo) > 0)
            {
                LogManager
                    .LogGuard(
                        $"Required parameter {parameterName} has an invalid Range, {nameof(rangeFrom)} should be less or equal than {nameof(rangeTo)}, {message ?? "unable to proceed"}",
                        GuardCategory);

                return false;
            }

            IEnumerable<T> inputList = input.ToList();
            if (inputList.Any(x => x.CompareTo(rangeFrom) < 0 ||
                                   x.CompareTo(rangeTo) > 0))
            {
                LogManager
                    .LogGuard(
                        $"Required parameter {parameterName} had Out Of Range item(s), {message ?? "unable to proceed"}",
                        GuardCategory);

                return false;
            }

            return true;
        }
        /// <summary>
        ///     Checks if the value has the desired range
        /// </summary>
        /// <param name="guardClause">Reference to the guard clause calling this function</param>
        /// <param name="input">The DateTime to check if it contains the desired range</param>
        /// <param name="parameterName">The name of the parameter</param>
        /// <param name="rangeFrom">The starting value within the enumerable</param>
        /// <param name="rangeTo">The ending value within the enumerable</param>
        /// <param name="message">Custom message to use if the value is null</param>
        /// <typeparam name="T">The type of the value to check</typeparam>
        /// <returns>True if the value was valid, otherwise false</returns>
        public static bool OutOfRange<T>(this Protected guardClause,
                                         T              input,
                                         string         parameterName,
                                         T              rangeFrom,
                                         T              rangeTo,
                                         string?        message = null)
            where T : IComparable, IComparable<T>
        {
            if (rangeFrom.CompareTo(rangeTo) > 0)
            {
                LogManager
                    .LogGuard(
                        $"Required parameter {parameterName} has an invalid Range, {nameof(rangeFrom)} should be less or equal than {nameof(rangeTo)}, {message ?? "unable to proceed"}",
                        GuardCategory);

                return false;
            }

            if (input.CompareTo(rangeFrom) < 0 || input.CompareTo(rangeTo) > 0)
            {
                LogManager
                    .LogGuard(
                        $"Required parameter {parameterName} was Out Of Range, {message ?? "unable to proceed"}",
                        GuardCategory);

                return false;
            }

            return true;
        }
        /// <summary>
        ///     Checks if the passed in DateTime is within the valid date range for SQL
        /// </summary>
        /// <param name="guardClause">Reference to the guard clause calling this function</param>
        /// <param name="input">The DateTime to check if it contains the desired range</param>
        /// <param name="parameterName">The name of the parameter</param>
        /// <param name="message">Custom message to use if the value is null</param>
        /// <returns>True if the value was valid, otherwise false</returns>
        public static bool OutOfSQLDateRange(this Protected guardClause,
                                             DateTime       input,
                                             string         parameterName,
                                             string?        message = null)
        {
            const long sqlMinDateTicks = 552877920000000000;
            const long sqlMaxDateTicks = 3155378975999970000;
            return OutOfRange(guardClause, input, parameterName,
                              new DateTime(sqlMinDateTicks),
                              new DateTime(sqlMaxDateTicks), message);
        }

        /// <summary>
        ///     Checks if the passed in value is Zero
        /// </summary>
        /// <param name="guardClause">Reference to the guard clause calling this function</param>
        /// <param name="input">The value to check against Zero</param>
        /// <param name="parameterName">The name of the parameter</param>
        /// <param name="message">Custom message to use if the value is null</param>
        /// <returns>True if the value was valid, otherwise false</returns>
        public static bool Zero(this Protected guardClause,
                                int            input,
                                string         parameterName,
                                string?        message = null)
        {
            return Zero<int>(guardClause, input, parameterName, message);
        }
        /// <summary>
        ///     Checks if the passed in value is Zero
        /// </summary>
        /// <param name="guardClause">Reference to the guard clause calling this function</param>
        /// <param name="input">The value to check against Zero</param>
        /// <param name="parameterName">The name of the parameter</param>
        /// <param name="message">Custom message to use if the value is null</param>
        /// <returns>True if the value was valid, otherwise false</returns>
        public static bool Zero(this Protected guardClause,
                                long           input,
                                string         parameterName,
                                string?        message = null)
        {
            return Zero<long>(guardClause, input, parameterName, message);
        }
        /// <summary>
        ///     Checks if the passed in value is Zero
        /// </summary>
        /// <param name="guardClause">Reference to the guard clause calling this function</param>
        /// <param name="input">The value to check against Zero</param>
        /// <param name="parameterName">The name of the parameter</param>
        /// <param name="message">Custom message to use if the value is null</param>
        /// <returns>True if the value was valid, otherwise false</returns>
        public static bool Zero(this Protected guardClause,
                                decimal        input,
                                string         parameterName,
                                string?        message = null)
        {
            return Zero<decimal>(guardClause, input, parameterName, message);
        }
        /// <summary>
        ///     Checks if the passed in value is Zero
        /// </summary>
        /// <param name="guardClause">Reference to the guard clause calling this function</param>
        /// <param name="input">The value to check against Zero</param>
        /// <param name="parameterName">The name of the parameter</param>
        /// <param name="message">Custom message to use if the value is null</param>
        /// <returns>True if the value was valid, otherwise false</returns>
        public static bool Zero(this Protected guardClause,
                                float          input,
                                string         parameterName,
                                string?        message = null)
        {
            return Zero<float>(guardClause, input, parameterName, message);
        }
        /// <summary>
        ///     Checks if the passed in value is Zero
        /// </summary>
        /// <param name="guardClause">Reference to the guard clause calling this function</param>
        /// <param name="input">The value to check against Zero</param>
        /// <param name="parameterName">The name of the parameter</param>
        /// <param name="message">Custom message to use if the value is null</param>
        /// <returns>True if the value was valid, otherwise false</returns>
        public static bool Zero(this Protected guardClause,
                                double         input,
                                string         parameterName,
                                string?        message = null)
        {
            return Zero<double>(guardClause, input, parameterName, message);
        }
        /// <summary>
        ///     Checks if the passed in value is Zero
        /// </summary>
        /// <param name="guardClause">Reference to the guard clause calling this function</param>
        /// <param name="input">The value to check against Zero</param>
        /// <param name="parameterName">The name of the parameter</param>
        /// <param name="message">Custom message to use if the value is null</param>
        /// <returns>True if the value was valid, otherwise false</returns>
        public static bool Zero(this Protected guardClause,
                                TimeSpan       input,
                                string         parameterName,
                                string?        message = null)
        {
            return Zero<TimeSpan>(guardClause, input, parameterName, message);
        }
        /// <summary>
        ///     Checks if the passed in value is Zero
        /// </summary>
        /// <param name="guardClause">Reference to the guard clause calling this function</param>
        /// <param name="input">The value to check against Zero</param>
        /// <param name="parameterName">The name of the parameter</param>
        /// <param name="message">Custom message to use if the value is null</param>
        /// <typeparam name="T">The type of value</typeparam>
        /// <returns>True if the value was valid, otherwise false</returns>
        public static bool Zero<T>(this Protected guardClause,
                                   T              input,
                                   string         parameterName,
                                   string?        message = null)
            where T : struct
        {
            if (EqualityComparer<T>.Default.Equals(input, default))
            {
                LogManager
                    .LogGuard(
                        $"Required parameter {parameterName} cannot be Zero, {message ?? "unable to proceed"}",
                        GuardCategory);

                return false;
            }

            return true;
        }
    }
}
