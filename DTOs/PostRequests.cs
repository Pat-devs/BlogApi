public class CreatePostRequest
{
    public int UserId {get; set;} 
    public string Title {get; set;} 
    public string Body {get; set;} 
}

public class UpdatePostRequest
{
    public int UserId {get; set;} 
    public string Title {get; set;} 
    public string Body {get; set;} 
}

public class PatchPostRequest
{
    public string? Title {get; set;} 
}