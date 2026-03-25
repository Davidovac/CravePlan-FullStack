import { useEffect } from "react";
import { useAuth } from "@/contexts/AuthContext";
import { router } from "@/router";
import { setAxiosAuthHandlers } from "@/services/axiosConfig";

export default function AxiosSetup() {
  const { clearUser } = useAuth();

  useEffect(() => {
    setAxiosAuthHandlers(clearUser, (path) => {
      void router.navigate(path);
    });
  }, [clearUser]);

  return null;
}