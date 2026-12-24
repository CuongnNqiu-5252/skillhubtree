"use client";

import { api } from "@/lib/axios";
import type {
  CreateSkillEdgeRequest,
  CreateSkillNodeRequest,
  NodeBlockersResponse,
  NodeStatusChangeResponse,
  SkillEdgeMutationResponse,
  SkillNodeSummary,
  UpdateSkillNodeRequest,
  UpdateSkillNodeStatusRequest,
} from "../trees/types";

export async function createNode(
  treeId: string,
  payload: CreateSkillNodeRequest
): Promise<SkillNodeSummary> {
  const res = await api.post<SkillNodeSummary>(
    `/trees/${treeId}/nodes`,
    payload
  );
  return res.data;
}

export async function updateNode(
  nodeId: string,
  payload: UpdateSkillNodeRequest
): Promise<SkillNodeSummary> {
  const res = await api.put<SkillNodeSummary>(`/nodes/${nodeId}`, payload);
  return res.data;
}

export async function updateNodeStatus(
  nodeId: string,
  payload: UpdateSkillNodeStatusRequest
): Promise<NodeStatusChangeResponse> {
  const res = await api.patch<NodeStatusChangeResponse>(
    `/nodes/${nodeId}/status`,
    payload
  );
  return res.data;
}

export async function getNodeBlockers(
  nodeId: string
): Promise<NodeBlockersResponse> {
  const res = await api.get<NodeBlockersResponse>(`/nodes/${nodeId}/blockers`);
  return res.data;
}

export async function deleteNode(nodeId: string): Promise<void> {
  await api.delete(`/nodes/${nodeId}`);
}

export async function createEdge(
  treeId: string,
  payload: CreateSkillEdgeRequest
): Promise<SkillEdgeMutationResponse> {
  const res = await api.post<SkillEdgeMutationResponse>(
    `/trees/${treeId}/edges`,
    payload
  );
  return res.data;
}

export async function deleteEdge(edgeId: string): Promise<void> {
  await api.delete(`/edges/${edgeId}`);
}
