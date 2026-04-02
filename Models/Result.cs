namespace Models
{
    public class Result<TValue, TStatus>
    {
        public TValue Value { get; set; }
        public string Error { get; set; }
        public bool IsSuccess { get; set; }
        public TStatus Status { get; set; }

        private Result(TValue value, string error, bool success, TStatus status)
        {
            Value = value;
            Error = error;
            IsSuccess = success;
            Status = status;
        }

        public static Result<TValue, TStatus> Success(TValue value, TStatus status) => new Result<TValue, TStatus>(value, null, true, status);
        public static Result<TValue, TStatus> Failure(string error, TStatus status) => new Result<TValue, TStatus>(default, error, false, status);
    }
}
