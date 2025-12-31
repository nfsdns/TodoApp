using TodoApp.Server.Api.Models.Identity;
using CommunityToolkit.Datasync.Server.EntityFrameworkCore;

namespace TodoApp.Server.Api.Models.Todo;

public partial class TodoItem
    : BaseEntityTableData
{

    [Required]
    public string? Title { get; set; }
    public bool IsDone { get; set; }

    [ForeignKey(nameof(UserId))]
    public User? User { get; set; }
    public Guid UserId { get; set; }
}
