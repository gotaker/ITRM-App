"use client";

import { useMemo, useState } from "react";

type RiskRow = {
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

export default function RiskRegisterTable({
  initialRisks,
  accessToken,
  revisionId,
}: {
  initialRisks: RiskRow[];
  accessToken?: string;
  revisionId: string;
}) {
  const [rows, setRows] = useState<RiskRow[]>(initialRisks);
  const [savingId, setSavingId] = useState<string | null>(null);
  const [toast, setToast] = useState<string | null>(null);

  const baseUrl = process.env.NEXT_PUBLIC_API_BASE_URL ?? "http://localhost:8080";

  const byCategory = useMemo(() => {
    const map = new Map<string, RiskRow[]>();
    for (const r of rows) {
      const key = `${r.categoryCode} — ${r.categoryName}`;
      if (!map.has(key)) map.set(key, []);
      map.get(key)!.push(r);
    }
    return Array.from(map.entries());
  }, [rows]);

  async function showToast(msg: string) {
    setToast(msg);
    setTimeout(() => setToast(null), 1800);
  }

  async function refetchAll() {
    const res = await fetch(`${baseUrl}/api/revisions/${revisionId}/risks`, {
      headers: {
        "content-type": "application/json",
        ...(accessToken ? { authorization: `Bearer ${accessToken}` } : {}),
      },
      cache: "no-store",
    });
    if (!res.ok) throw new Error(await res.text());
    const data = (await res.json()) as RiskRow[];
    setRows(data);
  }

  async function patch(id: string, patchBody: any) {
    setSavingId(id);
    try {
      // Persist
      const res = await fetch(`${baseUrl}/api/risks/${id}`, {
        method: "PATCH",
        headers: {
          "content-type": "application/json",
          ...(accessToken ? { authorization: `Bearer ${accessToken}` } : {}),
        },
        body: JSON.stringify(patchBody),
      });
      if (!res.ok) throw new Error(await res.text());

      // Pull updated scores from server (no “refresh page” vibes)
      await refetchAll();
      await showToast("Saved");
    } catch (e: any) {
      await showToast(`Save failed: ${e?.message ?? "unknown error"}`);
    } finally {
      setSavingId(null);
    }
  }

  return (
    <div>
      {toast ? (
        <div style={toastStyle}>
          {toast}
        </div>
      ) : null}

      <div style={{ overflowX: "auto", border: "1px solid #eee", borderRadius: 12 }}>
        {byCategory.map(([cat, items]) => (
          <div key={cat} style={{ borderTop: "1px solid #eee" }}>
            <div style={{ padding: 10, fontWeight: 700, background: "#fafafa" }}>{cat}</div>

            <table style={{ borderCollapse: "collapse", width: "100%" }}>
              <thead>
                <tr>
                  <th style={th}>Code</th>
                  <th style={th}>Title</th>
                  <th style={th}>Inherent (I,P,S)</th>
                  <th style={th}>Residual (I,P,S)</th>
                  <th style={th}>Mitigation</th>
                  <th style={th}>Owner</th>
                  <th style={th}>Comments</th>
                </tr>
              </thead>

              <tbody>
                {items.map((r) => (
                  <tr key={r.id} style={savingId === r.id ? { opacity: 0.65 } : undefined}>
                    <td style={tdMono}>{r.code}</td>
                    <td style={td}>{r.title}</td>

                    <td style={td}>
                      <ScoreEditor
                        valueImpact={r.inherentImpact}
                        valueProb={r.inherentProbability}
                        score={r.inherentScore}
                        disabled={savingId === r.id}
                        onChange={(impact, prob) => patch(r.id, { inherentImpact: impact, inherentProbability: prob })}
                      />
                    </td>

                    <td style={td}>
                      <ScoreEditor
                        valueImpact={r.residualImpact}
                        valueProb={r.residualProbability}
                        score={r.residualScore}
                        disabled={savingId === r.id}
                        onChange={(impact, prob) => patch(r.id, { residualImpact: impact, residualProbability: prob })}
                      />
                    </td>

                    <td style={td}>
                      <input
                        defaultValue={r.mitigationActions ?? ""}
                        style={input}
                        placeholder="Mitigation actions…"
                        onBlur={(e) => patch(r.id, { mitigationActions: e.target.value })}
                        disabled={savingId === r.id}
                      />
                    </td>

                    <td style={td}>
                      <input
                        defaultValue={r.responsible ?? ""}
                        style={input}
                        placeholder="Owner…"
                        onBlur={(e) => patch(r.id, { responsible: e.target.value })}
                        disabled={savingId === r.id}
                      />
                    </td>

                    <td style={td}>
                      <input
                        defaultValue={r.comments ?? ""}
                        style={input}
                        placeholder="Notes…"
                        onBlur={(e) => patch(r.id, { comments: e.target.value })}
                        disabled={savingId === r.id}
                      />
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        ))}
      </div>
    </div>
  );
}

function ScoreEditor({
  valueImpact,
  valueProb,
  score,
  onChange,
  disabled,
}: {
  valueImpact: number;
  valueProb: number;
  score: number;
  onChange: (impact: number, prob: number) => void;
  disabled?: boolean;
}) {
  return (
    <div style={{ display: "flex", gap: 6, alignItems: "center" }}>
      <select
        value={String(valueImpact)}
        onChange={(e) => onChange(Number(e.target.value), valueProb)}
        disabled={disabled}
      >
        {[1, 2, 3, 4].map((n) => (
          <option key={n} value={n}>
            {n}
          </option>
        ))}
      </select>

      <select
        value={String(valueProb)}
        onChange={(e) => onChange(valueImpact, Number(e.target.value))}
        disabled={disabled}
      >
        {[1, 2, 3, 4].map((n) => (
          <option key={n} value={n}>
            {n}
          </option>
        ))}
      </select>

      <span style={{ ...chip, ...chipColor(score) }}>{score}</span>
    </div>
  );
}

// Simple score bands (tweak later to match your appetite thresholds)
function chipColor(score: number): React.CSSProperties {
  if (score >= 13) return { background: "#fde8e8", borderColor: "#f5b5b5" }; // high
  if (score >= 8) return { background: "#fff6df", borderColor: "#f0d28a" };  // medium
  return { background: "#e9f9ef", borderColor: "#9fe0b4" };                  // low
}

const th: React.CSSProperties = {
  textAlign: "left",
  borderBottom: "1px solid #ddd",
  padding: 8,
  fontSize: 12,
  color: "#555",
};

const td: React.CSSProperties = {
  borderBottom: "1px solid #f0f0f0",
  padding: 8,
  verticalAlign: "top",
};

const tdMono: React.CSSProperties = {
  ...td,
  fontFamily: "ui-monospace, SFMono-Regular, Menlo, monospace",
};

const input: React.CSSProperties = {
  width: "100%",
  padding: 8,
  borderRadius: 8,
  border: "1px solid #ddd",
};

const chip: React.CSSProperties = {
  display: "inline-block",
  padding: "4px 8px",
  borderRadius: 999,
  border: "1px solid #ddd",
  minWidth: 28,
  textAlign: "center",
  fontVariantNumeric: "tabular-nums",
};

const toastStyle: React.CSSProperties = {
  position: "fixed",
  top: 16,
  right: 16,
  padding: "10px 12px",
  borderRadius: 12,
  border: "1px solid #ddd",
  background: "white",
  boxShadow: "0 10px 30px rgba(0,0,0,0.08)",
  zIndex: 9999,
};
