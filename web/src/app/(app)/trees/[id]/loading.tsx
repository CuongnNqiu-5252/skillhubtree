import { Loader2 } from "lucide-react";

export default function TreeDetailLoading() {
  return (
    <div className="flex min-h-[50vh] items-center justify-center gap-2 text-sm text-zinc-500">
      <Loader2 className="h-4 w-4 animate-spin" />
      Đang tải cây kỹ năng...
    </div>
  );
}
