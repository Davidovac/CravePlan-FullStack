import { useState } from "react";
import type { ActivePlanDto } from "@/types";
import ManageTab from "./ManageTab/ManageTab";
import styles from "./OwnerDashboard.module.scss";

type OwnerDashboardProps = {
  activePlan: ActivePlanDto;
};

type TabKey = "manage" | "analytics";

const tabs: Array<{ key: TabKey; label: string }> = [
  { key: "manage", label: "Manage" },
  { key: "analytics", label: "Analytics" },
];

export default function OwnerDashboard({ activePlan }: OwnerDashboardProps) {
  const [activeTab, setActiveTab] = useState<TabKey>("manage");

  return (
    <section className={styles.dashboard}>
      <header className={styles.hero}>
        <div>
          <p className={styles.eyebrow}>Owner dashboard</p>
          <h1>{activePlan.planName} workspace</h1>
          <p>
            Your panel is unlocked. The shell is ready for restaurant operations and growth insights in the next iteration.
          </p>
        </div>
        <div className={styles.planBadge}>
          <span className={styles.planBadgeLabel}>Current status</span>
          <strong className={`${styles.planBadgeStatus} ${styles[activePlan.status]}`}>{activePlan.status}</strong>
        </div>
      </header>

      <nav className={styles.tabBar} aria-label="Owner dashboard tabs">
        {tabs.map((tab) => (
          <button
            key={tab.key}
            type="button"
            className={activeTab === tab.key ? `${styles.tab} ${styles.tabActive}` : styles.tab}
            onClick={() => setActiveTab(tab.key)}
          >
            {tab.label}
          </button>
        ))}
      </nav>

      <section className={styles.panel}>
        {activeTab === "manage" ? <ManageTab activePlan={activePlan} /> : <div className={styles.placeholder} />}
      </section>
    </section>
  );
}