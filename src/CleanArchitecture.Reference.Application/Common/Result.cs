namespace CleanArchitecture.Application.Common
{
    public class Result<T>
    {
        public bool IsSuccess { get; private set; }
        public T? Data { get; private set; }
        public string? Error { get; private set; }
        public List<string> Errors { get; private set; } = new();

        private Result(bool isSuccess, T? data, string? error)
        {
            IsSuccess = isSuccess;
            Data = data;
            Error = error;
        }

        public static Result<T> Success(T data) => new(true, data, null);
        
        public static Result<T> Failure(string error) => new(false, default, error);
        
        public static Result<T> Failure(IEnumerable<string> errors)
        {
            var result = new Result<T>(false, default, errors.FirstOrDefault());
            result.Errors = errors.ToList();
            return result;
        }

        public static implicit operator Result<T>(T value) => Success(value);
    }

    public class Result
    {
        public bool IsSuccess { get; private set; }
        public string? Error { get; private set; }
        public List<string> Errors { get; private set; } = new();

        private Result(bool isSuccess, string? error)
        {
            IsSuccess = isSuccess;
            Error = error;
        }

        public static Result Success() => new(true, null);
        
        public static Result Failure(string error) => new(false, error);
        
        public static Result Failure(IEnumerable<string> errors)
        {
            var result = new Result(false, errors.FirstOrDefault());
            result.Errors = errors.ToList();
            return result;
        }
    }
}
