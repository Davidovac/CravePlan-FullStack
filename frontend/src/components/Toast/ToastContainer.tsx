import type { CSSProperties } from "react";
import type { Toast } from "@/contexts/ToastContext";
import ToastItem from "./ToastItem";

type ToastContainerProps = {
  toasts: Toast[];
  onDismiss: (id: string) => void;
};

const containerStyle: CSSProperties = {
  position: "fixed",
  right: "1.5rem",
  bottom: "1.5rem",
  zIndex: 200,
  pointerEvents: "none",
};

const listStyle: CSSProperties = {
  display: "grid",
  gap: "0.5rem",
};

export default function ToastContainer({ toasts, onDismiss }: ToastContainerProps) {
  if (toasts.length === 0) {
    return null;
  }

  return (
    <div aria-atomic="true" aria-live="polite" style={containerStyle}>
      <div style={listStyle}>
        {toasts.map((toast) => (
          <ToastItem key={toast.id} toast={toast} onDismiss={onDismiss} />
        ))}
      </div>
    </div>
  );
}