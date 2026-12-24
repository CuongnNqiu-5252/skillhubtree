"use client";

import { useEffect, useMemo, useState } from "react";
import {
  AlertCircle,
  GitBranch,
  Loader2,
  Plus,
  RefreshCw,
  Search,
  Sparkles,
  Trash2,
} from "lucide-react";
import { getApiErrorMessage } from "@/lib/axios";
import { useAuth } from "@/features/auth/AuthProvider";
import { getCategories } from "@/features/categories/api";
import type { Category } from "@/features/categories/types";
import { deleteTree, getMyTrees } from "../api";
import type { SkillTreeSummary } from "../types";
import { TreeCard } from "./TreeCard";
import { TreeFormModal } from "./TreeFormModal";

type ModalState =
  | { open: false }
  | { open: true; mode: "create"; tree: null }
  | { open: true; mode: "edit"; tree: SkillTreeSummary };

export function TreesDashboard() {
  const { user, isLoading: isAuthLoading } = useAuth();

  const [trees, setTrees] = useState<SkillTreeSummary[]>([]);
  const [categories, setCategories] = useState<Category[]>([]);
  const [isLoadingData, setIsLoadingData] = useState(true);
  const [loadError, setLoadError] = useState<string | null>(null);
  const [reloadTick, setReloadTick] = useState(0);

  const [search, setSearch] = useState("");
  const [selectedCategoryId, setSelectedCategoryId] = useState<string>("all");

  const [modal, setModal] = useState<ModalState>({ open: false });
  const [deletingTree, setDeletingTree] = useState<SkillTreeSummary | null>(
    null
  );
  const [isDeleting, setIsDeleting] = useState(false);
  const [deleteError, setDeleteError] = useState<string | null>(null);

  useEffect(() => {
    if (isAuthLoading || !user) return;

    let cancelled = false;

    async function load() {
      try {
        const [treesData, categoriesData] = await Promise.all([
          getMyTrees(),
          getCategories(),
        ]);
        if (cancelled) return;
        setTrees(treesData);
        setCategories(categoriesData);
        setLoadError(null);
      } catch (err) {
        if (cancelled) return;
        setLoadError(
          getApiErrorMessage(err, "Không thể tải danh sách cây kỹ năng.")
        );
      } finally {
        if (!cancelled) {
          setIsLoadingData(false);
        }
      }
    }

    void load();
    return () => {
      cancelled = true;
    };
  }, [isAuthLoading, user, reloadTick]);

  function handleReload() {
    setIsLoadingData(true);
    setLoadError(null);
    setReloadTick((tick) => tick + 1);
  }

  const filteredTrees = useMemo(() => {
    const keyword = search.trim().toLowerCase();
    return trees.filter((tree) => {
      const matchesCategory =
        selectedCategoryId === "all" || tree.categoryId === selectedCategoryId;
      if (!matchesCategory) return false;
      if (!keyword) return true;
      return (
        tree.title.toLowerCase().includes(keyword) ||
        (tree.description?.toLowerCase().includes(keyword) ?? false) ||
        (tree.categoryName?.toLowerCase().includes(keyword) ?? false)
      );
    });
  }, [trees, search, selectedCategoryId]);

  function handleSaved(saved: SkillTreeSummary) {
    setTrees((prev) => {
      const exists = prev.some((t) => t.id === saved.id);
      const next = exists
        ? prev.map((t) => (t.id === saved.id ? saved : t))
        : [saved, ...prev];
      return next.sort(
        (a, b) =>
          new Date(b.updatedAt).getTime() - new Date(a.updatedAt).getTime()
      );
    });
    setModal({ open: false });
  }

  function handleCategoryCreated(category: Category) {
    setCategories((prev) =>
      [...prev, category].sort((a, b) => a.name.localeCompare(b.name, "vi"))
    );
  }

  async function handleConfirmDelete() {
    if (!deletingTree) return;
    setIsDeleting(true);
    setDeleteError(null);
    try {
      await deleteTree(deletingTree.id);
      setTrees((prev) => prev.filter((t) => t.id !== deletingTree.id));
      setDeletingTree(null);
    } catch (err) {
      setDeleteError(getApiErrorMessage(err, "Không thể xóa cây kỹ năng."));
    } finally {
      setIsDeleting(false);
    }
  }

  if (isAuthLoading) {
    return (
      <div className="flex min-h-[40vh] items-center justify-center gap-2 text-sm text-zinc-500">
        <Loader2 className="h-4 w-4 animate-spin" />
        Đang tải thông tin tài khoản...
      </div>
    );
  }

  return (
    <div className="space-y-6">
      {/* Header chào người dùng & hành động chính */}
      <section className="flex flex-col justify-between gap-4 rounded-2xl border border-zinc-200 bg-white p-6 sm:flex-row sm:items-center dark:border-zinc-800 dark:bg-zinc-900/70">
        <div className="space-y-1">
          <h1 className="text-2xl font-bold tracking-tight text-zinc-900 dark:text-zinc-50">
            Xin chào, {user?.username ?? "bạn"}
          </h1>
          <p className="text-sm text-zinc-500 dark:text-zinc-400">
            Quản lý các cây kỹ năng và theo dõi tiến độ học tập của bạn.
          </p>
        </div>

        <div className="flex flex-wrap items-center gap-3">
          {user && (
            <div className="inline-flex items-center gap-2.5 rounded-xl border border-emerald-200 bg-emerald-50 px-3.5 py-2 dark:border-emerald-900 dark:bg-emerald-950/50">
              <Sparkles className="h-4 w-4 text-emerald-600 dark:text-emerald-400" />
              <div className="text-xs">
                <div className="font-bold text-emerald-800 dark:text-emerald-200">
                  Level {user.level} • {user.totalXp} XP
                </div>
              </div>
            </div>
          )}

          <button
            type="button"
            onClick={() => setModal({ open: true, mode: "create", tree: null })}
            className="inline-flex items-center gap-2 rounded-xl bg-emerald-600 px-4 py-2.5 text-sm font-semibold text-white shadow-xs transition hover:bg-emerald-700"
          >
            <Plus className="h-4 w-4" />
            Tạo cây mới
          </button>
        </div>
      </section>

      {/* Thanh tìm kiếm & lọc danh mục */}
      <section className="flex flex-col gap-3 sm:flex-row sm:items-center sm:justify-between">
        <div className="relative flex-1 sm:max-w-sm">
          <Search className="pointer-events-none absolute top-1/2 left-3.5 h-4 w-4 -translate-y-1/2 text-zinc-400" />
          <input
            type="search"
            value={search}
            onChange={(e) => setSearch(e.target.value)}
            placeholder="Tìm theo tên cây hoặc mô tả..."
            className="w-full rounded-xl border border-zinc-200 bg-white py-2 pr-3.5 pl-10 text-sm text-zinc-900 outline-none transition focus:border-emerald-500 focus:ring-2 focus:ring-emerald-500/20 dark:border-zinc-800 dark:bg-zinc-900 dark:text-zinc-50"
          />
        </div>

        <div className="flex items-center gap-2">
          <select
            aria-label="Lọc theo danh mục"
            value={selectedCategoryId}
            onChange={(e) => setSelectedCategoryId(e.target.value)}
            className="rounded-xl border border-zinc-200 bg-white px-3.5 py-2 text-sm text-zinc-700 outline-none transition focus:border-emerald-500 dark:border-zinc-800 dark:bg-zinc-900 dark:text-zinc-200"
          >
            <option value="all">Tất cả danh mục ({trees.length})</option>
            {categories.map((cat) => (
              <option key={cat.id} value={cat.id}>
                {cat.name}
              </option>
            ))}
          </select>

          <button
            type="button"
            onClick={handleReload}
            disabled={isLoadingData}
            aria-label="Tải lại danh sách"
            className="inline-flex items-center justify-center rounded-xl border border-zinc-200 bg-white p-2 text-zinc-600 transition hover:bg-zinc-100 disabled:opacity-50 dark:border-zinc-800 dark:bg-zinc-900 dark:text-zinc-300 dark:hover:bg-zinc-800"
          >
            <RefreshCw
              className={`h-4 w-4 ${isLoadingData ? "animate-spin" : ""}`}
            />
          </button>
        </div>
      </section>

      {/* Nội dung danh sách cây */}
      {isLoadingData ? (
        <div className="grid gap-4 sm:grid-cols-2 lg:grid-cols-3">
          {Array.from({ length: 3 }).map((_, i) => (
            <div
              key={i}
              className="h-52 animate-pulse rounded-2xl border border-zinc-200 bg-white p-5 dark:border-zinc-800 dark:bg-zinc-900/70"
            />
          ))}
        </div>
      ) : loadError ? (
        <div className="flex flex-col items-center justify-center gap-3 rounded-2xl border border-red-200 bg-red-50/70 p-8 text-center dark:border-red-900/70 dark:bg-red-950/30">
          <AlertCircle className="h-8 w-8 text-red-500" />
          <div className="space-y-1">
            <p className="text-sm font-semibold text-red-700 dark:text-red-300">
              {loadError}
            </p>
            <p className="text-xs text-red-600/80 dark:text-red-400/80">
              Hãy đảm bảo Backend API đang chạy và thử lại.
            </p>
          </div>
          <button
            type="button"
            onClick={handleReload}
            className="rounded-lg bg-red-600 px-4 py-2 text-xs font-semibold text-white transition hover:bg-red-700"
          >
            Thử lại
          </button>
        </div>
      ) : trees.length === 0 ? (
        <div className="flex flex-col items-center justify-center gap-4 rounded-2xl border border-dashed border-zinc-300 bg-white/70 px-6 py-14 text-center dark:border-zinc-800 dark:bg-zinc-900/40">
          <div className="flex h-12 w-12 items-center justify-center rounded-2xl bg-emerald-50 text-emerald-600 dark:bg-emerald-950/60 dark:text-emerald-400">
            <GitBranch className="h-6 w-6" />
          </div>
          <div className="max-w-sm space-y-1">
            <h2 className="text-base font-semibold text-zinc-900 dark:text-zinc-50">
              Bạn chưa có cây kỹ năng nào
            </h2>
            <p className="text-sm text-zinc-500 dark:text-zinc-400">
              Hãy tạo cây đầu tiên để chia nhỏ mục tiêu học tập thành các kỹ
              năng và theo dõi tiến độ mỗi ngày.
            </p>
          </div>
          <button
            type="button"
            onClick={() => setModal({ open: true, mode: "create", tree: null })}
            className="inline-flex items-center gap-2 rounded-xl bg-emerald-600 px-4 py-2.5 text-sm font-semibold text-white transition hover:bg-emerald-700"
          >
            <Plus className="h-4 w-4" />
            Tạo cây kỹ năng đầu tiên
          </button>
        </div>
      ) : filteredTrees.length === 0 ? (
        <div className="rounded-2xl border border-zinc-200 bg-white p-10 text-center text-sm text-zinc-500 dark:border-zinc-800 dark:bg-zinc-900/50 dark:text-zinc-400">
          Không tìm thấy cây kỹ năng nào khớp với bộ lọc hiện tại.
        </div>
      ) : (
        <div className="grid gap-4 sm:grid-cols-2 lg:grid-cols-3">
          {filteredTrees.map((tree) => (
            <TreeCard
              key={tree.id}
              tree={tree}
              onEdit={(t) => setModal({ open: true, mode: "edit", tree: t })}
              onDelete={(t) => {
                setDeleteError(null);
                setDeletingTree(t);
              }}
            />
          ))}
        </div>
      )}

      {/* Modal tạo / sửa cây */}
      {modal.open && (
        <TreeFormModal
          key={modal.mode === "edit" ? modal.tree.id : "create"}
          mode={modal.mode}
          initialTree={modal.tree}
          categories={categories}
          onCategoryCreated={handleCategoryCreated}
          onSaved={handleSaved}
          onClose={() => setModal({ open: false })}
        />
      )}

      {/* Dialog xác nhận xóa cây */}
      {deletingTree && (
        <div
          className="fixed inset-0 z-50 flex items-center justify-center bg-black/50 p-4 backdrop-blur-xs"
          onClick={(e) => {
            if (e.target === e.currentTarget && !isDeleting) {
              setDeletingTree(null);
            }
          }}
        >
          <div
            role="alertdialog"
            aria-modal="true"
            aria-labelledby="delete-tree-title"
            className="w-full max-w-md rounded-2xl border border-zinc-200 bg-white p-6 shadow-xl dark:border-zinc-800 dark:bg-zinc-900"
          >
            <div className="flex items-start gap-3">
              <div className="flex h-10 w-10 shrink-0 items-center justify-center rounded-xl bg-red-50 text-red-600 dark:bg-red-950/60 dark:text-red-400">
                <Trash2 className="h-5 w-5" />
              </div>
              <div className="space-y-1">
                <h2
                  id="delete-tree-title"
                  className="text-base font-bold text-zinc-900 dark:text-zinc-50"
                >
                  Xóa cây kỹ năng?
                </h2>
                <p className="text-sm text-zinc-500 dark:text-zinc-400">
                  Bạn có chắc muốn xóa{" "}
                  <span className="font-semibold text-zinc-800 dark:text-zinc-200">
                    {deletingTree.title}
                  </span>
                  ? Toàn bộ kỹ năng, liên kết và tài liệu bên trong sẽ bị xóa
                  vĩnh viễn.
                </p>
              </div>
            </div>

            {deleteError && (
              <div className="mt-4 rounded-lg border border-red-200 bg-red-50 px-3 py-2 text-xs text-red-700 dark:border-red-900 dark:bg-red-950/60 dark:text-red-300">
                {deleteError}
              </div>
            )}

            <div className="mt-6 flex items-center justify-end gap-2">
              <button
                type="button"
                onClick={() => setDeletingTree(null)}
                disabled={isDeleting}
                className="rounded-lg border border-zinc-300 px-4 py-2 text-sm font-medium text-zinc-700 transition hover:bg-zinc-100 disabled:opacity-50 dark:border-zinc-700 dark:text-zinc-300 dark:hover:bg-zinc-800"
              >
                Hủy
              </button>
              <button
                type="button"
                onClick={() => void handleConfirmDelete()}
                disabled={isDeleting}
                className="inline-flex items-center gap-2 rounded-lg bg-red-600 px-4 py-2 text-sm font-semibold text-white transition hover:bg-red-700 disabled:opacity-60"
              >
                {isDeleting && <Loader2 className="h-4 w-4 animate-spin" />}
                Xóa vĩnh viễn
              </button>
            </div>
          </div>
        </div>
      )}
    </div>
  );
}
