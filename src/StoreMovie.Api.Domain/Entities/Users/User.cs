using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;

namespace StoreMovie.Api.Domain.Entities.Users;
public class User
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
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
    public string Password { get; set; }
}
