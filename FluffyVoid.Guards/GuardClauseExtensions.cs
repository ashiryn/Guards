using System.ComponentModel;

// ReSharper disable MemberCanBePrivate.Global

namespace FluffyVoid.Guards
{
    /// <summary>
    ///     Extension methods for use with the Guard system
    /// </summary>
    public static class GuardClauseExtensions
    {
        /// <summary>
        ///     Checks if the passed in value is the default value
        /// </summary>
        /// <param name="guardedClause">Reference to the guard clause calling this function</param>
        /// <param name="input">The value to check against null</param>
        /// <param name="parameterName">The name of the parameter</param>
        /// <param name="message">Custom message to use if the value is null</param>
        /// <typeparam name="T">The type of value</typeparam>
        /// <returns>The value if it was valid</returns>
        /// <exception cref="ArgumentException">
        ///     Exception containing the name of the
        ///     parameter with the custom message if valid
        /// </exception>
        public static T Default<T>(this Guarded guardedClause,
                                   T            input,
                                   string       parameterName,
                                   string?      message = null)
        {
            if (EqualityComparer<T>.Default.Equals(input, default!) ||
                input == null)
            {
                throw new
                    ArgumentException(message ??
                                      $"Required parameter {parameterName} was Default value for type {typeof(T).Name}.",
                                      parameterName);
            }

            return input;
        }

        /// <summary>
        ///     Checks if the passed in int is a valid value for a declared Enum
        /// </summary>
        /// <param name="guardedClause">Reference to the guard clause calling this function</param>
        /// <param name="input">The Enum to check if it exists</param>
        /// <param name="parameterName">The name of the parameter</param>
        /// <param name="message">Custom message to use if the value is null</param>
        /// <typeparam name="T">The type of Enum to check</typeparam>
        /// <returns>The value if it was not Zero</returns>
        /// <exception cref="InvalidEnumArgumentException">
        ///     Exception containing information
        ///     about the invalid Enum check
        /// </exception>
        public static int EnumOutOfRange<T>(this Guarded guardedClause,
                                            int          input,
                                            string       parameterName,
                                            string?      message = null)
            where T : struct, Enum
        {
            if (!Enum.IsDefined(typeof(T), input))
            {
                if (string.IsNullOrEmpty(message))
                {
                    throw new InvalidEnumArgumentException(parameterName, input,
                        typeof(T));
                }

                throw new InvalidEnumArgumentException(message);
            }

            return input;
        }
        /// <summary>
        ///     Checks if the passed in Enum is a valid value for a declared Enum
        /// </summary>
        /// <param name="guardedClause">Reference to the guard clause calling this function</param>
        /// <param name="input">The Enum to check if it exists</param>
        /// <param name="parameterName">The name of the parameter</param>
        /// <param name="message">Custom message to use if the value is null</param>
        /// <typeparam name="T">The type of Enum to check</typeparam>
        /// <returns>The value if it was not Zero</returns>
        /// <exception cref="InvalidEnumArgumentException">
        ///     Exception containing information
        ///     about the invalid Enum check
        /// </exception>
        public static T EnumOutOfRange<T>(this Guarded guardedClause,
                                          T            input,
                                          string       parameterName,
                                          string?      message = null)
            where T : struct, Enum
        {
            if (!Enum.IsDefined(typeof(T), input))
            {
                if (string.IsNullOrEmpty(message))
                {
                    throw new InvalidEnumArgumentException(parameterName,
                        Convert.ToInt32(input), typeof(T));
                }

                throw new InvalidEnumArgumentException(message);
            }

            return input;
        }
        /// <summary>
        ///     Checks if the value satisfies the passed in expression
        /// </summary>
        /// <param name="guardedClause">Reference to the guard clause calling this function</param>
        /// <param name="func">The expression to validate the input</param>
        /// <param name="input">The value to check if against the expression</param>
        /// <param name="parameterName">The name of the parameter</param>
        /// <param name="message">Custom message to use if the value is null</param>
        /// <typeparam name="T">The type of the value to check</typeparam>
        /// <returns>The value if it satisfies the expression</returns>
        /// <exception cref="ArgumentException">
        ///     Exception containing the name of the
        ///     parameter with the custom message if valid
        /// </exception>
        public static T Expression<T>(this Guarded  guardedClause,
                                      Func<T, bool> func,
                                      T             input,
                                      string        parameterName,
                                      string?       message = null)
        {
            guardedClause.Null(input, parameterName, message);
            if (!func(input))
            {
                throw new
                    ArgumentException(message ??
                                      $"Required parameter {parameterName} did not pass Expression test",
                                      parameterName);
            }

            return input;
        }

