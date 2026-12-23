import { LoginForm } from "@/features/auth/components/LoginForm";
import { Suspense } from "react";

export default function LoginPage() {
    return (
    <Suspense
      fallback={
        <div className="py-12 text-center text-sm text-zinc-500">
          Đang tải...
        </div>
      }
    >
      <LoginForm />
    </Suspense>
  );
}