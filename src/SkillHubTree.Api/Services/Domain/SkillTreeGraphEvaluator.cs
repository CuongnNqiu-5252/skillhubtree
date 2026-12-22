using SkillHubTree.Api.Models;

namespace SkillHubTree.Api.Services.Domain;

public static class SkillTreeGraphEvaluator
{
    public static bool WouldCreateCycle(
        IEnumerable<SkillEdge> existingEdges,
        Guid prerequisiteId,
        Guid targetId)
    {
        if (prerequisiteId == targetId)
        {
            return true;
        }

        var adjacency = new Dictionary<Guid, List<Guid>>();
        foreach (var edge in existingEdges)
        {
            if (!adjacency.TryGetValue(edge.PrerequisiteNodeId, out var targets))
            {
                targets = [];
                adjacency[edge.PrerequisiteNodeId] = targets;
            }
            targets.Add(edge.TargetNodeId);
        }

        var queue = new Queue<Guid>();
        var visited = new HashSet<Guid> { targetId };
        queue.Enqueue(targetId);

        while (queue.Count > 0)
        {
            var current = queue.Dequeue();

            if (!adjacency.TryGetValue(current, out var nextNodes))
            {
                continue;
            }

            foreach (var next in nextNodes)
            {
                if (next == prerequisiteId)
                {
                    return true;
                }

                if (visited.Add(next))
                {
                    queue.Enqueue(next);
                }
            }
        }

        return false;
    }
    public static bool AreAllPrerequisitesCompleted(
        Guid nodeId,
        IReadOnlyDictionary<Guid, SkillNode> nodesById,
        IEnumerable<SkillEdge> edges)
    {
        foreach (var edge in edges)
        {
            if (edge.TargetNodeId != nodeId)
            {
                continue;
            }

            if (!nodesById.TryGetValue(edge.PrerequisiteNodeId, out var prereq) ||
                prereq.Status != SkillNodeStatus.Completed)
            {
                return false;
            }
        }

        return true;
    }

    public static (List<SkillNode> DirectMissing, List<SkillNode> AllMissing, List<SkillNode> Actionable)
        GetMissingBlockers(
            Guid targetNodeId,
            IReadOnlyDictionary<Guid, SkillNode> nodesById,
            IEnumerable<SkillEdge> edges)
    {
        var reverseAdjacency = new Dictionary<Guid, List<Guid>>();
        foreach (var edge in edges)
        {
            if (!reverseAdjacency.TryGetValue(edge.TargetNodeId, out var prereqs))
            {
                prereqs = [];
                reverseAdjacency[edge.TargetNodeId] = prereqs;
            }
            prereqs.Add(edge.PrerequisiteNodeId);
        }

        var directMissing = new List<SkillNode>();
        var allMissing = new List<SkillNode>();
        var visited = new HashSet<Guid> { targetNodeId };
        var queue = new Queue<Guid>();

        if (reverseAdjacency.TryGetValue(targetNodeId, out var directPrereqIds))
        {
            foreach (var prereqId in directPrereqIds)
            {
                if (!nodesById.TryGetValue(prereqId, out var prereq) ||
                    prereq.Status == SkillNodeStatus.Completed)
                {
                    continue;
                }

                if (visited.Add(prereqId))
                {
                    directMissing.Add(prereq);
                    allMissing.Add(prereq);
                    queue.Enqueue(prereqId);
                }
            }
        }

        while (queue.Count > 0)
        {
            var currentId = queue.Dequeue();

            if (!reverseAdjacency.TryGetValue(currentId, out var parentIds))
            {
                continue;
            }

            foreach (var parentId in parentIds)
            {
                if (!nodesById.TryGetValue(parentId, out var parent) ||
                    parent.Status == SkillNodeStatus.Completed)
                {
                    continue;
                }

                if (visited.Add(parentId))
                {
                    allMissing.Add(parent);
                    queue.Enqueue(parentId);
                }
            }
        }

        var actionable = allMissing
            .Where(n => n.Status is SkillNodeStatus.Available or SkillNodeStatus.InProgress)
            .ToList();

        return (directMissing, allMissing, actionable);
    }
}