        /// <summary>
        ///     Checks if the passed in value is not a Negative number
        /// </summary>
        /// <param name="guardedClause">Reference to the guard clause calling this function</param>
        /// <param name="input">The value to check against Negative number</param>
        /// <param name="parameterName">The name of the parameter</param>
        /// <param name="message">Custom message to use if the value is null</param>
        /// <returns>The value if it was not Negative</returns>
        public static int Negative(this Guarded guardedClause,
                                   int          input,
                                   string       parameterName,
                                   string?      message = null)
        {
            return Negative<int>(guardedClause, input, parameterName, message);
        }
        /// <summary>
        ///     Checks if the passed in value is not a Negative number
        /// </summary>
        /// <param name="guardedClause">Reference to the guard clause calling this function</param>
        /// <param name="input">The value to check against Negative number</param>
        /// <param name="parameterName">The name of the parameter</param>
        /// <param name="message">Custom message to use if the value is null</param>
        /// <returns>The value if it was not Negative</returns>
        public static long Negative(this Guarded guardedClause,
                                    long         input,
                                    string       parameterName,
                                    string?      message = null)
        {
            return Negative<long>(guardedClause, input, parameterName, message);
        }
        /// <summary>
        ///     Checks if the passed in value is not a Negative number
        /// </summary>
        /// <param name="guardedClause">Reference to the guard clause calling this function</param>
        /// <param name="input">The value to check against Negative number</param>
        /// <param name="parameterName">The name of the parameter</param>
        /// <param name="message">Custom message to use if the value is null</param>
        /// <returns>The value if it was not Negative</returns>
        public static decimal Negative(this Guarded guardedClause,
                                       decimal      input,
                                       string       parameterName,
                                       string?      message = null)
        {
            return Negative<decimal>(guardedClause, input, parameterName,
                                     message);
        }
        /// <summary>
        ///     Checks if the passed in value is not a Negative number
        /// </summary>
        /// <param name="guardedClause">Reference to the guard clause calling this function</param>
        /// <param name="input">The value to check against Negative number</param>
        /// <param name="parameterName">The name of the parameter</param>
        /// <param name="message">Custom message to use if the value is null</param>
        /// <returns>The value if it was not Negative</returns>
        public static float Negative(this Guarded guardedClause,
                                     float        input,
                                     string       parameterName,
                                     string?      message = null)
        {
            return Negative<float>(guardedClause, input, parameterName,
                                   message);
        }
        /// <summary>
        ///     Checks if the passed in value is not a Negative number
        /// </summary>
        /// <param name="guardedClause">Reference to the guard clause calling this function</param>
        /// <param name="input">The value to check against Negative number</param>
        /// <param name="parameterName">The name of the parameter</param>
        /// <param name="message">Custom message to use if the value is null</param>
        /// <returns>The value if it was not Negative</returns>
        public static double Negative(this Guarded guardedClause,
                                      double       input,
                                      string       parameterName,
                                      string?      message = null)
        {
            return Negative<double>(guardedClause, input, parameterName,
                                    message);
        }
        /// <summary>
        ///     Checks if the passed in value is not a Negative number
        /// </summary>
        /// <param name="guardedClause">Reference to the guard clause calling this function</param>
        /// <param name="input">The value to check against Negative number</param>
        /// <param name="parameterName">The name of the parameter</param>
        /// <param name="message">Custom message to use if the value is null</param>
        /// <returns>The value if it was not Negative</returns>
        public static TimeSpan Negative(this Guarded guardedClause,
                                        TimeSpan     input,
                                        string       parameterName,
                                        string?      message = null)
        {
            return Negative<TimeSpan>(guardedClause, input, parameterName,
                                      message);
        }
        /// <summary>
        ///     Checks if the passed in value is not a Negative number
        /// </summary>
        /// <param name="guardedClause">Reference to the guard clause calling this function</param>
        /// <param name="input">The value to check against Negative number</param>
        /// <param name="parameterName">The name of the parameter</param>
        /// <param name="message">Custom message to use if the value is null</param>
        /// <typeparam name="T">The type of value</typeparam>
        /// <returns>The value if it was not Zero</returns>
        /// <exception cref="ArgumentException">
        ///     Exception containing the name of the
        ///     parameter with the custom message if valid
        /// </exception>
        public static T Negative<T>(this Guarded guardedClause,
                                    T            input,
                                    string       parameterName,
                                    string?      message = null)
            where T : struct, IComparable
        {
            if (input.CompareTo(default(T)) < 0)
            {
                throw new
                    ArgumentException(message ??
                                      $"Required parameter {parameterName} cannot be Negative.",
                                      parameterName);
            }

            return input;
        }
        /// <summary>
        ///     Checks if the passed in value is not a Negative number or Zero
        /// </summary>
        /// <param name="guardedClause">Reference to the guard clause calling this function</param>
        /// <param name="input">The value to check against Negative or Zero</param>
        /// <param name="parameterName">The name of the parameter</param>
        /// <param name="message">Custom message to use if the value is null</param>
        /// <returns>The value if it was not Negative or Zero</returns>
        public static int NegativeOrZero(this Guarded guardedClause,
                                         int          input,
                                         string       parameterName,
                                         string?      message = null)
        {
            return NegativeOrZero<int>(guardedClause, input, parameterName,
                                       message);
        }
        /// <summary>
        ///     Checks if the passed in value is not a Negative number or Zero
        /// </summary>
        /// <param name="guardedClause">Reference to the guard clause calling this function</param>
        /// <param name="input">The value to check against Negative or Zero</param>
        /// <param name="parameterName">The name of the parameter</param>
        /// <param name="message">Custom message to use if the value is null</param>
        /// <returns>The value if it was not Negative or Zero</returns>
        public static long NegativeOrZero(this Guarded guardedClause,
                                          long         input,
                                          string       parameterName,
                                          string?      message = null)
        {
            return NegativeOrZero<long>(guardedClause, input, parameterName,
                                        message);
        }
        /// <summary>
        ///     Checks if the passed in value is not a Negative number or Zero
        /// </summary>
        /// <param name="guardedClause">Reference to the guard clause calling this function</param>
        /// <param name="input">The value to check against Negative or Zero</param>
        /// <param name="parameterName">The name of the parameter</param>
        /// <param name="message">Custom message to use if the value is null</param>
        /// <returns>The value if it was not Negative or Zero</returns>
        public static decimal NegativeOrZero(this Guarded guardedClause,
                                             decimal      input,
                                             string       parameterName,
                                             string?      message = null)
        {
            return NegativeOrZero<decimal>(guardedClause, input, parameterName,
                                           message);
        }
        /// <summary>
        ///     Checks if the passed in value is not a Negative number or Zero
        /// </summary>
        /// <param name="guardedClause">Reference to the guard clause calling this function</param>
        /// <param name="input">The value to check against Negative or Zero</param>
        /// <param name="parameterName">The name of the parameter</param>
        /// <param name="message">Custom message to use if the value is null</param>
        /// <returns>The value if it was not Negative or Zero</returns>
        public static float NegativeOrZero(this Guarded guardedClause,
                                           float        input,
                                           string       parameterName,
                                           string?      message = null)
        {
            return NegativeOrZero<float>(guardedClause, input, parameterName,
                                         message);
        }
        /// <summary>
        ///     Checks if the passed in value is not a Negative number or Zero
        /// </summary>
        /// <param name="guardedClause">Reference to the guard clause calling this function</param>
        /// <param name="input">The value to check against Negative or Zero</param>
        /// <param name="parameterName">The name of the parameter</param>
        /// <param name="message">Custom message to use if the value is null</param>
        /// <returns>The value if it was not Negative or Zero</returns>
        public static double NegativeOrZero(this Guarded guardedClause,
                                            double       input,
                                            string       parameterName,
                                            string?      message = null)
        {
            return NegativeOrZero<double>(guardedClause, input, parameterName,
                                          message);
        }
        /// <summary>
        ///     Checks if the passed in value is not a Negative number or Zero
        /// </summary>
        /// <param name="guardedClause">Reference to the guard clause calling this function</param>
        /// <param name="input">The value to check against Negative or Zero</param>
        /// <param name="parameterName">The name of the parameter</param>
        /// <param name="message">Custom message to use if the value is null</param>
        /// <returns>The value if it was not Negative or Zero</returns>
        public static TimeSpan NegativeOrZero(this Guarded guardedClause,
                                              TimeSpan     input,
                                              string       parameterName,
                                              string?      message = null)
        {
            return NegativeOrZero<TimeSpan>(guardedClause, input, parameterName,
                                            message);
        }
        /// <summary>
        ///     Checks if the passed in value is not a Negative number or Zero
        /// </summary>
        /// <param name="guardedClause">Reference to the guard clause calling this function</param>
        /// <param name="input">The value to check against Negative or Zero</param>
        /// <param name="parameterName">The name of the parameter</param>
        /// <param name="message">Custom message to use if the value is null</param>
        /// <typeparam name="T">The type of value</typeparam>
        /// <returns>The value if it was not Negative or Zero</returns>
        /// <exception cref="ArgumentException">
        ///     Exception containing the name of the
        ///     parameter with the custom message if valid
        /// </exception>
        public static T NegativeOrZero<T>(this Guarded guardedClause,
                                          T            input,
                                          string       parameterName,
                                          string?      message = null)
            where T : struct, IComparable
        {
            if (input.CompareTo(default(T)) <= 0)
            {
                throw new
                    ArgumentException(message ??
                                      $"Required parameter {parameterName} cannot be Negative or Zero.",
                                      parameterName);
            }

            return input;
        }

