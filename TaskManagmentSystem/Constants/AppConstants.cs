namespace TaskManagmentSystem.Constants;

public static class AppConstants
{
    public const string ApiKeyHeaderName = "X-API-KEY";
    public const string DefaultApiKey = "your-secret-api-key-12345";
    
    public const int DefaultPageNumber = 1;
    public const int DefaultPageSize = 10;
    public const int MaxPageSize = 100;
    
    public const int UserNameMinLength = 2;
    public const int TaskTitleMinLength = 3;
    public const int TaskTitleMaxLength = 100;
    public const int TaskDescriptionMaxLength = 500;
}

public static class ErrorMessages
{
    public const string UserNotFound = "User not found";
    public const string TaskNotFound = "Task not found";
    public const string EmailAlreadyExists = "Email already exists";
    public const string InvalidApiKey = "Invalid API key";
    public const string ValidationFailed = "Validation failed";
}
