using System;
using System.Collections.Generic;

namespace VinhBlood.Models;

public partial class TbBlogComment
{
    public int CommentId { get; set; }

    public int BlogId { get; set; }

    public int? AccountId { get; set; }

    public string Name { get; set; } = null!;

    public string? Email { get; set; }

    public string Content { get; set; } = null!;

    public bool IsApproved { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedDate { get; set; }

    public virtual TbAccount? Account { get; set; }

    public virtual TbBlog Blog { get; set; } = null!;
}
