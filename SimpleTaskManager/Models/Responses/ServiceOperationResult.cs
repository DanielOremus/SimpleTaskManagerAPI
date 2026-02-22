namespace SimpleTaskManager.Models.Responses
{
    public class ServiceOperationResult<TData>
    {
        public bool IsSuccess { get; }
        public TData? Data { get; }
        public string? ErrorCode { get; }

        private ServiceOperationResult(bool success, TData? data, string? errorCode)
        {
            IsSuccess = success;
            Data = data;
            ErrorCode = errorCode;
        }

        public static ServiceOperationResult<TData> Success(TData data) => new(true, data, null);
        public static ServiceOperationResult<TData> Failure(string errorCode) => new(false, default, errorCode);
    }

    public class ServiceOperationResult
    {

        public bool IsSuccess { get; }
        //public string? Message { get; }
        public string? ErrorCode { get; }

        private ServiceOperationResult(bool success, string? errorCode)
        {
            IsSuccess = success;
            ErrorCode = errorCode;
        }

        public static ServiceOperationResult Success() => new(true, null);
        public static ServiceOperationResult Failure(string errorCode) => new(false, errorCode);
    }
}
