import { redirect } from "next/navigation";
import { getSession } from "@/lib/auth";
import { apiFetch } from "@/lib/api";
import RiskRegisterTable from "./risk-register-table";

export type RiskRow = {
  id: string;
  code: string;
  title: string;
  categoryCode: string;
  categoryName: string;
  comments: string;
  inherentImpact: number;
  inherentProbability: number;
  inherentScore: number;
  mitigationActions: string;
  mitigationCost: number | null;
  residualImpact: number;
  residualProbability: number;
  residualScore: number;
  responsible: string;
  revisionInfo: string;
};

export default async function RiskRegisterPage({ params }: { params: { id: string; revId: string } }) {
  const session = await getSession();
  if (!session) redirect("/api/auth/signin");

  const accessToken = (session as any).accessToken as string | undefined;
  const risks = await apiFetch<RiskRow[]>(`/api/revisions/${params.revId}/risks`, accessToken);

  return (
    <main>
      <h2 style={{ marginTop: 0 }}>Risk Register</h2>
      <p style={{ color: "#666" }}>
        Edit values inline. Scores are computed server-side using the Excel matrix.
      </p>
      <RiskRegisterTable
        initialRisks={risks}
        accessToken={accessToken}
        revisionId={params.revId}
      />
    </main>
  );
}
