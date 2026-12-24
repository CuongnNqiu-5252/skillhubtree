"use client";

import { api } from "@/lib/axios";
import type {
  CreateSkillTreeRequest,
  SkillTreeDetail,
  SkillTreeSummary,
  UpdateSkillTreeRequest,
} from "./types";

export async function getMyTrees(): Promise<SkillTreeSummary[]> {
  const response = await api.get<SkillTreeSummary[]>("/trees");
  return response.data;
}

export async function getTreeById(treeId: string): Promise<SkillTreeDetail> {
  const response = await api.get<SkillTreeDetail>(`/trees/${treeId}`);
  return response.data;
}

export async function createTree(
  payload: CreateSkillTreeRequest
): Promise<SkillTreeSummary> {
  const response = await api.post<SkillTreeSummary>("/trees", payload);
  return response.data;
}

export async function updateTree(
  treeId: string,
  payload: UpdateSkillTreeRequest
): Promise<SkillTreeSummary> {
  const response = await api.put<SkillTreeSummary>(`/trees/${treeId}`, payload);
  return response.data;
}

export async function deleteTree(treeId: string): Promise<void> {
  await api.delete(`/trees/${treeId}`);
}
