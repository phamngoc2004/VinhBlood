using System;
using System.Collections.Generic;

namespace VinhBlood.Models;

public partial class TbBlog
{
    public int BlogId { get; set; }

    public string Title { get; set; } = null!;

    public string Slug { get; set; } = null!;

    public string? Summary { get; set; }

    public string Content { get; set; } = null!;

    public string? ImageUrl { get; set; }

    public int CategoryId { get; set; }

    public int? AuthorId { get; set; }

    public string Status { get; set; } = null!;

    public int ViewCount { get; set; }

    public string? SeoTitle { get; set; }

    public string? SeoDescription { get; set; }

    public string? SeoKeywords { get; set; }

    public DateTime? PublishedDate { get; set; }

    public DateTime CreatedDate { get; set; }

    public DateTime? UpdatedDate { get; set; }

    public virtual TbAccount? Author { get; set; }

    public virtual TbBlogCategory Category { get; set; } = null!;

    public virtual ICollection<TbBlogComment> TbBlogComments { get; set; } = new List<TbBlogComment>();
}
