import { useState } from "react";
import { useToast } from "@/contexts/ToastContext";
import { subscribeToPlan } from "@/services/ownerPanelService";
import type { ActivePlanDto, PlanDto } from "@/types";
import PlanCard from "./PlanCard";
import styles from "./PlanSelectionScreen.module.scss";

type PlanSelectionScreenProps = {
  plans: PlanDto[];
  onSubscribed: (activePlan: ActivePlanDto) => void;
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

export default function PlanSelectionScreen({ plans, onSubscribed }: PlanSelectionScreenProps) {
  const { addToast } = useToast();
  const [submittingPlanId, setSubmittingPlanId] = useState<string | null>(null);

  async function handleSubscribe(planId: string) {
    setSubmittingPlanId(planId);

    try {
      const activePlan = await subscribeToPlan(planId);
      addToast("success", `You unlocked the ${activePlan.planName} owner workspace.`);
      onSubscribed(activePlan);
    } catch (error) {
      addToast("error", getErrorMessage(error));
    } finally {
      setSubmittingPlanId(null);
    }
  }

  if (plans.length === 0) {
    return (
      <section className={styles.emptyState}>
        <p className={styles.eyebrow}>Owner access</p>
        <h1>No plans available right now.</h1>
        <p>Try again shortly. The owner dashboard unlocks as soon as one active plan is available.</p>
      </section>
    );
  }

  return (
    <section className={styles.selectionShell}>
      <header className={styles.hero}>
        <p className={styles.eyebrow}>Owner panel</p>
        <h1>Choose the plan that opens your restaurant workspace.</h1>
        <p>
          Every plan includes reservations and a free trial. Pick the one that fits your current scale, and the dashboard unlocks immediately.
        </p>
      </header>

      <div className={styles.grid}>
        {plans.map((plan) => (
          <PlanCard
            key={plan.id}
            plan={plan}
            isSubmitting={submittingPlanId === plan.id}
            onSubscribe={handleSubscribe}
          />
        ))}
      </div>
    </section>
  );
}