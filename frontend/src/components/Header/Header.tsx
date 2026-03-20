import { useEffect, useRef, useState } from "react";
import { Link } from "react-router";
import type { NavLink, UtilityControl } from "@/types/navigation";
import styles from "./Header.module.scss";

type HeaderProps = {
  navLinks: NavLink[];
  utilityControls: UtilityControl[];
  loginHref: string;
};

export default function Header({ navLinks, utilityControls, loginHref }: HeaderProps) {
  const [isMenuOpen, setIsMenuOpen] = useState(false);
  const drawerRef = useRef<HTMLElement | null>(null);
  const buttonRef = useRef<HTMLButtonElement | null>(null);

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
          <Link className={styles.loginLink} to={loginHref}>
            Login
          </Link>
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
            <Link className={styles.drawerLogin} to={loginHref} onClick={closeMenu}>
              <span>Login</span>
              <span aria-hidden="true">→</span>
            </Link>
          </div>
        </nav>
      ) : null}
    </>
  );
}
