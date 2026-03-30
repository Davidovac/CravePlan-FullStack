import { useEffect, useState } from "react";
import { useToast } from "@/contexts/ToastContext";
import { getOwnerPanelStatus } from "@/services/ownerPanelService";
import { getActivePlans } from "@/services/planService";
import type { ActivePlanDto, OwnerPanelStatusDto, PlanDto } from "@/types";
import OwnerDashboard from "./OwnerDashboard";
import PlanSelectionScreen from "./PlanSelectionScreen";
import styles from "./OwnerPanelPage.module.scss";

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

export default function OwnerPanelPage() {
  const { addToast } = useToast();
  const [isLoading, setIsLoading] = useState(true);
  const [status, setStatus] = useState<OwnerPanelStatusDto | null>(null);
  const [plans, setPlans] = useState<PlanDto[]>([]);
  const [errorMessage, setErrorMessage] = useState<string | null>(null);

  useEffect(() => {
    let isMounted = true;

    async function loadOwnerPanel() {
      setIsLoading(true);
      setErrorMessage(null);

      const [statusResult, plansResult] = await Promise.allSettled([
        getOwnerPanelStatus(),
        getActivePlans(),
      ]);

      if (!isMounted) {
        return;
      }

      if (statusResult.status === "rejected") {
        const message = getErrorMessage(statusResult.reason);
        setErrorMessage(message);
        addToast("error", message);
        setIsLoading(false);
        return;
      }

      setStatus(statusResult.value);

      if (plansResult.status === "fulfilled") {
        setPlans(plansResult.value);
      } else if (!statusResult.value.hasActivePlan) {
        const message = getErrorMessage(plansResult.reason);
        setErrorMessage(message);
        addToast("error", message);
      }

      setIsLoading(false);
    }

    void loadOwnerPanel();

    return () => {
      isMounted = false;
    };
  }, [addToast]);

  function handleSubscribed(activePlan: ActivePlanDto) {
    setStatus({
      hasActivePlan: true,
      activePlan,
    });
    setErrorMessage(null);
  }

  if (isLoading) {
    return (
      <main className={styles.page}>
        <section className={styles.loadingCard}>Loading owner workspace...</section>
      </main>
    );
  }

  if (errorMessage || !status) {
    return (
      <main className={styles.page}>
        <section className={styles.errorCard}>
          <p className={styles.eyebrow}>Owner panel</p>
          <h1>We could not load your workspace.</h1>
          <p>{errorMessage ?? "Something went wrong."}</p>
        </section>
      </main>
    );
  }

  return (
    <main className={styles.page}>
      <div className={styles.backdrop} aria-hidden="true" />
      <div className={styles.content}>
        {status.hasActivePlan && status.activePlan ? (
          <OwnerDashboard activePlan={status.activePlan} />
        ) : (
          <PlanSelectionScreen plans={plans} onSubscribed={handleSubscribed} />
        )}
      </div>
    </main>
  );
}