"use client";

import { GitBranch, Loader2, Sparkles } from "lucide-react";
import { useAuth } from "@/features/auth/AuthProvider";

export default function TreesDashboardPage() {
  const { user, isLoading } = useAuth();

  if (isLoading) {
    return (
      <div className="flex min-h-[40vh] items-center justify-center gap-2 text-sm text-zinc-500">
        <Loader2 className="h-4 w-4 animate-spin" />
        Đang tải thông tin tài khoản...
      </div>
    );
  }

  return (
    <div className="space-y-6">
      <div className="flex flex-col justify-between gap-4 rounded-2xl border border-zinc-200 bg-white p-6 sm:flex-row sm:items-center dark:border-zinc-800 dark:bg-zinc-900/70">
        <div className="space-y-1">
          <h1 className="text-2xl font-bold tracking-tight text-zinc-900 dark:text-zinc-50">
            Xin chào, {user?.username ?? "bạn"}
          </h1>
          <p className="text-sm text-zinc-500 dark:text-zinc-400">
            {user?.email} — Quản lý các cây kỹ năng và theo dõi tiến độ học tập
            của bạn.
          </p>
        </div>

        {user && (
          <div className="inline-flex items-center gap-3 rounded-xl border border-emerald-200 bg-emerald-50 px-4 py-2.5 dark:border-emerald-900 dark:bg-emerald-950/50">
            <Sparkles className="h-5 w-5 text-emerald-600 dark:text-emerald-400" />
            <div>
              <div className="text-xs font-medium text-emerald-700/80 dark:text-emerald-300/80">
                Cấp độ hiện tại
              </div>
              <div className="text-sm font-bold text-emerald-800 dark:text-emerald-200">
                Level {user.level} • {user.totalXp} XP
              </div>
            </div>
          </div>
        )}
      </div>

      
    </div>
  );
}
