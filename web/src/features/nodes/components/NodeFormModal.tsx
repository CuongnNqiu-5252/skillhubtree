"use client";

import * as React from "react";
import { zodResolver } from "@hookform/resolvers/zod";
import { Loader2, X } from "lucide-react";
import { Controller, useForm } from "react-hook-form";
import * as z from "zod";
import { Button } from "@/components/ui/button";
import {
  Card,
  CardContent,
  CardDescription,
  CardFooter,
  CardHeader,
  CardTitle,
} from "@/components/ui/card";
import {
  Field,
  FieldError,
  FieldGroup,
  FieldLabel,
} from "@/components/ui/field";
import { Input } from "@/components/ui/input";
import {
  InputGroup,
  InputGroupAddon,
  InputGroupText,
  InputGroupTextarea,
} from "@/components/ui/input-group";
import type { SkillNodeSummary } from "@/features/trees/types";
import { getApiErrorMessage } from "@/lib/axios";
import { createNode, updateNode } from "../api";

export const nodeFormSchema = z.object({
  title: z
    .string()
    .trim()
    .min(1, "Vui lòng nhập tên kỹ năng.")
    .max(120, "Tên kỹ năng tối đa 120 ký tự."),
  description: z
    .string()
    .trim()
    .max(1000, "Mô tả tối đa 1000 ký tự.")
    .optional(),
    xpReward: z
    .number({ error: "Vui lòng nhập số XP hợp lệ." })
    .int("XP phải là số nguyên.")
    .min(0, "XP không được âm.")
    .max(10000, "XP tối đa là 10.000."),
});

export type NodeFormValues = z.infer<typeof nodeFormSchema>;

interface NodeFormModalProps {
  mode: "create" | "edit";
  treeId: string;
  initialNode?: SkillNodeSummary | null;
  defaultPosition?: { x: number; y: number };
  onSaved: (node: SkillNodeSummary) => void;
  onClose: () => void;
}

