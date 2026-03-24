import { useEffect, useState } from "react";
import type { Toast } from "@/contexts/ToastContext";
import styles from "./ToastItem.module.scss";

type ToastItemProps = {
  toast: Toast;
  onDismiss: (id: string) => void;
};

const TOAST_DURATION_MS = 5000;
const FADE_OUT_DURATION_MS = 200;

function SuccessIcon() {
  return (
    <svg aria-hidden="true" viewBox="0 0 24 24">
      <path d="M9.55 16.2 5.9 12.55l1.4-1.4 2.25 2.25 7.15-7.15 1.4 1.4Z" fill="currentColor" />
    </svg>
  );
}

function ErrorIcon() {
  return (
    <svg aria-hidden="true" viewBox="0 0 24 24">
      <path d="m13.4 12 4.3-4.3-1.4-1.4-4.3 4.3-4.3-4.3-1.4 1.4 4.3 4.3-4.3 4.3 1.4 1.4 4.3-4.3 4.3 4.3 1.4-1.4Z" fill="currentColor" />
    </svg>
  );
}

export default function ToastItem({ toast, onDismiss }: ToastItemProps) {
  const [isFadingOut, setIsFadingOut] = useState(false);

  useEffect(() => {
    const fadeTimeoutId = window.setTimeout(() => {
      setIsFadingOut(true);
    }, TOAST_DURATION_MS - FADE_OUT_DURATION_MS);

    const dismissTimeoutId = window.setTimeout(() => {
      onDismiss(toast.id);
    }, TOAST_DURATION_MS);

    return () => {
      window.clearTimeout(fadeTimeoutId);
      window.clearTimeout(dismissTimeoutId);
    };
  }, [onDismiss, toast.id]);

  return (
    <article
      className={[
        styles.toastItem,
        toast.type === "success" ? styles.success : styles.error,
        isFadingOut ? styles.fadeOut : styles.slideIn,
      ].join(" ")}
      role="status"
    >
      <div className={styles.icon}>{toast.type === "success" ? <SuccessIcon /> : <ErrorIcon />}</div>
      <p className={styles.message}>{toast.message}</p>
      <button type="button" className={styles.closeButton} onClick={() => onDismiss(toast.id)}>
        <span className={styles.closeLabel}>Dismiss</span>
        <span aria-hidden="true">×</span>
      </button>
    </article>
  );
}