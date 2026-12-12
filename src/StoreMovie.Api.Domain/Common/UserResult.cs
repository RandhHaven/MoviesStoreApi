namespace StoreMovie.Api.Domain.Common;

public class UserResult
{
    public string UserId { get; set; }
    public string Email { get; set; }
    public string UserName { get; set; }
    public IList<string> Roles { get; set; } = new List<string>();
}