export default function NodeFormModal({
    mode,
  treeId,
    initialNode,
  defaultPosition = { x: 120, y: 80 },
    onSaved,
  onClose,
}: NodeFormModalProps) {
  const [submitError, setSubmitError] = React.useState<string | null>(null);

  const form = useForm<NodeFormValues>({
        resolver: zodResolver(nodeFormSchema),
        defaultValues: {
      title: initialNode?.title ?? "",
      description: initialNode?.description ?? "",
      xpReward: initialNode?.xpReward ?? 50,
    },
  });

  const { isSubmitting } = form.formState;

  React.useEffect(() => {
        function handleKeyDown(e: KeyboardEvent) {
            if (e.key === "Escape" && !isSubmitting) {
                onClose();
            }
        }
    window.addEventListener("keydown", handleKeyDown);
    return () => window.removeEventListener("keydown", handleKeyDown);
  }, [isSubmitting, onClose]);

  async function onSubmit(values: NodeFormValues) {
    setSubmitError(null);
    try {
      const description = values.description?.trim() || null;

      const saved =
        mode === "edit" && initialNode
          ? await updateNode(initialNode.id, {
              title: values.title,
              description,
              xpReward: values.xpReward,
              positionX: initialNode.positionX,
              positionY: initialNode.positionY,
            })
          : await createNode(treeId, {
              title: values.title,
              description,
              xpReward: values.xpReward,
              positionX: defaultPosition.x,
              positionY: defaultPosition.y,
            });

      onSaved(saved);
    } catch (err) {
      setSubmitError(
        getApiErrorMessage(
          err,
          mode === "edit"
            ? "Không thể cập nhật kỹ năng."
            : "Không thể tạo kỹ năng mới."
        )
      );
    }
  }

  return (
    <div
      className="fixed inset-0 z-50 flex items-center justify-center bg-black/50 p-4 backdrop-blur-xs"
      onClick={(e) => {
        if (e.target === e.currentTarget && !isSubmitting) {
          onClose();
        }
      }}
    >
      <Card
        role="dialog"
        aria-modal="true"
        aria-labelledby="node-modal-title"
        className="w-full max-w-md shadow-xl"
      >
        <CardHeader className="flex flex-row items-start justify-between gap-4">
          <div className="space-y-1">
            <CardTitle id="node-modal-title">
              {mode === "edit" ? "Chỉnh sửa kỹ năng" : "Thêm kỹ năng mới"}
            </CardTitle>
            <CardDescription>
              Đặt tên, mô tả mục tiêu và mức XP thưởng khi hoàn thành.
            </CardDescription>
          </div>
          <Button
            type="button"
            variant="ghost"
            size="icon"
            onClick={onClose}
            disabled={isSubmitting}
            aria-label="Đóng hộp thoại"
          >
            <X className="h-4 w-4" />
          </Button>
        </CardHeader>

        <CardContent>
          {submitError && (
            <div
              role="alert"
              className="mb-4 rounded-lg border border-red-200 bg-red-50 px-3.5 py-2.5 text-sm text-red-700 dark:border-red-900 dark:bg-red-950/60 dark:text-red-300"
            >
              {submitError}
            </div>
          )}

          <form
            id="skill-node-form"
            onSubmit={form.handleSubmit(onSubmit)}
            noValidate
          >
            <FieldGroup>
                <Controller
                name="title"
                control={form.control}
                render={({ field, fieldState }) => (
                    <Field data-invalid={fieldState.invalid}>
                    <FieldLabel htmlFor="node-title">
                      Tên kỹ năng <span className="text-red-500">*</span>
                    </FieldLabel>
                    <Input
                        {...field}
                      id="node-title"
                        aria-invalid={fieldState.invalid}
                      placeholder="Ví dụ: LINQ & Collections"
                        autoComplete="off"
                      autoFocus
                    />
                    {fieldState.invalid && (
                      <FieldError errors={[fieldState.error]} />
                    )}
                  </Field>
                )}
              />

              <Controller
                name="xpReward"
                control={form.control}
                render={({ field, fieldState }) => (
                  <Field data-invalid={fieldState.invalid}>
                    <FieldLabel htmlFor="node-xp">XP thưởng</FieldLabel>
                    <Input
                      id="node-xp"
                      type="number"
                      min={0}
                      max={10000}
                      name={field.name}
                      ref={field.ref}
                      onBlur={field.onBlur}
                      value={Number.isNaN(field.value) ? "" : field.value}
                      onChange={(e) => field.onChange(e.target.valueAsNumber)}
                      aria-invalid={fieldState.invalid}
                    />
                    {fieldState.invalid && (
                        <FieldError errors={[fieldState.error]} />
                    )}
                    </Field>
                )}
                />

                <Controller
                name="description"
                control={form.control}
                render={({ field, fieldState }) => (
                    <Field data-invalid={fieldState.invalid}>
                    <FieldLabel htmlFor="node-description">
                      Mô tả mục tiêu
                    </FieldLabel>
                    <InputGroup>
                        <InputGroupTextarea
                        {...field}
                        value={field.value ?? ""}
                        id="node-description"
                        placeholder="Người học cần nắm vững hoặc làm được gì sau kỹ năng này..."
                        rows={4}
                        className="min-h-24 resize-none"
                        aria-invalid={fieldState.invalid}
                        />
                        <InputGroupAddon align="block-end">
                        <InputGroupText className="tabular-nums">
                          {(field.value ?? "").length}/1000 ký tự
                        </InputGroupText>
                        </InputGroupAddon>
                    </InputGroup>
                    {fieldState.invalid && (
                        <FieldError errors={[fieldState.error]} />
                    )}
                    </Field>
                )}
                />
            </FieldGroup>
            </form>
        </CardContent>

        <CardFooter className="flex justify-end gap-2">
          <Button
            type="button"
            variant="outline"
            onClick={onClose}
            disabled={isSubmitting}
          >
            Hủy
            </Button>
          <Button
            type="submit"
            form="skill-node-form"
            disabled={isSubmitting}
            className="bg-emerald-600 text-white hover:bg-emerald-700"
          >
            {isSubmitting && <Loader2 className="mr-2 h-4 w-4 animate-spin" />}
            {mode === "edit" ? "Lưu thay đổi" : "Thêm kỹ năng"}
            </Button>
        </CardFooter>
        </Card>
    </div>
  );
}
