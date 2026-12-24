import { MarkerType } from "@xyflow/react";
import type {
  SkillEdgeSummary,
  SkillFlowEdge,
  SkillFlowNode,
  SkillNodeSummary,
} from "./types";

export function toFlowNode(skill: SkillNodeSummary): SkillFlowNode {
  return {
    id: skill.id,
    type: "skillNode",
    position: {
      x: skill.positionX,
      y: skill.positionY,
    },
    data: {
      node: skill,
    },
  };
}

export function toFlowEdge(edge: SkillEdgeSummary): SkillFlowEdge {
  return {
    id: edge.id,
    source: edge.prerequisiteNodeId,
    target: edge.targetNodeId,
    markerEnd: {
      type: MarkerType.ArrowClosed,
    },
  };
}
