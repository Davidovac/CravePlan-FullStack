import { FormEvent, useState } from "react";
import { Link, useNavigate } from "react-router";
import { useAuth } from "@/contexts/AuthContext";
import { useToast } from "@/contexts/ToastContext";
import { registerUser } from "@/services/authService";
import styles from "./RegisterPage.module.scss";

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

export default function RegisterPage() {
  const navigate = useNavigate();
  const { setUser } = useAuth();
  const { addToast } = useToast();
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [confirmPassword, setConfirmPassword] = useState("");
  const [errorMessage, setErrorMessage] = useState<string | null>(null);
  const [isSubmitting, setIsSubmitting] = useState(false);

  async function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    setErrorMessage(null);

    if (password !== confirmPassword) {
      setErrorMessage("Passwords do not match.");
      addToast("error", "Passwords do not match.");
      return;
    }

    setIsSubmitting(true);

    try {
      const session = await registerUser({ email, password, confirmPassword });
      setUser(session);
      addToast("success", "Account created! You can now sign in.");
      void navigate("/login");
    } catch (error) {
      const message = getErrorMessage(error);
      setErrorMessage(message);
      addToast("error", message);
    } finally {
      setIsSubmitting(false);
    }
  }

  function handleConfirmPasswordBlur() {
    if (confirmPassword && password !== confirmPassword) {
      setErrorMessage("Passwords do not match.");
      return;
    }

    if (errorMessage === "Passwords do not match.") {
      setErrorMessage(null);
    }
  }

  return (
    <main className={styles.page}>
      <section className={styles.panel}>
        <div className={styles.copyBlock}>
          <p className={styles.kicker}>Start as a customer</p>
          <h1 className={styles.title}>Create your CravePlan account and claim the next open table.</h1>
          <p className={styles.copy}>
            Registration stays lightweight for now: no confirmation email, no detours, just a
            clean handoff into your customer profile.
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
              autoComplete="new-password"
              name="password"
              required
              type="password"
              value={password}
              onChange={(event) => setPassword(event.target.value)}
            />
            <small className={styles.helperText}>
              Use at least 8 characters with one digit and one uppercase letter.
            </small>
          </label>

          <label className={styles.field}>
            <span>Confirm password</span>
            <input
              autoComplete="new-password"
              name="confirmPassword"
              required
              type="password"
              value={confirmPassword}
              onBlur={handleConfirmPasswordBlur}
              onChange={(event) => setConfirmPassword(event.target.value)}
            />
          </label>

          {errorMessage ? <p className={styles.errorMessage}>{errorMessage}</p> : null}

          <button className={styles.submitButton} disabled={isSubmitting} type="submit">
            {isSubmitting ? "Creating account..." : "Create account"}
          </button>

          <p className={styles.switchPrompt}>
            Already have an account? <Link to="/login">Log in here.</Link>
          </p>
        </form>
      </section>
    </main>
  );
}