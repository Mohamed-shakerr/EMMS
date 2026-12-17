namespace EMMS
{
    public class Result
    {
        public bool Ok { get; }

        public string Message { get; }

        protected Result(bool ok, string message)
        {
            Ok = ok;
            Message = message;
        }

        public static Result Success(string message = "")
        {
            return new Result(true, message);
        }

        public static Result Fail(string message)
        {
            return new Result(false, message);
        }
    }
    public class Result<T> : Result
    {
        public T Value { get; }

        private Result(bool ok, string message, T value) : base(ok, message)
        {
            Value = value;
        }

        public static Result<T> Success(T value)
        {
            return new Result<T>(true, string.Empty, value);
        }

        public static new Result<T> Fail(string message)
        {
            return new Result<T>(false, message, default!);
        }
    }
}
