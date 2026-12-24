"use client";

import { Handle, Position, type NodeProps } from "@xyflow/react";
import {
  CheckCircle2,
  CircleDot,
  Clock,
  Lock,
  Sparkles,
  type LucideIcon,
} from "lucide-react";
import type {
  SkillFlowNode as SkillFlowNodeType,
  SkillNodeStatus,
} from "@/features/trees/types";

interface StatusStyle {
  label: string;
  Icon: LucideIcon;
  cardClass: string;
  badgeClass: string;
  handleClass: string;
}

const STATUS_STYLE: Record<SkillNodeStatus, StatusStyle> = {
  Locked: {
    label: "Đã khóa",
    Icon: Lock,
    cardClass:
      "border-zinc-300 bg-zinc-50/90 opacity-80 dark:border-zinc-700 dark:bg-zinc-900/70",
    badgeClass:
      "bg-zinc-200/80 text-zinc-600 dark:bg-zinc-800 dark:text-zinc-400",
    handleClass: "bg-zinc-400!",
  },
  Available: {
    label: "Có thể học",
    Icon: CircleDot,
    cardClass:
      "border-sky-400 bg-white dark:border-sky-500/80 dark:bg-zinc-900",
    badgeClass:
      "bg-sky-50 text-sky-700 dark:bg-sky-950/70 dark:text-sky-300",
    handleClass: "bg-sky-500!",
  },
  InProgress: {
    label: "Đang học",
    Icon: Clock,
    cardClass:
      "border-amber-400 bg-white dark:border-amber-500/80 dark:bg-zinc-900",
    badgeClass:
      "bg-amber-50 text-amber-700 dark:bg-amber-950/70 dark:text-amber-300",
    handleClass: "bg-amber-500!",
  },
  Completed: {
    label: "Hoàn thành",
    Icon: CheckCircle2,
    cardClass:
      "border-emerald-500 bg-emerald-50/40 dark:border-emerald-500/80 dark:bg-emerald-950/30",
    badgeClass:
      "bg-emerald-100 text-emerald-700 dark:bg-emerald-950/80 dark:text-emerald-300",
    handleClass: "bg-emerald-500!",
  },
};

export function SkillFlowNode({
  data,
  selected,
}: NodeProps<SkillFlowNodeType>) {
  const skill = data.node;
  const { label, Icon, cardClass, badgeClass, handleClass } =
    STATUS_STYLE[skill.status];
  console.log("data:", data)
  return (
    <div
      className={`w-60 rounded-2xl border-2 p-3.5 shadow-sm transition ${cardClass} ${
        selected
          ? "ring-2 ring-emerald-500 ring-offset-2 dark:ring-offset-zinc-950"
          : "hover:shadow-md"
      }`}
    >
      {/* Chốt nhận liên kết từ kỹ năng tiên quyết */}
      <Handle
        type="target"
        position={Position.Top}
        className={`h-3! w-3! border-2! border-white! dark:border-zinc-900! ${handleClass}`}
      />

      <div className="mb-2 flex items-center justify-between gap-2">
        <span
          className={`inline-flex items-center gap-1 rounded-full px-2 py-0.5 text-[11px] font-semibold ${badgeClass}`}
        >
          <Icon className="h-3 w-3" />
          {label}
        </span>

        <span className="inline-flex items-center gap-1 rounded-full bg-zinc-100 px-2 py-0.5 text-[11px] font-semibold text-zinc-700 dark:bg-zinc-800 dark:text-zinc-300">
          <Sparkles className="h-3 w-3 text-amber-500" />+{skill.xpReward} XP
        </span>
      </div>

      <h3 className="line-clamp-2 text-sm font-bold leading-snug text-zinc-900 dark:text-zinc-50">
        {skill.title}
      </h3>

      {skill.description?.trim() && (
        <p className="mt-1 line-clamp-2 text-xs leading-relaxed text-zinc-500 dark:text-zinc-400">
          {skill.description}
        </p>
      )}

      {/* Chốt kéo liên kết sang kỹ năng mở khóa tiếp theo */}
      <Handle
        type="source"
        position={Position.Bottom}
        className={`h-3! w-3! border-2! border-white! dark:border-zinc-900! ${handleClass}`}
      />
    </div>
  );
}
