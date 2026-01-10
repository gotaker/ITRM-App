import Link from "next/link";

export default function Home() {
  return (
    <main>
      <h1 style={{ marginTop: 0 }}>IT Risk Assessment MVP</h1>
      <p>
        This is a local MVP. Sign in via Keycloak, then create an assessment and edit the risk register.
      </p>
      <p>
        <Link href="/assessments">Go to Assessments →</Link>
      </p>
    </main>
  );
}
