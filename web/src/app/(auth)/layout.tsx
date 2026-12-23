import type { ReactNode } from "react";
import Link from "next/link";
import { GitBranch } from "lucide-react";

export default function AuthLayout({ children }: { children: ReactNode }) {
  return (
    <div className="flex min-h-screen flex-col items-center justify-center bg-zinc-50 px-4 py-12 dark:bg-zinc-950">
      <Link
        href="/"
        className="mb-8 inline-flex items-center gap-2.5 text-xl font-bold tracking-tight text-zinc-900 dark:text-zinc-50"
      >
        <span className="flex h-9 w-9 items-center justify-center rounded-xl bg-emerald-600 text-white shadow-sm">
          <GitBranch className="h-5 w-5" />
        </span>
        SkillHubTree
      </Link>

      <div className="w-full max-w-md rounded-2xl border border-zinc-200 bg-white p-8 shadow-sm dark:border-zinc-800 dark:bg-zinc-900/80">
        {children}
      </div>
    </div>
  );
}
