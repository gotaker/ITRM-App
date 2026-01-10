import NextAuth from "next-auth";
import KeycloakProvider from "next-auth/providers/keycloak";
import { env } from "../../../lib/env";
export default NextAuth({
  providers: [
    KeycloakProvider({
      issuer: env("KEYCLOAK_ISSUER", "http://localhost:8090/realms/itrm"),
      clientId: env("KEYCLOAK_CLIENT_ID", "itrm-web"),
      clientSecret: env("KEYCLOAK_CLIENT_SECRET", "itrm-web-secret"),
    }),
  ],
  secret: env("NEXTAUTH_SECRET", "dev-secret-change-me"),
  callbacks: {
    async jwt({ token, account }) {
      if (account) {
        token.accessToken = account.access_token;
      }
      return token;
    },
    async session({ session, token }) {
      (session as any).accessToken = (token as any).accessToken;
      return session;
    },
  },
});
