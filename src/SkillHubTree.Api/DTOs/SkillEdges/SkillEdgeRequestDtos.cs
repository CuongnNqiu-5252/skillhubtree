namespace SkillHubTree.Api.DTOs.SkillEdges;

public record CreateSkillEdgeRequestDTO(
    Guid PrerequisiteNodeId,
    Guid TargetNodeId
);
