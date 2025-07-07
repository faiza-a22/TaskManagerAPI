namespace TaskManagerAPI.Models
{
    public class ApiResponse<T>
    {
        public string Message { get; set; }
        public int Status { get; set; }
        public T? Data { get; set; }

        public ApiResponse(T data, string message = "Success", int status = 200)
        {
            Message = message;
            Status = status;
            Data = data;
        }

        public ApiResponse(string message, int status)
        {
            Message = message;
            Status = status;
            Data = default;
        }
    }
}
