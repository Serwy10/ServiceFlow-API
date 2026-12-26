using System;
using System.Collections.Generic;

namespace ServiceFlow.Infrastructure.Entities;

public partial class RefreshToken
{
    public long RefreshTokenId { get; set; }

    public int UserId { get; set; }

    public byte[] TokenHash { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public DateTime ExpiresAt { get; set; }

    public DateTime? RevokedAt { get; set; }

    public virtual User User { get; set; } = null!;
}
