namespace SocialMediaApp.Application.Abstraction.Results.Errors
{
    public record Error(string Code, string Description, ErrorType? Type)
    {
        public int? StatusCode => (int?)Type;
        public static readonly Error None = new(string.Empty, string.Empty, null);
        public static readonly Error Unauthorized = new("Unauthorized", "You are not authorized to perform this action.", ErrorType.Unauthorized);
        public static readonly Error InternalServerError = new("InternalServerError", "An unexpected error occurred.", ErrorType.InternalServerError);

        public static Error BadRequest(string message) => new("BadRequest", message, ErrorType.BadRequest);
        public static Error NotFound(string message) => new("NotFound", message, ErrorType.NotFound);
        public static Error Conflict(string message) => new("Conflict", message, ErrorType.Conflict);
        public static Error Forbidden(string message) => new("Forbidden", message, ErrorType.Forbidden);
    }

    public enum ErrorType
    {
        BadRequest = 400,
        Unauthorized = 401,
        Forbidden = 403,
        NotFound = 404,
        Conflict = 409,
        Validation = 422,
        InternalServerError = 500,
        TooManyRequests = 429
    }
}
