namespace QFramework.Main
{
    public class NetworkResponse<T>
    {
        public bool Success { get; set; }
        public T Data { get; set; }
        public string Error { get; set; }
        public int StatusCode { get; set; }

        public static NetworkResponse<T> Ok(T data, int code = 200) =>
            new() { Success = true, Data = data, StatusCode = code };

        public static NetworkResponse<T> Fail(string error, int code = 0) =>
            new() { Success = false, Error = error, StatusCode = code };
    }
}
