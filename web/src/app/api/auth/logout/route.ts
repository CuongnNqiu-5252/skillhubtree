import { NextResponse } from "next/server";
import { clearAccessTokenCookie } from "@/lib/auth";

export async function POST() {
  await clearAccessTokenCookie();
  return NextResponse.json({ ok: true });
}
