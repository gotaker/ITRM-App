import { redirect } from "next/navigation";
import Link from "next/link";
import { getSession } from "@/lib/auth";
import { apiFetch } from "@/lib/api";

type Assessment = { id: string; type: number; name: string; status: number; currentRevisionId: string };

export default async function AssessmentDetailPage({ params }: { params: { id: string } }) {
  const session = await getSession();
  if (!session) redirect("/api/auth/signin");

  const accessToken = (session as any).accessToken as string | undefined;
  const a = await apiFetch<Assessment>(`/api/assessments/${params.id}`, accessToken);

  return (
    <main>
      <h2 style={{ marginTop: 0 }}>{a.name}</h2>
      <p>
        <strong>Type:</strong> {a.type === 1 ? "Project" : "Enterprise"} &nbsp;|&nbsp;
        <strong>Status:</strong> {["?", "Draft", "Submitted", "Approved", "Archived"][a.status] ?? "Draft"}
      </p>

      <p>
        <Link href={`/assessments/${a.id}/revision/${a.currentRevisionId}/register`}>
          Open Risk Register →
        </Link>
      </p>
    </main>
  );
}
