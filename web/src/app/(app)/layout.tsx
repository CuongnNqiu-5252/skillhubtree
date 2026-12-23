import type { ReactNode } from "react";
import { AuthProvider } from "@/features/auth/AuthProvider";
import { Navbar } from "@/components/layout/Navbar";

export default function AppLayout({ children }: { children: ReactNode }) {
  return (
    <AuthProvider>
      <div className="flex min-h-screen flex-col bg-zinc-50 dark:bg-zinc-950">
        <Navbar />
        <main className="mx-auto w-full max-w-6xl flex-1 px-4 py-8 sm:px-6">
          {children}
        </main>
      </div>
    </AuthProvider>
  );
}
