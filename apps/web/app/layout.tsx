import type { ReactNode } from "react";
import Link from "next/link";

export const metadata = {
  title: "IT Risk Assessment MVP",
};

export default function RootLayout({ children }: { children: ReactNode }) {
  return (
    <html lang="en">
      <body style={{ fontFamily: "system-ui, sans-serif", margin: 0 }}>
        <div style={{ padding: 16, borderBottom: "1px solid #eee" }}>
          <Link href="/" style={{ textDecoration: "none", color: "inherit", fontWeight: 700 }}>
            IT Risk Assessment
          </Link>
          <span style={{ marginLeft: 12, color: "#666" }}>MVP</span>
          <span style={{ float: "right" }}>
            <Link href="/assessments" style={{ marginRight: 12 }}>
              Assessments
            </Link>
            <Link href="/api/auth/signin">Sign in</Link>
            <span style={{ margin: "0 8px" }}>|</span>
            <Link href="/api/auth/signout">Sign out</Link>
          </span>
        </div>
        <div style={{ padding: 16 }}>{children}</div>
      </body>
    </html>
  );
}
