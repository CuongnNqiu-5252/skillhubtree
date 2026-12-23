import { NextResponse } from "next/server";
import { API_URL, setAccessTokenCookie } from "@/lib/auth";

export async function POST(request: Request) {
  const body = await request.json();

  const apiRes = await fetch(`${API_URL}/api/auth/login`, {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify(body),
    cache: "no-store",
  });

  if (!apiRes.ok) {
    const error = await apiRes
      .json()
      .catch(() => ({ detail: "Email hoặc mật khẩu không đúng." }));
    return NextResponse.json(error, { status: apiRes.status });
  }

  const data: { accessToken: string } = await apiRes.json();
  await setAccessTokenCookie(data.accessToken);

  return NextResponse.json({ ok: true });
}
