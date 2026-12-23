"use client";

import { api, authApi } from "@/lib/axios";
import type { LoginRequest, RegisterRequest, UserProfile } from "./types";

export async function login(payload: LoginRequest): Promise<void> {
  await authApi.post("/login", payload);
}

export async function logout(): Promise<void> {
  await authApi.post("/logout");
}

export async function register(payload: RegisterRequest): Promise<void> {
  await api.post("/auth/register", payload);
}

export async function getMe(): Promise<UserProfile> {
  const response = await api.get<UserProfile>("/auth/me");
  return response.data;
}
