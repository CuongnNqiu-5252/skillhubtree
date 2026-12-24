"use client";

import "@xyflow/react/dist/style.css";
import { useCallback, useEffect, useState } from "react";
import Link from "next/link";
import {
  Background,
  Controls,
  ReactFlow,
  useEdgesState,
  useNodesState,
  type Connection,
  type OnNodeDrag,
} from "@xyflow/react";
import { AlertCircle, Loader2, Plus, X } from "lucide-react";
import { useAuth } from "@/features/auth/AuthProvider";
import { createEdge, deleteEdge, updateNode } from "@/features/nodes/api";
import NodeFormModal from "@/features/nodes/components/NodeFormModal";
import { SkillFlowNode } from "@/features/nodes/components/SkillFlowNode";
import { getApiErrorMessage } from "@/lib/axios";
import { getTreeById } from "../api";
import { toFlowEdge, toFlowNode } from "../mappers";
import type {
  SkillFlowEdge,
  SkillFlowNode as SkillFlowNodeType,
  SkillNodeSummary,
  SkillTreeDetail,
} from "../types";

const nodeTypes = {
  skillNode: SkillFlowNode,
};

export default function TreeEditor({ treeId }: { treeId: string }) {
  const { user, isLoading: isAuthLoading } = useAuth();

  const [tree, setTree] = useState<SkillTreeDetail | null>(null);
  const [nodes, setNodes, onNodesChange] = useNodesState<SkillFlowNodeType>([]);
  const [edges, setEdges, onEdgesChange] = useEdgesState<SkillFlowEdge>([]);
  const [loadingData, setLoadingData] = useState(true);
  const [loadError, setLoadError] = useState("");
  const [actionError, setActionError] = useState<string | null>(null);
  const [isAddModalOpen, setIsAddModalOpen] = useState(false);

  const syncTreeState = useCallback(
    (data: SkillTreeDetail) => {
      setTree(data);
      setNodes(data.nodes.map(toFlowNode));
      setEdges(data.edges.map(toFlowEdge));
    },
    [setNodes, setEdges]
  );

  const reloadTree = useCallback(async () => {
    const fresh = await getTreeById(treeId);
    syncTreeState(fresh);
  }, [treeId, syncTreeState]);

  useEffect(() => {
    if (isAuthLoading || !user) return;
    let cancelled = false;

    async function load() {
      try {
        const data = await getTreeById(treeId);
        if (cancelled) return;
        syncTreeState(data);
        setLoadError("");
      } catch (err) {
        if (cancelled) return;
        setLoadError(getApiErrorMessage(err, "Không thể tải cây kỹ năng."));
      } finally {
        if (!cancelled) {
          setLoadingData(false);
        }
      }
    }

    void load();
    return () => {
      cancelled = true;
    };
  }, [isAuthLoading, user, treeId, syncTreeState]);

  const handleNodeCreated = useCallback(
    async (created: SkillNodeSummary) => {
      setIsAddModalOpen(false);
      setActionError(null);
      setNodes((prev) => [...prev, toFlowNode(created)]);
      try {
        await reloadTree();
      } catch (err) {
        setActionError(
          getApiErrorMessage(err, "Không thể đồng bộ lại thông tin cây.")
        );
      }
    },
    [setNodes, reloadTree]
  );

  const handleNodeDragStop: OnNodeDrag<SkillFlowNodeType> = useCallback(
    async (_event, flowNode) => {
      const skill = flowNode.data.node;
      const nextX = Math.round(flowNode.position.x);
      const nextY = Math.round(flowNode.position.y);

      if (
        nextX === Math.round(skill.positionX) &&
        nextY === Math.round(skill.positionY)
      ) {
        return;
      }

      setActionError(null);
      try {
        const updated = await updateNode(skill.id, {
          title: skill.title,
          description: skill.description,
          xpReward: skill.xpReward,
          positionX: nextX,
          positionY: nextY,
        });
        setNodes((prev) =>
          prev.map((n) => (n.id === updated.id ? toFlowNode(updated) : n))
        );
      } catch (err) {
        setActionError(getApiErrorMessage(err, "Không thể lưu vị trí kỹ năng."));
      }
    },
    [setNodes]
  );

  const handleConnect = useCallback(
    async (connection: Connection) => {
      if (!connection.source || !connection.target) return;

      setActionError(null);
      try {
        const res = await createEdge(treeId, {
          prerequisiteNodeId: connection.source,
          targetNodeId: connection.target,
        });
        setEdges((prev) => [...prev, toFlowEdge(res.edge)]);
        setNodes((prev) =>
          prev.map((n) =>
            n.id === res.targetNode.id ? toFlowNode(res.targetNode) : n
          )
        );
      } catch (err) {
        setActionError(getApiErrorMessage(err, "Không thể tạo liên kết."));
      }
    },
    [treeId, setEdges, setNodes]
  );

  const handleEdgesDelete = useCallback(
    async (deletedEdges: SkillFlowEdge[]) => {
      if (deletedEdges.length === 0) return;

      setActionError(null);
      try {
        await Promise.all(deletedEdges.map((edge) => deleteEdge(edge.id)));
        await reloadTree();
      } catch (err) {
        setActionError(getApiErrorMessage(err, "Không thể xóa liên kết."));
        try {
          await reloadTree();
        } catch {
          // Giữ lại thông báo lỗi xóa ban đầu
        }
      }
    },
    [reloadTree]
  );

  const handleCloseModal = useCallback(() => {
    setIsAddModalOpen(false);
  }, []);

  if (isAuthLoading || loadingData) {
    return (
      <div className="flex min-h-[50vh] items-center justify-center gap-2 text-sm text-zinc-500">
        <Loader2 className="h-4 w-4 animate-spin" />
        Đang tải cây kỹ năng...
      </div>
    );
  }

  if (loadError || !tree) {
    return (
      <div className="space-y-3 rounded-2xl border border-red-200 bg-red-50 p-6 text-center dark:border-red-900/70 dark:bg-red-950/30">
        <p className="text-sm font-medium text-red-700 dark:text-red-300">
          {loadError || "Không tìm thấy cây kỹ năng."}
        </p>
        <Link
          href="/trees"
          className="text-sm font-semibold text-emerald-600 underline dark:text-emerald-400"
        >
          Quay lại danh sách cây
        </Link>
      </div>
    );
  }

  const defaultPosition = {
    x: 120 + (nodes.length % 3) * 280,
    y: 80 + Math.floor(nodes.length / 3) * 160,
  };

  return (
    <div className="space-y-4">
      <div className="flex flex-col justify-between gap-4 rounded-2xl border border-zinc-200 bg-white px-5 py-4 sm:flex-row sm:items-center dark:border-zinc-800 dark:bg-zinc-900">
        <div>
          <Link
            href="/trees"
            className="text-xs font-medium text-zinc-500 hover:text-emerald-600 dark:text-zinc-400"
          >
            ← Quay lại Cây của tôi
          </Link>
          <h1 className="text-xl font-bold text-zinc-900 dark:text-zinc-50">
            {tree.title}
          </h1>
        </div>

        <div className="flex flex-wrap items-center gap-4">
          <div className="text-sm">
            <span className="font-semibold text-emerald-600 dark:text-emerald-400">
              {tree.completionPercent}%
            </span>{" "}
            <span className="text-zinc-500 dark:text-zinc-400">
              ({tree.completedNodes}/{tree.totalNodes} kỹ năng)
            </span>
          </div>

          <button
            type="button"
            onClick={() => setIsAddModalOpen(true)}
            className="inline-flex items-center gap-1.5 rounded-xl bg-emerald-600 px-3.5 py-2 text-sm font-semibold text-white transition hover:bg-emerald-700"
          >
            <Plus className="h-4 w-4" />
            Thêm kỹ năng
          </button>
        </div>
      </div>

      {actionError && (
        <div
          role="alert"
          className="flex items-center justify-between gap-3 rounded-xl border border-red-200 bg-red-50 px-4 py-2.5 text-sm text-red-700 dark:border-red-900 dark:bg-red-950/50 dark:text-red-300"
        >
          <div className="flex items-center gap-2">
            <AlertCircle className="h-4 w-4 shrink-0" />
            <span>{actionError}</span>
          </div>
          <button
            type="button"
            onClick={() => setActionError(null)}
            aria-label="Đóng thông báo lỗi"
            className="rounded p-1 hover:bg-red-100 dark:hover:bg-red-900/50"
          >
            <X className="h-4 w-4" />
          </button>
        </div>
      )}

      <div className="h-[calc(100vh-14rem)] w-full overflow-hidden rounded-2xl border border-zinc-200 bg-white dark:border-zinc-800 dark:bg-zinc-950">
        <ReactFlow
          nodes={nodes}
          edges={edges}
          nodeTypes={nodeTypes}
          onNodesChange={onNodesChange}
          onEdgesChange={onEdgesChange}
          onNodeDragStop={handleNodeDragStop}
          onConnect={handleConnect}
          onEdgesDelete={handleEdgesDelete}
          fitView
        >
          <Background />
          <Controls />
        </ReactFlow>
      </div>

      {isAddModalOpen && (
        <NodeFormModal
          key="create-node"
          mode="create"
          treeId={treeId}
          defaultPosition={defaultPosition}
          onSaved={handleNodeCreated}
          onClose={handleCloseModal}
        />
      )}
    </div>
  );
}
