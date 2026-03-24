import { FormEvent, useState } from "react";
import { Link, useNavigate } from "react-router";
import { useAuth } from "@/contexts/AuthContext";
import { useToast } from "@/contexts/ToastContext";
import { loginUser } from "@/services/authService";
import styles from "./LoginPage.module.scss";

function getErrorMessage(error: unknown) {
  if (
    typeof error === "object" &&
    error !== null &&
    "errors" in error &&
    Array.isArray((error as { errors?: unknown }).errors)
  ) {
    const [firstError] = (error as { errors: string[] }).errors;
    return firstError ?? "Something went wrong.";
  }

  return "Something went wrong.";
}

export default function LoginPage() {
  const navigate = useNavigate();
  const { setUser } = useAuth();
  const { addToast } = useToast();
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [errorMessage, setErrorMessage] = useState<string | null>(null);
  const [isSubmitting, setIsSubmitting] = useState(false);

  async function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    setErrorMessage(null);
    setIsSubmitting(true);

    try {
      const session = await loginUser({ email, password });
      setUser(session);
      addToast("success", "Welcome back - you are now signed in.");
      void navigate("/");
    } catch (error) {
      const message = getErrorMessage(error);
      setErrorMessage(message);
      addToast("error", message);
    } finally {
      setIsSubmitting(false);
    }
  }

  return (
    <main className={styles.page}>
      <section className={styles.panel}>
        <div className={styles.copyBlock}>
          <p className={styles.kicker}>Return to your next reservation</p>
          <h1 className={styles.title}>Log back in and pick up where your appetite left off.</h1>
          <p className={styles.copy}>
            CravePlan keeps the entry simple: email, password, and a fast route back to the
            table you meant to book.
          </p>
        </div>

        <form className={styles.formCard} onSubmit={handleSubmit} noValidate>
          <label className={styles.field}>
            <span>Email address</span>
            <input
              autoComplete="email"
              name="email"
              required
              type="email"
              value={email}
              onChange={(event) => setEmail(event.target.value)}
            />
          </label>

          <label className={styles.field}>
            <span>Password</span>
            <input
              autoComplete="current-password"
              name="password"
              required
              type="password"
              value={password}
              onChange={(event) => setPassword(event.target.value)}
            />
          </label>

          {errorMessage ? <p className={styles.errorMessage}>{errorMessage}</p> : null}

          <button className={styles.submitButton} disabled={isSubmitting} type="submit">
            {isSubmitting ? "Logging in..." : "Log in"}
          </button>

          <p className={styles.switchPrompt}>
            Don&apos;t have an account? <Link to="/register">Create one here.</Link>
          </p>
        </form>
      </section>
    </main>
  );
}
