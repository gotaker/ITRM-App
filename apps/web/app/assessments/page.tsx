import { redirect } from "next/navigation";
import Link from "next/link";
import { getSession } from "@/lib/auth";
import { apiFetch } from "@/lib/api";

type AssessmentType = "Project" | "Enterprise";
type Assessment = {
  id: string;
  type: number;
  name: string;
  status: number;
  currentRevisionId: string;
  createdAt: string;
  createdBy: string;
};

export default async function AssessmentsPage() {
  const session = await getSession();
  if (!session) redirect("/api/auth/signin");

  const accessToken = (session as any).accessToken as string | undefined;
  const assessments = await apiFetch<Assessment[]>("/api/assessments", accessToken);

  return (
    <main>
      <h2 style={{ marginTop: 0 }}>Assessments</h2>
      <CreateAssessmentForm accessToken={accessToken} />
      <div style={{ marginTop: 16 }}>
        {assessments.length === 0 ? (
          <p>No assessments yet. Create one above.</p>
        ) : (
          <table style={{ borderCollapse: "collapse", width: "100%" }}>
            <thead>
              <tr>
                <th style={th}>Name</th>
                <th style={th}>Type</th>
                <th style={th}>Status</th>
                <th style={th}>Created</th>
              </tr>
            </thead>
            <tbody>
              {assessments.map((a) => (
                <tr key={a.id}>
                  <td style={td}>
                    <Link href={`/assessments/${a.id}`}>{a.name}</Link>
                  </td>
                  <td style={td}>{a.type === 1 ? "Project" : "Enterprise"}</td>
                  <td style={td}>{statusLabel(a.status)}</td>
                  <td style={td}>{new Date(a.createdAt).toLocaleString()}</td>
                </tr>
              ))}
            </tbody>
          </table>
        )}
      </div>
    </main>
  );
}

function statusLabel(s: number) {
  return ["?", "Draft", "Submitted", "Approved", "Archived"][s] ?? "Draft";
}

const th: React.CSSProperties = { textAlign: "left", borderBottom: "1px solid #ddd", padding: 8 };
const td: React.CSSProperties = { borderBottom: "1px solid #f0f0f0", padding: 8 };

function CreateAssessmentForm({ accessToken }: { accessToken?: string }) {
  async function create(formData: FormData) {
    "use server";
    const name = String(formData.get("name") ?? "").trim();
    const type = String(formData.get("type") ?? "Project");
    if (!name) return;

    await apiFetch("/api/assessments", accessToken, {
      method: "POST",
      body: JSON.stringify({ type: type === "Project" ? 1 : 2, name }),
    });

    // re-render
    redirect("/assessments");
  }

  return (
    <form action={create} style={{ display: "flex", gap: 8, alignItems: "center" }}>
      <input name="name" placeholder="Assessment name" style={{ padding: 8, minWidth: 280 }} />
      <select name="type" style={{ padding: 8 }} defaultValue="Project">
        <option value="Project">Project</option>
        <option value="Enterprise">Enterprise</option>
      </select>
      <button style={btn} type="submit">Create</button>
    </form>
  );
}

const btn: React.CSSProperties = {
  padding: "8px 12px",
  borderRadius: 8,
  border: "1px solid #ddd",
  background: "#fff",
  cursor: "pointer",
};
