import { createContext, ReactNode, useContext, useState, useCallback } from "react";
import ToastContainer from "@/components/Toast/ToastContainer";

export type Toast = {
  id: string;
  type: "success" | "error";
  message: string;
};

type ToastContextValue = {
  addToast: (type: Toast["type"], message: string) => void;
};

const ToastContext = createContext<ToastContextValue | undefined>(undefined);

type ToastProviderProps = {
  children: ReactNode;
};

export function ToastProvider({ children }: ToastProviderProps) {
  const [toasts, setToasts] = useState<Toast[]>([]);

  const removeToast = useCallback((id: string) => {
    setToasts((currentToasts) => currentToasts.filter((toast) => toast.id !== id));
  }, []);

  const addToast = useCallback((type: Toast["type"], message: string) => {
    setToasts((currentToasts) => {
      const nextToasts = [...currentToasts, { id: crypto.randomUUID(), type, message }];
      return nextToasts.slice(-5);
    });
  }, []);

  return (
    <ToastContext.Provider value={{ addToast }}>
      {children}
      <ToastContainer toasts={toasts} onDismiss={removeToast} />
    </ToastContext.Provider>
  );
}

export function useToast() {
  const context = useContext(ToastContext);

  if (!context) {
    throw new Error("useToast must be used within a ToastProvider.");
  }

  return context;
}