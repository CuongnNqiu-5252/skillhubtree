import { NextRequest, NextResponse } from "next/server";
import { API_URL, clearAccessTokenCookie, getAccessToken } from "@/lib/auth";

const ALLOWED_PREFIXES = new Set([
  "auth",
  "categories",
  "trees",
  "nodes",
  "edges",
  "resources",
]);

async function forward(
  request: NextRequest,
  context: { params: Promise<{ path: string[] }> }
) {
  const { path } = await context.params;
  if (!path.length || !ALLOWED_PREFIXES.has(path[0])) {
    return NextResponse.json({ detail: "Forbidden proxy path" }, { status: 403 });
  }

  const targetUrl = new URL(`/api/${path.join("/")}`, API_URL);
  targetUrl.search = request.nextUrl.search;

  const headers = new Headers();
  const contentType = request.headers.get("content-type");
  if (contentType) headers.set("content-type", contentType);

  const token = await getAccessToken();
  if (token) headers.set("authorization", `Bearer ${token}`);

  const hasBody = request.method !== "GET" && request.method !== "HEAD";
  const body = hasBody ? await request.arrayBuffer() : undefined;

  const apiRes = await fetch(targetUrl, {
    method: request.method,
    headers,
    body,
    cache: "no-store",
  });

  if (apiRes.status === 401) {
    await clearAccessTokenCookie();
  }

  const responseHeaders = new Headers();
  const resType = apiRes.headers.get("content-type");
  if (resType) responseHeaders.set("content-type", resType);

  return new NextResponse(apiRes.body, {
    status: apiRes.status,
    headers: responseHeaders,
  });
}

export const GET = forward;
export const POST = forward;
export const PUT = forward;
export const PATCH = forward;
export const DELETE = forward;
