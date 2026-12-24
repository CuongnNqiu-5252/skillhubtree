"use client";

import Link from "next/link";
import {
  ArrowUpRight,
  Clock,
  Folder,
  Globe,
  Lock,
  Pencil,
  Trash2,
} from "lucide-react";
import type { SkillTreeSummary } from "../types";

interface TreeCardProps {
  tree: SkillTreeSummary;
  onEdit: (tree: SkillTreeSummary) => void;
  onDelete: (tree: SkillTreeSummary) => void;
}

function formatUpdatedAt(isoDate: string): string {
  const date = new Date(isoDate);
  if (Number.isNaN(date.getTime())) return "";
  return new Intl.DateTimeFormat("vi-VN", {
    day: "2-digit",
    month: "2-digit",
    year: "numeric",
  }).format(date);
}

export function TreeCard({ tree, onEdit, onDelete }: TreeCardProps) {
  const progress = Math.min(100, Math.max(0, tree.completionPercent));

  return (
    <article className="group flex flex-col justify-between rounded-2xl border border-zinc-200 bg-white p-5 transition hover:border-emerald-300 hover:shadow-sm dark:border-zinc-800 dark:bg-zinc-900/70 dark:hover:border-emerald-800">
      <div className="space-y-3">
        <div className="flex items-start justify-between gap-2">
          <div className="flex flex-wrap items-center gap-1.5">
            {tree.categoryName && (
              <span className="inline-flex items-center gap-1 rounded-full bg-zinc-100 px-2.5 py-0.5 text-xs font-medium text-zinc-700 dark:bg-zinc-800 dark:text-zinc-300">
                <Folder className="h-3 w-3 text-zinc-400" />
                {tree.categoryName}
              </span>
            )}

            <span
              className={`inline-flex items-center gap-1 rounded-full px-2.5 py-0.5 text-xs font-medium ${
                tree.isPublic
                  ? "bg-emerald-50 text-emerald-700 dark:bg-emerald-950/60 dark:text-emerald-300"
                  : "bg-zinc-100 text-zinc-600 dark:bg-zinc-800 dark:text-zinc-400"
              }`}
            >
              {tree.isPublic ? (
                <>
                  <Globe className="h-3 w-3" />
                  Công khai
                </>
              ) : (
                <>
                  <Lock className="h-3 w-3" />
                  Riêng tư
                </>
              )}
            </span>
          </div>

          <div className="flex items-center gap-1">
            <button
              type="button"
              onClick={() => onEdit(tree)}
              aria-label={`Chỉnh sửa ${tree.title}`}
              className="rounded-lg p-1.5 text-zinc-400 transition hover:bg-zinc-100 hover:text-zinc-700 dark:hover:bg-zinc-800 dark:hover:text-zinc-200"
            >
              <Pencil className="h-4 w-4" />
            </button>
            <button
              type="button"
              onClick={() => onDelete(tree)}
              aria-label={`Xóa ${tree.title}`}
              className="rounded-lg p-1.5 text-zinc-400 transition hover:bg-red-50 hover:text-red-600 dark:hover:bg-red-950/60 dark:hover:text-red-400"
            >
              <Trash2 className="h-4 w-4" />
            </button>
          </div>
        </div>

        <div className="space-y-1">
          <Link
            href={`/trees/${tree.id}`}
            className="block text-base font-semibold text-zinc-900 transition group-hover:text-emerald-600 dark:text-zinc-50 dark:group-hover:text-emerald-400"
          >
            {tree.title}
          </Link>
          <p className="line-clamp-2 min-h-10 text-sm text-zinc-500 dark:text-zinc-400">
            {tree.description?.trim() || "Chưa có mô tả cho cây kỹ năng này."}
          </p>
        </div>
      </div>

      <div className="mt-5 space-y-3 border-t border-zinc-100 pt-4 dark:border-zinc-800">
        <div className="space-y-1.5">
          <div className="flex items-center justify-between text-xs">
            <span className="font-medium text-zinc-600 dark:text-zinc-400">
              Tiến độ ({tree.completedNodes}/{tree.totalNodes} kỹ năng)
            </span>
            <span className="font-semibold text-emerald-600 dark:text-emerald-400">
              {progress}%
            </span>
          </div>
          <div className="h-2 w-full overflow-hidden rounded-full bg-zinc-100 dark:bg-zinc-800">
            <div
              className="h-full rounded-full bg-emerald-500 transition-all"
              style={{ width: `${progress}%` }}
            />
          </div>
        </div>

        <div className="flex items-center justify-between pt-1">
          <span className="inline-flex items-center gap-1 text-xs text-zinc-400">
            <Clock className="h-3.5 w-3.5" />
            {formatUpdatedAt(tree.updatedAt)}
          </span>

          <Link
            href={`/trees/${tree.id}`}
            className="inline-flex items-center gap-1 text-xs font-semibold text-emerald-600 transition hover:text-emerald-700 dark:text-emerald-400 dark:hover:text-emerald-300"
          >
            Mở sơ đồ
            <ArrowUpRight className="h-3.5 w-3.5" />
          </Link>
        </div>
      </div>
    </article>
  );
}
