using WebAppAPI.Models.Domain;

namespace WebAppAPI.Repository.Enum;

public enum ResponseStatus
{
    NotFound,
    InUse,
    Success,
    Exist
}

public class ResponseResult
{
    public ResponseStatus Status { get; init; }
    public Region? Region { get; init; }

    public static ResponseResult NotFound() => new() { Status = ResponseStatus.NotFound };
    public static ResponseResult InUse() => new() { Status = ResponseStatus.InUse };
    public static ResponseResult Exist(Region region) => new() { Status = ResponseStatus.Exist, Region = region };
    public static ResponseResult Success(Region region) => new() { Status = ResponseStatus.Success, Region = region };
}