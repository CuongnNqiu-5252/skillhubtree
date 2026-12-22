using SkillHubTree.Api.DTOs.SkillNode;

namespace SkillHubTree.Api.DTOs.SkillEdges;

public record SkillEdgeSumaryResponseDTO(
    Guid Id,
    Guid PrerequisiteNodeId,
    Guid TargetNodeId
);

public record SkillEdgeMutationResponseDTO
{
    public required SkillEdgeSumaryResponseDTO Edge { get; init; }
    public required SkillNodeSummaryDTO TargetNode { get; init; }
}