        /// <summary>
        ///     Checks if the passed in input is Null
        /// </summary>
        /// <param name="guardedClause">Reference to the guard clause calling this function</param>
        /// <param name="input">The value to check against null</param>
        /// <param name="parameterName">The name of the parameter</param>
        /// <param name="message">Custom message to use if the value is null</param>
        /// <typeparam name="T">The type of value that input is</typeparam>
        /// <returns>The value if it was valid</returns>
        /// <exception cref="ArgumentNullException">
        ///     Exception containing the name of the
        ///     parameter with the custom message if valid
        /// </exception>
        public static T Null<T>(this Guarded guardedClause,
                                T            input,
                                string       parameterName,
                                string?      message = null)
        {
            if (input == null)
            {
                if (string.IsNullOrEmpty(message))
                {
                    throw new ArgumentNullException(parameterName);
                }

                throw new ArgumentNullException(parameterName, message);
            }

            return input;
        }
        /// <summary>
        ///     Checks if the passed in string is Null or Empty
        /// </summary>
        /// <param name="guardedClause">Reference to the guard clause calling this function</param>
        /// <param name="input">The string to check against Null or Empty</param>
        /// <param name="parameterName">The name of the parameter</param>
        /// <param name="message">Custom message to use if the value is null</param>
        /// <returns>The string if it was valid</returns>
        /// <exception cref="ArgumentException">
        ///     Exception containing the name of the
        ///     parameter with the custom message if valid
        /// </exception>
        public static string NullOrEmpty(this Guarded guardedClause,
                                         string       input,
                                         string       parameterName,
                                         string?      message = null)
        {
            Guarded.Against.Null(input, parameterName);
            if (input == string.Empty)
            {
                throw new
                    ArgumentException(message ??
                                      $"Required parameter {parameterName} was Empty.",
                                      parameterName);
            }

            return input;
        }
        /// <summary>
        ///     Checks if the passed in Guid is Null or Empty
        /// </summary>
        /// <param name="guardedClause">Reference to the guard clause calling this function</param>
        /// <param name="input">The Guid to check against null or empty</param>
        /// <param name="parameterName">The name of the parameter</param>
        /// <param name="message">Custom message to use if the value is null</param>
        /// <returns>The Guid if it was valid</returns>
        /// <exception cref="ArgumentException">
        ///     Exception containing the name of the
        ///     parameter with the custom message if valid
        /// </exception>
        public static Guid NullOrEmpty(this Guarded guardedClause,
                                       Guid         input,
                                       string       parameterName,
                                       string?      message = null)
        {
            Guarded.Against.Null(input, parameterName, message);
            if (input == Guid.Empty)
            {
                throw new
                    ArgumentException(message ??
                                      $"Required parameter {parameterName} was Empty.",
                                      parameterName);
            }

            return input;
        }
        /// <summary>
        ///     Checks if the passed in enumerable is Null or Empty
        /// </summary>
        /// <param name="guardedClause">Reference to the guard clause calling this function</param>
        /// <param name="input">The enumerable to check against null</param>
        /// <param name="parameterName">The name of the parameter</param>
        /// <param name="message">Custom message to use if the value is null</param>
        /// <typeparam name="T">The type of value that is contained within the enumerable</typeparam>
        /// <returns>The IEnumerable if it was valid</returns>
        /// <exception cref="ArgumentException">
        ///     Exception containing the name of the
        ///     parameter with the custom message if valid
        /// </exception>
        public static IEnumerable<T> NullOrEmpty<T>(this Guarded guardedClause,
                                                    IEnumerable<T> input,
                                                    string parameterName,
                                                    string? message = null)
        {
            IEnumerable<T> nullOrEmpty = input.ToList();
            Guarded.Against.Null(nullOrEmpty, parameterName, message);
            if (!nullOrEmpty.Any())
            {
                throw new
                    ArgumentException(message ??
                                      $"Required parameter {parameterName} was Empty.",
                                      parameterName);
            }

            return nullOrEmpty;
        }
        /// <summary>
        ///     Checks if the passed in string is Null or contains only Whitespace
        /// </summary>
        /// <param name="guardedClause">Reference to the guard clause calling this function</param>
        /// <param name="input">The string to check against null or whitespace</param>
        /// <param name="parameterName">The name of the parameter</param>
        /// <param name="message">Custom message to use if the value is null</param>
        /// <returns>The string if it was valid</returns>
        /// <exception cref="ArgumentException">
        ///     Exception containing the name of the
        ///     parameter with the custom message if valid
        /// </exception>
        public static string NullOrWhitespace(this Guarded guardedClause,
                                              string       input,
                                              string       parameterName,
                                              string?      message = null)
        {
            Guarded.Against.NullOrEmpty(input, parameterName, message);
            if (string.IsNullOrWhiteSpace(input))
            {
                throw new
                    ArgumentException(message ??
                                      $"Required parameter {parameterName} was Empty.",
                                      parameterName);
            }

            return input;
        }
        /// <summary>
        ///     Checks if the passed range is valid for the passed in enumerable
        /// </summary>
        /// <param name="guardedClause">Reference to the guard clause calling this function</param>
        /// <param name="input">The enumerable to check if it contains the desired range</param>
        /// <param name="parameterName">The name of the parameter</param>
        /// <param name="rangeFrom">The starting value within the enumerable</param>
        /// <param name="rangeTo">The ending value within the enumerable</param>
        /// <param name="message">Custom message to use if the value is null</param>
        /// <typeparam name="T">The type of enumerable to check</typeparam>
        /// <returns>The value if the range was valid</returns>
        /// <exception cref="ArgumentException">
        ///     Exception containing the name of the
        ///     parameter with the custom message if valid
        /// </exception>
        /// <exception cref="ArgumentOutOfRangeException">
        ///     Out of range exception containing
        ///     the name of the parameter with the custom message if valid
        /// </exception>
        public static IEnumerable<T> OutOfRange<T>(this Guarded guardedClause,
                                                   IEnumerable<T> input,
                                                   string parameterName,
                                                   T rangeFrom,
                                                   T rangeTo,
                                                   string? message = null)
            where T : IComparable, IComparable<T>
        {
            if (rangeFrom.CompareTo(rangeTo) > 0)
            {
                throw new
                    ArgumentException(message ??
                                      $"{nameof(rangeFrom)} should be less or equal than {nameof(rangeTo)}",
                                      parameterName);
            }

            IEnumerable<T> inputList = input.ToList();
            if (inputList.Any(x => x.CompareTo(rangeFrom) < 0 ||
                                   x.CompareTo(rangeTo) > 0))
            {
                if (string.IsNullOrEmpty(message))
                {
                    throw new ArgumentOutOfRangeException(parameterName,
                        message ??
                        $"Input {parameterName} had Out Of Range item(s)");
                }

                throw new ArgumentOutOfRangeException(parameterName, message);
            }

            return inputList;
        }
        /// <summary>
        ///     Checks if the value has the desired range
        /// </summary>
        /// <param name="guardedClause">Reference to the guard clause calling this function</param>
        /// <param name="input">The DateTime to check if it contains the desired range</param>
        /// <param name="parameterName">The name of the parameter</param>
        /// <param name="rangeFrom">The starting value within the enumerable</param>
        /// <param name="rangeTo">The ending value within the enumerable</param>
        /// <param name="message">Custom message to use if the value is null</param>
        /// <typeparam name="T">The type of the value to check</typeparam>
        /// <returns>The value if it contained a valid range</returns>
        /// <exception cref="ArgumentException">
        ///     Exception containing the name of the
        ///     parameter with the custom message if valid
        /// </exception>
        /// <exception cref="ArgumentOutOfRangeException">
        ///     Out of range exception containing
        ///     the name of the parameter with the custom message if valid
        /// </exception>
        public static T OutOfRange<T>(this Guarded guardedClause,
                                      T            input,
                                      string       parameterName,
                                      T            rangeFrom,
                                      T            rangeTo,
                                      string?      message = null)
            where T : IComparable, IComparable<T>
        {
            if (rangeFrom.CompareTo(rangeTo) > 0)
            {
                throw new
                    ArgumentException(message ??
                                      $"{nameof(rangeFrom)} should be less or equal than {nameof(rangeTo)}",
                                      parameterName);
            }

            if (input.CompareTo(rangeFrom) < 0 || input.CompareTo(rangeTo) > 0)
            {
                if (string.IsNullOrEmpty(message))
                {
                    throw new ArgumentOutOfRangeException(parameterName,
                        message ??
                        $"Input {parameterName} had Out Of Range item(s)");
                }

                throw new ArgumentOutOfRangeException(parameterName, message);
            }

            return input;
        }
        /// <summary>
        ///     Checks if the passed in DateTime is within the valid date range for SQL
        /// </summary>
        /// <param name="guardedClause">Reference to the guard clause calling this function</param>
        /// <param name="input">The DateTime to check if it contains the desired range</param>
        /// <param name="parameterName">The name of the parameter</param>
        /// <param name="message">Custom message to use if the value is null</param>
        /// <returns>The DateTime if it was within the SQL Date range</returns>
        public static DateTime OutOfSQLDateRange(this Guarded guardedClause,
                                                 DateTime     input,
                                                 string       parameterName,
                                                 string?      message = null)
        {
            const long sqlMinDateTicks = 552877920000000000;
            const long sqlMaxDateTicks = 3155378975999970000;
            return OutOfRange(guardedClause, input, parameterName,
                              new DateTime(sqlMinDateTicks),
                              new DateTime(sqlMaxDateTicks), message);
        }

