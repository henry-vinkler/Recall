using System.ComponentModel.DataAnnotations;

namespace RecallApi.Dtos;

public class AddUserToGroupRequest
{
    [Required]
    public Guid UserId { get; set; }
}
