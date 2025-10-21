using StoreMovie.Api.Application.Common.Mappings;
using StoreMovie.Api.Domain.Entities.Configuration;
using StoreMovie.Api.Domain.Entities.Users;

namespace StoreMovie.Api.Application.Common.EntitiesDto.UsersDto;
public class UserDto : IMapFrom<User>
{
    public Guid Id { get; private set; }
    public int Code { get; private set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string UserName { get; set; }
    public bool Enabled { get; set; }
    public string Email { get; set; }
    public bool Administrator { get; set; }
    public bool Superuser { get; set; }
    public bool Blocked { get; set; }
    public int RoleId { get; set; }
    public DateTime LastActivity { get; set; }
}
