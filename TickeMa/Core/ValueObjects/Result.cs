namespace TickeMa.Core.ValueObjects
{
    public readonly struct Result<T>
    {
        public T? Value { get; }
        public string Message { get; }
        public ResultType ResultType { get; }

        private Result(T? value, string message, ResultType resultType)
        {
            if (resultType == ResultType.Success && value == null)
                throw new ArgumentException("Success result must have a value.", nameof(value));

            Value = value;
            Message = message ?? string.Empty;
            ResultType = resultType;
        }

        public static Result<T> CreateSuccess(T value, string message = "")
            => new(value, message, ResultType.Success);

        public static Result<T> CreateFailed(string message, ResultType resultType)
            => new(default, message, resultType);
    }
}
