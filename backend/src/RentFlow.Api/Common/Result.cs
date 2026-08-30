using Microsoft.AspNetCore.Mvc;

namespace RentFlow.Api.Common;

public class Result<T>
{
    public T? Value { get; init; }
    public int StatusCode { get; init; }
    public string? ErrorCode { get; init; }
    public string? ErrorMessage { get; init; }

    public bool Succeeded => ErrorCode is null;

    public static Result<T> Ok(T value) => new() { Value = value, StatusCode = 200 };
    public static Result<T> Created(T value) => new() { Value = value, StatusCode = 201 };
    public static Result<T> NotFound(string code, string message) =>
        new() { StatusCode = 404, ErrorCode = code, ErrorMessage = message };
    public static Result<T> Conflict(string code, string message) =>
        new() { StatusCode = 409, ErrorCode = code, ErrorMessage = message };
    public static Result<T> BadRequest(string code, string message) =>
        new() { StatusCode = 400, ErrorCode = code, ErrorMessage = message };
    public static Result<T> Forbid(string code, string message) =>
        new() { StatusCode = 403, ErrorCode = code, ErrorMessage = message };
}

public static class ResultExtensions
{
    public static IActionResult ToActionResult<T>(this Result<T> result)
    {
        if (result.Succeeded)
        {
            return new OkObjectResult(new { data = result.Value });
        }

        return new ObjectResult(new { error = new { code = result.ErrorCode, message = result.ErrorMessage } })
        {
            StatusCode = result.StatusCode
        };
    }
}
