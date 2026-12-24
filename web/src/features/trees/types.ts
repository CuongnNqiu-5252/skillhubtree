import type { Edge, Node } from "@xyflow/react";

export interface UserSummary {
  id: string;
  name: string | null;
  email: string;
}

export interface SkillTreeSummary {
  id: string;
  ownerId: string;
  owner: UserSummary;
  categoryId: string | null;
  categoryName: string | null;
  title: string;
  description: string | null;
  isPublic: boolean;
  totalNodes: number;
  completedNodes: number;
  completionPercent: number;
  cloneCount: number;
  updatedAt: string;
}

export interface CreateSkillTreeRequest {
  title: string;
  description?: string | null;
  categoryId: string;
  isPublic: boolean;
}

export interface UpdateSkillTreeRequest {
  title: string;
  description?: string | null;
  categoryId: string;
  isPublic: boolean;
}

// --- Skill Nodes ---

export type SkillNodeStatus = "Locked" | "Available" | "InProgress" | "Completed";

export interface SkillNodeSummary {
  id: string;
  skillTreeId: string;
  title: string;
  description: string | null;
  status: SkillNodeStatus;
  xpReward: number;
  positionX: number;
  positionY: number;
  completedAt: string | null;
}

export interface CreateSkillNodeRequest {
  title: string;
  description?: string | null;
  positionX?: number;
  positionY?: number;
  xpReward?: number;
}

export interface UpdateSkillNodeRequest {
  title: string;
  description?: string | null;
  positionX: number;
  positionY: number;
  xpReward: number;
}

export interface UpdateSkillNodeStatusRequest {
  status: SkillNodeStatus;
}

export interface NodeStatusChangeResponse {
  node: SkillNodeSummary;
  affectedNodes: SkillNodeSummary[];
  userTotalXp: number;
  userLevel: number;
}

export interface NodeBlockersResponse {
  targetNode: SkillNodeSummary;
  isLocked: boolean;
  directMissingPrerequisites: SkillNodeSummary[];
  allMissingPrerequisites: SkillNodeSummary[];
  actionableNodes: SkillNodeSummary[];
}

// --- Skill Edges ---

export interface SkillEdgeSummary {
  id: string;
  prerequisiteNodeId: string;
  targetNodeId: string;
}

export interface CreateSkillEdgeRequest {
  prerequisiteNodeId: string;
  targetNodeId: string;
}

export interface SkillEdgeMutationResponse {
  edge: SkillEdgeSummary;
  targetNode: SkillNodeSummary;
}

// --- Skill Tree Detail ---

export interface SkillTreeDetail extends SkillTreeSummary {
  createdAt: string;
  nodes: SkillNodeSummary[];
  edges: SkillEdgeSummary[];
  forkedFromTreeId: string | null;
}

// --- React Flow (@xyflow/react) ---

export type SkillFlowNodeData = {
  node: SkillNodeSummary;
};

export type SkillFlowNode = Node<SkillFlowNodeData, "skillNode">;
export type SkillFlowEdge = Edge;
