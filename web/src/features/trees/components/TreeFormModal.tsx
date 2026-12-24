"use client";

import { useEffect, useState, type FormEvent } from "react";
import { Loader2, Plus, X } from "lucide-react";
import { getApiErrorMessage } from "@/lib/axios";
import { createCategory } from "@/features/categories/api";
import type { Category } from "@/features/categories/types";
import { createTree, updateTree } from "../api";
import type { SkillTreeSummary } from "../types";
interface TreeFormModalProps {
  mode: "create" | "edit";
  initialTree?: SkillTreeSummary | null;
  categories: Category[];
  onCategoryCreated: (category: Category) => void;
  onSaved: (tree: SkillTreeSummary) => void;
  onClose: () => void;
}
export function TreeFormModal({
  mode,
  initialTree,
  categories,
  onCategoryCreated,
  onSaved,
  onClose,
}: TreeFormModalProps) {
  const [title, setTitle] = useState(initialTree?.title ?? "");
  const [description, setDescription] = useState(
    initialTree?.description ?? ""
  );
  const [categoryId, setCategoryId] = useState(
    initialTree?.categoryId ?? categories[0]?.id ?? ""
  );
  const [isPublic, setIsPublic] = useState(initialTree?.isPublic ?? false);
  const [error, setError] = useState<string | null>(null);
  const [isSubmitting, setIsSubmitting] = useState(false);

  // Tạo nhanh danh mục ngay trong modal nếu danh sách trống hoặc chưa có mục phù hợp
  const [showNewCategory, setShowNewCategory] = useState(
    categories.length === 0
  );
  const [newCategoryName, setNewCategoryName] = useState("");
  const [isCreatingCategory, setIsCreatingCategory] = useState(false);

  useEffect(() => {
    function handleKeyDown(e: KeyboardEvent) {
      if (e.key === "Escape" && !isSubmitting) {
        onClose();
      }
    }
    window.addEventListener("keydown", handleKeyDown);
    return () => window.removeEventListener("keydown", handleKeyDown);
  }, [isSubmitting, onClose]);

  async function handleQuickCreateCategory() {
    const trimmed = newCategoryName.trim();
    if (!trimmed) return;

    setError(null);
    setIsCreatingCategory(true);
    try {
      const created = await createCategory({ name: trimmed });
      onCategoryCreated(created);
      setCategoryId(created.id);
      setNewCategoryName("");
      setShowNewCategory(false);
    } catch (err) {
      setError(getApiErrorMessage(err, "Không thể tạo danh mục mới."));
    } finally {
      setIsCreatingCategory(false);
    }
  }

  async function handleSubmit(e: FormEvent<HTMLFormElement>) {
    e.preventDefault();
    const trimmedTitle = title.trim();
    if (!trimmedTitle) {
      setError("Vui lòng nhập tiêu đề cây kỹ năng.");
      return;
    }
    if (!categoryId) {
      setError("Vui lòng chọn hoặc tạo một danh mục trước.");
      return;
    }

    setError(null);
    setIsSubmitting(true);
    try {
      const payload = {
        title: trimmedTitle,
        description: description.trim() || null,
        categoryId,
        isPublic,
      };

      const saved =
        mode === "edit" && initialTree
          ? await updateTree(initialTree.id, payload)
          : await createTree(payload);

      onSaved(saved);
    } catch (err) {
      setError(
        getApiErrorMessage(
          err,
          mode === "edit"
            ? "Không thể cập nhật cây kỹ năng."
            : "Không thể tạo cây kỹ năng mới."
        )
      );
    } finally {
      setIsSubmitting(false);
    }
  }

  return (
    <div
      className="fixed inset-0 z-50 flex items-center justify-center bg-black/50 p-4 backdrop-blur-xs"
      onClick={(e) => {
        if (e.target === e.currentTarget && !isSubmitting) onClose();
      }}
    >
      <div
        role="dialog"
        aria-modal="true"
        aria-labelledby="tree-modal-title"
        className="w-full max-w-lg rounded-2xl border border-zinc-200 bg-white p-6 shadow-xl dark:border-zinc-800 dark:bg-zinc-900"
      >
        <div className="mb-5 flex items-center justify-between">
          <div>
            <h2
              id="tree-modal-title"
              className="text-lg font-bold text-zinc-900 dark:text-zinc-50"
            >
              {mode === "edit" ? "Chỉnh sửa cây kỹ năng" : "Tạo cây kỹ năng mới"}
            </h2>
            <p className="text-xs text-zinc-500 dark:text-zinc-400">
              Đặt tên lộ trình, chọn danh mục và thiết lập quyền chia sẻ.
            </p>
          </div>
          <button
            type="button"
            onClick={onClose}
            disabled={isSubmitting}
            aria-label="Đóng hộp thoại"
            className="rounded-lg p-1.5 text-zinc-400 transition hover:bg-zinc-100 hover:text-zinc-700 disabled:opacity-50 dark:hover:bg-zinc-800 dark:hover:text-zinc-200"
          >
            <X className="h-5 w-5" />
          </button>
        </div>

        {error && (
          <div
            role="alert"
            className="mb-4 rounded-lg border border-red-200 bg-red-50 px-3.5 py-2.5 text-sm text-red-700 dark:border-red-900 dark:bg-red-950/60 dark:text-red-300"
          >
            {error}
          </div>
        )}

        <form onSubmit={handleSubmit} className="space-y-4">
          <div className="space-y-1.5">
            <label
              htmlFor="tree-title"
              className="block text-sm font-medium text-zinc-700 dark:text-zinc-300"
            >
              Tiêu đề <span className="text-red-500">*</span>
            </label>
            <input
              id="tree-title"
              type="text"
              required
              maxLength={120}
              value={title}
              onChange={(e) => setTitle(e.target.value)}
              placeholder="Ví dụ: Lộ trình Backend ASP.NET Core"
              className="w-full rounded-lg border border-zinc-300 bg-white px-3.5 py-2 text-sm text-zinc-900 outline-none transition focus:border-emerald-500 focus:ring-2 focus:ring-emerald-500/20 dark:border-zinc-700 dark:bg-zinc-950 dark:text-zinc-50"
            />
          </div>

          <div className="space-y-1.5">
            <div className="flex items-center justify-between">
              <label
                htmlFor="tree-category"
                className="block text-sm font-medium text-zinc-700 dark:text-zinc-300"
              >
                Danh mục <span className="text-red-500">*</span>
              </label>
              <button
                type="button"
                onClick={() => setShowNewCategory((prev) => !prev)}
                className="inline-flex items-center gap-1 text-xs font-medium text-emerald-600 hover:text-emerald-700 dark:text-emerald-400"
              >
                <Plus className="h-3.5 w-3.5" />
                {showNewCategory ? "Ẩn tạo nhanh" : "Tạo danh mục mới"}
              </button>
            </div>

            <select
              id="tree-category"
              value={categoryId}
              onChange={(e) => setCategoryId(e.target.value)}
              disabled={categories.length === 0}
              className="w-full rounded-lg border border-zinc-300 bg-white px-3.5 py-2 text-sm text-zinc-900 outline-none transition focus:border-emerald-500 focus:ring-2 focus:ring-emerald-500/20 disabled:opacity-60 dark:border-zinc-700 dark:bg-zinc-950 dark:text-zinc-50"
            >
              {categories.length === 0 ? (
                <option value="">Chưa có danh mục nào — hãy tạo bên dưới</option>
              ) : (
                categories.map((cat) => (
                  <option key={cat.id} value={cat.id}>
                    {cat.name}
                  </option>
                ))
              )}
            </select>

            {showNewCategory && (
              <div className="flex gap-2 pt-1">
                <input
                  type="text"
                  maxLength={40}
                  value={newCategoryName}
                  onChange={(e) => setNewCategoryName(e.target.value)}
                  placeholder="Tên danh mục (vd: Backend, Frontend, AI)"
                  className="flex-1 rounded-lg border border-zinc-300 bg-zinc-50 px-3 py-1.5 text-sm text-zinc-900 outline-none focus:border-emerald-500 dark:border-zinc-700 dark:bg-zinc-950 dark:text-zinc-50"
                />
                <button
                  type="button"
                  onClick={() => void handleQuickCreateCategory()}
                  disabled={isCreatingCategory || !newCategoryName.trim()}
                  className="inline-flex items-center gap-1 rounded-lg bg-zinc-900 px-3 py-1.5 text-xs font-semibold text-white transition hover:bg-zinc-800 disabled:opacity-50 dark:bg-zinc-100 dark:text-zinc-900 dark:hover:bg-zinc-200"
                >
                  {isCreatingCategory ? (
                    <Loader2 className="h-3.5 w-3.5 animate-spin" />
                  ) : (
                    "Thêm"
                  )}
                </button>
              </div>
            )}
          </div>

          <div className="space-y-1.5">
            <label
              htmlFor="tree-description"
              className="block text-sm font-medium text-zinc-700 dark:text-zinc-300"
            >
              Mô tả ngắn
            </label>
            <textarea
              id="tree-description"
              rows={3}
              maxLength={1000}
              value={description}
              onChange={(e) => setDescription(e.target.value)}
              placeholder="Mục tiêu của lộ trình này là gì, phù hợp với ai..."
              className="w-full resize-none rounded-lg border border-zinc-300 bg-white px-3.5 py-2 text-sm text-zinc-900 outline-none transition focus:border-emerald-500 focus:ring-2 focus:ring-emerald-500/20 dark:border-zinc-700 dark:bg-zinc-950 dark:text-zinc-50"
            />
          </div>

          <label className="flex cursor-pointer items-start gap-3 rounded-xl border border-zinc-200 bg-zinc-50/80 p-3.5 dark:border-zinc-800 dark:bg-zinc-950/60">
            <input
              type="checkbox"
              checked={isPublic}
              onChange={(e) => setIsPublic(e.target.checked)}
              className="mt-0.5 h-4 w-4 rounded border-zinc-300 text-emerald-600 focus:ring-emerald-500"
            />
            <div className="text-sm">
              <div className="font-medium text-zinc-800 dark:text-zinc-200">
                Công khai lên SkillHub
              </div>
              <p className="text-xs text-zinc-500 dark:text-zinc-400">
                Cho phép cộng đồng xem và sao chép cây kỹ năng này về học.
              </p>
            </div>
          </label>

          <div className="flex items-center justify-end gap-2 pt-2">
            <button
              type="button"
              onClick={onClose}
              disabled={isSubmitting}
              className="rounded-lg border border-zinc-300 px-4 py-2 text-sm font-medium text-zinc-700 transition hover:bg-zinc-100 disabled:opacity-50 dark:border-zinc-700 dark:text-zinc-300 dark:hover:bg-zinc-800"
            >
              Hủy
            </button>
            <button
              type="submit"
              disabled={isSubmitting}
              className="inline-flex items-center gap-2 rounded-lg bg-emerald-600 px-4 py-2 text-sm font-semibold text-white transition hover:bg-emerald-700 disabled:cursor-not-allowed disabled:opacity-60"
            >
              {isSubmitting && <Loader2 className="h-4 w-4 animate-spin" />}
              {mode === "edit" ? "Lưu thay đổi" : "Tạo cây"}
            </button>
          </div>
        </form>
      </div>
    </div>
  );
}
