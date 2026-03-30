import { createBrowserRouter, Navigate } from "react-router";
import HomePage from "@/pages/Home/HomePage";
import LoginPage from "@/pages/Login/LoginPage";
import PlaceholderPage from "@/pages/Placeholder/PlaceholderPage";
import RegisterPage from "@/pages/Register/RegisterPage";
import AdminDashboard from "@/pages/Admin/AdminDashboard";
import AdminUsersPage from "@/pages/Admin/AdminUsersPage";
import AdminOwnersPage from "@/pages/Admin/AdminOwnersPage";
import AdminPlaceholderPage from "@/pages/Admin/AdminPlaceholderPage";
import OwnerPanelPage from "@/pages/Owner/OwnerPanelPage";
import { useAuth } from "@/contexts/AuthContext";

function AdminGuard({ children }: { children: React.ReactNode }) {
  const { isLoading, user } = useAuth();

  if (isLoading) {
    return <main style={{ minHeight: "100dvh", display: "grid", placeItems: "center" }}>Loading admin workspace...</main>;
  }

  if (!user || !user.roles.includes("Administrator")) {
    return <Navigate replace to="/login" />;
  }

  return <>{children}</>;
}

function OwnerGuard({ children }: { children: React.ReactNode }) {
  const { isLoading, user } = useAuth();

  if (isLoading) {
    return <main style={{ minHeight: "100dvh", display: "grid", placeItems: "center" }}>Loading owner workspace...</main>;
  }

  if (!user || !user.roles.includes("Owner")) {
    return <Navigate replace to="/login" />;
  }

  return <>{children}</>;
}

export const router = createBrowserRouter([
  {
    path: "/",
    element: <HomePage />,
  },
  {
    path: "/login",
    element: <LoginPage />,
  },
  {
    path: "/register",
    element: <RegisterPage />,
  },
  {
    path: "/explore",
    element: <PlaceholderPage title="Explore" />,
  },
  {
    path: "/about",
    element: <PlaceholderPage title="About" />,
  },
  {
    path: "/contact",
    element: <PlaceholderPage title="Contact" />,
  },
  {
    path: "/owner",
    element: (
      <OwnerGuard>
        <OwnerPanelPage />
      </OwnerGuard>
    ),
  },
  {
    path: "/admin",
    element: (
      <AdminGuard>
        <AdminDashboard />
      </AdminGuard>
    ),
    children: [
      {
        index: true,
        element: <Navigate replace to="/admin/users" />,
      },
      {
        path: "users",
        element: <AdminUsersPage />,
      },
      {
        path: "owners",
        element: <AdminOwnersPage />,
      },
      {
        path: "analytics",
        element: <AdminPlaceholderPage sectionName="Analytics" />,
      },
      {
        path: "feedback",
        element: <AdminPlaceholderPage sectionName="Feedback" />,
      },
      {
        path: "reports",
        element: <AdminPlaceholderPage sectionName="Reports" />,
      },
    ],
  },
]);
