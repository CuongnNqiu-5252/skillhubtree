"use client";

import axios, { AxiosError } from "axios";

/**
 * Dùng cho mọi API nghiệp vụ đi qua Next.js BFF proxy:
 *   api.get("/trees")             -> GET  /api/proxy/trees
 *   api.get("/auth/me")           -> GET  /api/proxy/auth/me
 *   api.post("/auth/register", .) -> POST /api/proxy/auth/register
 *   api.post("/nodes/1/resources/upload", formData, { onUploadProgress })
 */
export const api = axios.create({
  baseURL: "/api/proxy",
  timeout: 15_000,
});

/**
 * Dùng riêng cho 2 route set/xóa HttpOnly cookie của Next.js:
 *   authApi.post("/login", { email, password }) -> POST /api/auth/login
 *   authApi.post("/logout")                     -> POST /api/auth/logout
 */
export const authApi = axios.create({
  baseURL: "/api/auth",
  timeout: 15_000,
});

// Tự chuyển về /login nếu token hết hạn (401), tránh lặp khi đang ở /login hoặc /register
api.interceptors.response.use(
  (response) => response,
  (error: AxiosError) => {
    if (error.response?.status === 401 && typeof window !== "undefined") {
      const { pathname } = window.location;
      if (pathname !== "/login" && pathname !== "/register") {
        // Interceptor nằm ngoài React nên dùng hard redirect (tiện xóa luôn state cũ khi hết phiên)
        // eslint-disable-next-line @next/next/no-location-assign-relative-destination
        window.location.href = `/login?from=${encodeURIComponent(pathname)}`;
      }
    }
    return Promise.reject(error);
  }
);

type ProblemDetails = {
  title?: string;
  detail?: string;
  errors?: Record<string, string[]>;
};

/**
 * Trích xuất thông báo lỗi dễ đọc từ ProblemDetails của ASP.NET Core.
 */
export function getApiErrorMessage(
  error: unknown,
  fallback = "Đã có lỗi xảy ra. Vui lòng thử lại."
): string {
  if (axios.isAxiosError<ProblemDetails>(error)) {
    const data = error.response?.data;
    if (data?.detail) return data.detail;
    if (data?.errors) {
      const firstError = Object.values(data.errors).flat()[0];
      if (firstError) return firstError;
    }
    if (data?.title) return data.title;
  }
  return fallback;
}
