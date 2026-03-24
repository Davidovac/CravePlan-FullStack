import { createContext, ReactNode, useContext, useEffect, useState } from "react";
import { getCurrentUser, type AuthSession } from "@/services/authService";

type AuthContextValue = {
  user: AuthSession | null;
  isLoading: boolean;
  setUser: (nextUser: AuthSession | null) => void;
  clearUser: () => void;
};

const AuthContext = createContext<AuthContextValue | undefined>(undefined);

type AuthProviderProps = {
  children: ReactNode;
};

export function AuthProvider({ children }: AuthProviderProps) {
  const [user, setUserState] = useState<AuthSession | null>(null);
  const [isLoading, setIsLoading] = useState(true);

  useEffect(() => {
    let isMounted = true;

    void getCurrentUser()
      .then((currentUser) => {
        if (!isMounted) {
          return;
        }

        setUserState(currentUser);
      })
      .catch(() => {
        if (!isMounted) {
          return;
        }

        setUserState(null);
      })
      .finally(() => {
        if (isMounted) {
          setIsLoading(false);
        }
      });

    return () => {
      isMounted = false;
    };
  }, []);

  function setUser(nextUser: AuthSession | null) {
    setUserState(nextUser);
  }

  function clearUser() {
    setUserState(null);
  }

  return (
    <AuthContext.Provider value={{ user, isLoading, setUser, clearUser }}>
      {children}
    </AuthContext.Provider>
  );
}

export function useAuth() {
  const context = useContext(AuthContext);

  if (!context) {
    throw new Error("useAuth must be used within an AuthProvider.");
  }

  return context;
}