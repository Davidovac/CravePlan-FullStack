import { createBrowserRouter } from "react-router";
import HomePage from "@/pages/Home/HomePage";
import LoginPage from "@/pages/Login/LoginPage";
import PlaceholderPage from "@/pages/Placeholder/PlaceholderPage";
import RegisterPage from "@/pages/Register/RegisterPage";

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
]);
