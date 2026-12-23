import { NextResponse, type NextRequest } from "next/server";

const ACCESS_TOKEN_COOKIE = "sht_access_token";

const AUTH_ROUTES = new Set(["/login", "/register"]);
const PROTECTED_PREFIXES = ["/trees"];

export function proxy(request: NextRequest) {
  const { pathname } = request.nextUrl;
  const hasToken = Boolean(request.cookies.get(ACCESS_TOKEN_COOKIE)?.value);

  const isProtected = PROTECTED_PREFIXES.some(
    (prefix) => pathname === prefix || pathname.startsWith(`${prefix}/`)
  );

  if (isProtected && !hasToken) {
    const loginUrl = new URL("/login", request.url);
    loginUrl.searchParams.set("from", pathname);
    return NextResponse.redirect(loginUrl);
  }

  if (AUTH_ROUTES.has(pathname) && hasToken) {
    return NextResponse.redirect(new URL("/trees", request.url));
  }

  return NextResponse.next();
}

export const config = {
  matcher: ["/trees/:path*", "/login", "/register"],
};
