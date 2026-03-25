import { RouterProvider } from "react-router";
import AxiosSetup from "@/components/AxiosSetup";
import { AuthProvider } from "@/contexts/AuthContext";
import { ToastProvider } from "@/contexts/ToastContext";
import { router } from "@/router";

export default function App() {
  return (
    <ToastProvider>
      <AuthProvider>
        <AxiosSetup />
        <RouterProvider router={router} />
      </AuthProvider>
    </ToastProvider>
  );
}
