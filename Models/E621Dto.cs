using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace View621.Models;

public class E621PostDto
{
    [JsonPropertyName("id")]
    public long Id { get; set; }

    [JsonPropertyName("created_at")]
    public DateTime CreatedAt { get; set; }

    [JsonPropertyName("files")]
    public E621PostFilesDto? Files { get; set; }

    [JsonPropertyName("stats")]
    public E621PostStatsDto? Stats { get; set; }

    [JsonPropertyName("has")]
    public E621PostHasDto? Has { get; set; }

    [JsonPropertyName("tags")]
    public E621TagsDto? Tags { get; set; }

    [JsonPropertyName("rating")]
    public string Rating { get; set; } = "s";

    [JsonPropertyName("sources")]
    public List<string>? Sources { get; set; }

    [JsonPropertyName("description")]
    public string? Description { get; set; }

    [JsonPropertyName("relationships")]
    public E621RelationshipsDto? Relationships { get; set; }

    [JsonPropertyName("pools")]
    public List<long>? Pools { get; set; }
}

public class E621VoteResponseDto
{
    [JsonPropertyName("our_score")]
    public int? OurScore { get; set; }

    [JsonPropertyName("score")]
    public int Score { get; set; }

    [JsonPropertyName("up")]
    public int Up { get; set; }

    [JsonPropertyName("down")]
    public int Down { get; set; }
}

public class E621RelationshipsDto
{
    [JsonPropertyName("parent_id")]
    public long? ParentId { get; set; }

    [JsonPropertyName("has_children")]
    public bool HasChildren { get; set; }

    [JsonPropertyName("has_active_children")]
    public bool HasActiveChildren { get; set; }

    [JsonPropertyName("children")]
    public List<long>? Children { get; set; }
}

public class E621PoolDto
{
    [JsonPropertyName("id")]
    public long Id { get; set; }

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("created_at")]
    public DateTime CreatedAt { get; set; }

    [JsonPropertyName("updated_at")]
    public DateTime UpdatedAt { get; set; }

    [JsonPropertyName("description")]
    public string Description { get; set; } = string.Empty;

    [JsonPropertyName("is_active")]
    public bool IsActive { get; set; }

    [JsonPropertyName("category")]
    public string Category { get; set; } = "series";

    [JsonPropertyName("post_count")]
    public int PostCount { get; set; }

    [JsonPropertyName("post_ids")]
    public List<long> PostIds { get; set; } = new();
}

public class E621PostFilesDto
{
    [JsonPropertyName("meta")]
    public E621PostFilesMetaDto? Meta { get; set; }

    [JsonPropertyName("original")]
    public E621PostFilesOriginalDto? Original { get; set; }

    [JsonPropertyName("preview")]
    public E621PostFilesImageDto? Preview { get; set; }

    [JsonPropertyName("sample")]
    public E621PostFilesImageDto? Sample { get; set; }
}

public class E621PostFilesMetaDto
{
    [JsonPropertyName("md5")]
    public string Md5 { get; set; } = string.Empty;

    [JsonPropertyName("ext")]
    public string Ext { get; set; } = string.Empty;

    [JsonPropertyName("size")]
    public long Size { get; set; }

    [JsonPropertyName("duration")]
    public double? Duration { get; set; }

    [JsonPropertyName("has_sample")]
    public bool HasSample { get; set; }
}

public class E621PostFilesOriginalDto
{
    [JsonPropertyName("width")]
    public int Width { get; set; }

    [JsonPropertyName("height")]
    public int Height { get; set; }

    [JsonPropertyName("url")]
    public string? Url { get; set; }
}

public class E621PostFilesImageDto
{
    [JsonPropertyName("width")]
    public int Width { get; set; }

    [JsonPropertyName("height")]
    public int Height { get; set; }

    [JsonPropertyName("jpg")]
    public string? Jpg { get; set; }

    [JsonPropertyName("webp")]
    public string? Webp { get; set; }
}

public class E621PostStatsDto
{
    [JsonPropertyName("score")]
    public E621ScoreDto? Score { get; set; }

    [JsonPropertyName("fav_count")]
    public int FavCount { get; set; }

    [JsonPropertyName("is_favorited")]
    public bool IsFavorited { get; set; }

    [JsonPropertyName("vote")]
    public int Vote { get; set; }

    [JsonPropertyName("comment_count")]
    public int CommentCount { get; set; }
}

public class E621PostHasDto
{
    [JsonPropertyName("parent")]
    public bool Parent { get; set; }

    [JsonPropertyName("children")]
    public bool Children { get; set; }

    [JsonPropertyName("active_children")]
    public bool ActiveChildren { get; set; }

    [JsonPropertyName("notes")]
    public bool Notes { get; set; }

    [JsonPropertyName("sample")]
    public bool Sample { get; set; }
}

public class E621ScoreDto
{
    [JsonPropertyName("up")]
    public int Up { get; set; }

    [JsonPropertyName("down")]
    public int Down { get; set; }

    [JsonPropertyName("total")]
    public int Total { get; set; }
}

public class E621TagsDto
{
    [JsonPropertyName("general")]
    public List<string>? General { get; set; }

    [JsonPropertyName("artist")]
    public List<string>? Artist { get; set; }

    [JsonPropertyName("copyright")]
    public List<string>? Copyright { get; set; }

    [JsonPropertyName("character")]
    public List<string>? Character { get; set; }

    [JsonPropertyName("species")]
    public List<string>? Species { get; set; }

    [JsonPropertyName("meta")]
    public List<string>? Meta { get; set; }

    [JsonPropertyName("lore")]
    public List<string>? Lore { get; set; }
}

public class E621TagAutocompleteDto
{
    [JsonPropertyName("id")]
    public long? Id { get; set; }

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("post_count")]
    public int PostCount { get; set; }

    [JsonPropertyName("category")]
    public int Category { get; set; }

    [JsonPropertyName("antecedent_name")]
    public string? AntecedentName { get; set; }
}
