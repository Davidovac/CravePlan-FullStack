import Header from "@/components/Header/Header";
import SearchBar from "@/components/SearchBar/SearchBar";
import AdminPanelIcon from "@/components/icons/AdminPanelIcon";
import FavouritesIcon from "@/components/icons/FavouritesIcon";
import OwnerPanelIcon from "@/components/icons/OwnerPanelIcon";
import ThemeToggleIcon from "@/components/icons/ThemeToggleIcon";
import { useAuth } from "@/contexts/AuthContext";
import type { NavLink, UtilityControl } from "@/types/navigation";
import { useState } from "react";
import { useNavigate } from "react-router";
import styles from "./HomePage.module.scss";

const navLinks: NavLink[] = [
  { label: "Explore", href: "/explore" },
  { label: "About", href: "/about" },
  { label: "Contact", href: "/contact" },
];

export default function HomePage() {
  const navigate = useNavigate();
  const { user } = useAuth();
  const [searchQuery, setSearchQuery] = useState("");

  const utilityControls: UtilityControl[] = [
    {
      id: "favourites",
      ariaLabel: "Favourites",
      icon: <FavouritesIcon />,
      onClick: () => {},
    },
    {
      id: "theme-toggle",
      ariaLabel: "Toggle theme",
      icon: <ThemeToggleIcon />,
      onClick: () => {},
    },
  ];

  if (user?.roles?.includes("Administrator")) {
    utilityControls.push({
      id: "admin-panel",
      ariaLabel: "Admin panel",
      icon: <AdminPanelIcon />,
      onClick: () => navigate("/admin"),
    });
  }

  if (user?.roles?.includes("Owner")) {
    utilityControls.push({
      id: "owner-panel",
      ariaLabel: "Owner panel",
      icon: <OwnerPanelIcon />,
      onClick: () => navigate("/owner"),
    });
  }

  return (
    <div className={styles.page}>
      <Header navLinks={navLinks} utilityControls={utilityControls} />

      <main>
        <section className={styles.heroSection}>
          <div className={styles.heroContent}>
            <div className={styles.kicker}>
              <span aria-hidden="true">●</span>
              <span>Warm tables, sharper cravings</span>
            </div>
            <h1 className={styles.heroTitle}>Book the meal you are already imagining.</h1>
            <p className={styles.heroCopy}>
              CravePlan opens with a rich first impression: layered warmth, soft food imagery,
              and a search-first flow that nudges diners straight toward their next reservation.
            </p>
            <div className={styles.searchShell}>
              <SearchBar
                value={searchQuery}
                onChange={setSearchQuery}
                onSubmit={(query) => {
                  console.log("Search submitted:", query);
                }}
              />
            </div>
          </div>
        </section>
        <section aria-label="Coming soon" className={styles.section2} />
      </main>
    </div>
  );
}
