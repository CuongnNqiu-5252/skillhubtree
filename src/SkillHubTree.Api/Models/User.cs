namespace SkillHubTree.Api.Models;

public class User
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public required string Username { get; set; }
    public required string Email { get; set; }
    public required string PasswordHash { get; set; }
    public int TotalXp { get; set; } = 0;

    // Thuộc tính tính toán từ TotalXp (không tạo cột riêng trong DB)
    public int Level => 1 + TotalXp / 100;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public List<SkillTree> SkillTrees { get; set; } = [];
}
