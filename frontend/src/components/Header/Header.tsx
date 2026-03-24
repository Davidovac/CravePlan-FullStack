import { useEffect, useRef, useState } from "react";
import { Link } from "react-router";
import { useAuth } from "@/contexts/AuthContext";
import { useToast } from "@/contexts/ToastContext";
import { logoutUser } from "@/services/authService";
import type { NavLink, UtilityControl } from "@/types/navigation";
import styles from "./Header.module.scss";

type HeaderProps = {
  navLinks: NavLink[];
  utilityControls: UtilityControl[];
};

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

export default function Header({ navLinks, utilityControls }: HeaderProps) {
  const [isMenuOpen, setIsMenuOpen] = useState(false);
  const [isLoggingOut, setIsLoggingOut] = useState(false);
  const drawerRef = useRef<HTMLElement | null>(null);
  const buttonRef = useRef<HTMLButtonElement | null>(null);
  const { user, isLoading, clearUser } = useAuth();
  const { addToast } = useToast();

  useEffect(() => {
    if (!isMenuOpen) {
      return undefined;
    }

    const handlePointerDown = (event: MouseEvent) => {
      const target = event.target as Node;
      if (drawerRef.current?.contains(target) || buttonRef.current?.contains(target)) {
        return;
      }
      setIsMenuOpen(false);
    };

    const handleKeyDown = (event: KeyboardEvent) => {
      if (event.key === "Escape") {
        setIsMenuOpen(false);
      }
    };

    document.addEventListener("mousedown", handlePointerDown);
    document.addEventListener("keydown", handleKeyDown);

    return () => {
      document.removeEventListener("mousedown", handlePointerDown);
      document.removeEventListener("keydown", handleKeyDown);
    };
  }, [isMenuOpen]);

  const closeMenu = () => setIsMenuOpen(false);

  async function handleLogout(shouldCloseMenu = false) {
    if (isLoggingOut) {
      return;
    }

    setIsLoggingOut(true);

    try {
      await logoutUser();
      clearUser();
      addToast("success", "You have been signed out.");

      if (shouldCloseMenu) {
        closeMenu();
      }
    } catch (error) {
      addToast("error", getErrorMessage(error));
    } finally {
      setIsLoggingOut(false);
    }
  }

  function renderAuthControl(isMobile: boolean) {
    if (isLoading) {
      return null;
    }

    if (user === null) {
      if (isMobile) {
        return (
          <Link className={styles.drawerLogin} to="/login" onClick={closeMenu}>
            <span>Login</span>
            <span aria-hidden="true">→</span>
          </Link>
        );
      }

      return (
        <Link className={styles.loginLink} to="/login">
          Login
        </Link>
      );
    }

    if (isMobile) {
      return (
        <button
          type="button"
          className={styles.drawerLogin}
          disabled={isLoggingOut}
          onClick={() => {
            void handleLogout(true);
          }}
        >
          <span>{isLoggingOut ? "Logging out..." : "Logout"}</span>
          <span aria-hidden="true">→</span>
        </button>
      );
    }

    return (
      <button
        type="button"
        className={styles.logoutButton}
        disabled={isLoggingOut}
        onClick={() => {
          void handleLogout();
        }}
      >
        {isLoggingOut ? "Logging out..." : "Logout"}
      </button>
    );
  }

  return (
    <>
      <header className={styles.header}>
        <div className={styles.brandCluster}>
          <Link className={styles.brand} to="/" onClick={closeMenu}>
            <span className={styles.brandMark} />
            <span>CravePlan</span>
          </Link>
        </div>

        <nav aria-label="Primary" className={styles.nav}>
          {navLinks.map((link) => (
            <Link key={link.label} className={styles.navLink} to={link.href}>
              {link.label}
            </Link>
          ))}
        </nav>

        <div className={styles.utilityArea}>
          {utilityControls.map((control) => (
            <button
              key={control.id}
              type="button"
              className={styles.utilityButton}
              aria-label={control.ariaLabel}
              onClick={control.onClick}
            >
              {control.icon}
            </button>
          ))}
          {renderAuthControl(false)}
        </div>

        <button
          ref={buttonRef}
          type="button"
          className={`${styles.hamburgerButton} ${isMenuOpen ? styles.hamburgerActive : ""}`}
          aria-expanded={isMenuOpen}
          aria-controls="nav-drawer"
          aria-label={isMenuOpen ? "Close navigation" : "Open navigation"}
          onClick={() => setIsMenuOpen((current) => !current)}
        >
          <span className={styles.hamburgerLines} />
        </button>
      </header>

      {isMenuOpen ? <div className={styles.mobileOverlay} /> : null}

      {isMenuOpen ? (
        <nav ref={drawerRef} id="nav-drawer" role="navigation" aria-label="Mobile navigation" className={styles.navDrawer}>
          <div className={styles.drawerLinks}>
            {navLinks.map((link) => (
              <Link key={link.label} className={styles.drawerLink} to={link.href} onClick={closeMenu}>
                <span>{link.label}</span>
                <span aria-hidden="true">+</span>
              </Link>
            ))}
          </div>

          <div className={styles.drawerDivider} />

          <div className={styles.drawerControls}>
            {utilityControls.map((control) => (
              <button
                key={control.id}
                type="button"
                className={styles.drawerUtility}
                aria-label={control.ariaLabel}
                onClick={() => {
                  control.onClick();
                  closeMenu();
                }}
              >
                <span>{control.ariaLabel}</span>
                {control.icon}
              </button>
            ))}
            {renderAuthControl(true)}
          </div>
        </nav>
      ) : null}
    </>
  );
}