        /// <summary>
        ///     Checks if the passed in value is Zero
        /// </summary>
        /// <param name="guardedClause">Reference to the guard clause calling this function</param>
        /// <param name="input">The value to check against Zero</param>
        /// <param name="parameterName">The name of the parameter</param>
        /// <param name="message">Custom message to use if the value is null</param>
        /// <returns>The value if it was not Zero</returns>
        public static int Zero(this Guarded guardedClause,
                               int          input,
                               string       parameterName,
                               string?      message = null)
        {
            return Zero<int>(guardedClause, input, parameterName, message);
        }
        /// <summary>
        ///     Checks if the passed in value is Zero
        /// </summary>
        /// <param name="guardedClause">Reference to the guard clause calling this function</param>
        /// <param name="input">The value to check against Zero</param>
        /// <param name="parameterName">The name of the parameter</param>
        /// <param name="message">Custom message to use if the value is null</param>
        /// <returns>The value if it was not Zero</returns>
        public static long Zero(this Guarded guardedClause,
                                long         input,
                                string       parameterName,
                                string?      message = null)
        {
            return Zero<long>(guardedClause, input, parameterName, message);
        }
        /// <summary>
        ///     Checks if the passed in value is Zero
        /// </summary>
        /// <param name="guardedClause">Reference to the guard clause calling this function</param>
        /// <param name="input">The value to check against Zero</param>
        /// <param name="parameterName">The name of the parameter</param>
        /// <param name="message">Custom message to use if the value is null</param>
        /// <returns>The value if it was not Zero</returns>
        public static decimal Zero(this Guarded guardedClause,
                                   decimal      input,
                                   string       parameterName,
                                   string?      message = null)
        {
            return Zero<decimal>(guardedClause, input, parameterName, message);
        }
        /// <summary>
        ///     Checks if the passed in value is Zero
        /// </summary>
        /// <param name="guardedClause">Reference to the guard clause calling this function</param>
        /// <param name="input">The value to check against Zero</param>
        /// <param name="parameterName">The name of the parameter</param>
        /// <param name="message">Custom message to use if the value is null</param>
        /// <returns>The value if it was not Zero</returns>
        public static float Zero(this Guarded guardedClause,
                                 float        input,
                                 string       parameterName,
                                 string?      message = null)
        {
            return Zero<float>(guardedClause, input, parameterName, message);
        }
        /// <summary>
        ///     Checks if the passed in value is Zero
        /// </summary>
        /// <param name="guardedClause">Reference to the guard clause calling this function</param>
        /// <param name="input">The value to check against Zero</param>
        /// <param name="parameterName">The name of the parameter</param>
        /// <param name="message">Custom message to use if the value is null</param>
        /// <returns>The value if it was not Zero</returns>
        public static double Zero(this Guarded guardedClause,
                                  double       input,
                                  string       parameterName,
                                  string?      message = null)
        {
            return Zero<double>(guardedClause, input, parameterName, message);
        }
        /// <summary>
        ///     Checks if the passed in value is Zero
        /// </summary>
        /// <param name="guardedClause">Reference to the guard clause calling this function</param>
        /// <param name="input">The value to check against Zero</param>
        /// <param name="parameterName">The name of the parameter</param>
        /// <param name="message">Custom message to use if the value is null</param>
        /// <returns>The value if it was not Zero</returns>
        public static TimeSpan Zero(this Guarded guardedClause,
                                    TimeSpan     input,
                                    string       parameterName,
                                    string?      message = null)
        {
            return Zero<TimeSpan>(guardedClause, input, parameterName, message);
        }
        /// <summary>
        ///     Checks if the passed in value is Zero
        /// </summary>
        /// <param name="guardedClause">Reference to the guard clause calling this function</param>
        /// <param name="input">The value to check against Zero</param>
        /// <param name="parameterName">The name of the parameter</param>
        /// <param name="message">Custom message to use if the value is null</param>
        /// <typeparam name="T">The type of value</typeparam>
        /// <returns>The value if it was not Zero</returns>
        /// <exception cref="ArgumentException">
        ///     Exception containing the name of the
        ///     parameter with the custom message if valid
        /// </exception>
        public static T Zero<T>(this Guarded guardedClause,
                                T            input,
                                string       parameterName,
                                string?      message = null)
            where T : struct
        {
            if (EqualityComparer<T>.Default.Equals(input, default))
            {
                throw new
                    ArgumentException(message ??
                                      $"Required parameter {parameterName} cannot be Zero.",
                                      parameterName);
            }

            return input;
        }
    }
}
