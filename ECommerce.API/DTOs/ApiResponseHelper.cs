namespace ECommerce.API.DTOs;

public static class ApiResponseHelper
{
    public static ApiResponse<T> Success<T>(
        T? data, string message = "Request successful")
    {
        return new ApiResponse<T>(true, message, data);
    }

    public static ApiResponse<T> Failure<T>(string message)
    {
        return new ApiResponse<T>(false, message);
    }
}