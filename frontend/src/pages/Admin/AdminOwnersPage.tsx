import { FormEvent, useEffect, useMemo, useState } from "react";
import { useToast } from "@/contexts/ToastContext";
import { addFeatureOverride, assignOwnerPlan, cancelOwnerPlan, getOwners } from "@/services/adminService";
import { getPlans } from "@/services/planService";
import type { AddFeatureOverrideDto, AdminOwnerDto, PlanDto } from "@/types";

function readErrorMessage(error: unknown) {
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

export default function AdminOwnersPage() {
  const { addToast } = useToast();
  const [owners, setOwners] = useState<AdminOwnerDto[]>([]);
  const [plans, setPlans] = useState<PlanDto[]>([]);
  const [selectedOwnerId, setSelectedOwnerId] = useState<string | null>(null);
  const [selectedPlanId, setSelectedPlanId] = useState("");
  const [overrideKey, setOverrideKey] = useState("");
  const [overrideValue, setOverrideValue] = useState("10");
  const [isLoading, setIsLoading] = useState(true);

  useEffect(() => {
    void loadData();
  }, []);

  async function loadData() {
    setIsLoading(true);

    try {
      const [ownerResult, planResult] = await Promise.all([getOwners(), getPlans()]);
      setOwners(ownerResult);
      setPlans(planResult);

      if (!selectedOwnerId && ownerResult.length > 0) {
        setSelectedOwnerId(ownerResult[0].id);
      }
    } catch (error) {
      addToast("error", readErrorMessage(error));
    } finally {
      setIsLoading(false);
    }
  }

  const selectedOwner = owners.find((owner) => owner.id === selectedOwnerId) ?? null;
  const activeFeatureKeys = useMemo(() => {
    const featureKeys = selectedOwner?.activePlan ? Object.keys(selectedOwner.activePlan.featuresSnapshot) : [];
    return featureKeys;
  }, [selectedOwner]);

  useEffect(() => {
    if (!overrideKey && activeFeatureKeys.length > 0) {
      setOverrideKey(activeFeatureKeys[0]);
    }
  }, [activeFeatureKeys, overrideKey]);

  async function handleAssignPlan(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();

    if (!selectedOwner || !selectedPlanId) {
      addToast("error", "Select both an owner and a plan.");
      return;
    }

    try {
      await assignOwnerPlan(selectedOwner.id, selectedPlanId);
      addToast("success", "Plan assigned to owner.");
      setSelectedPlanId("");
      await loadData();
    } catch (error) {
      addToast("error", readErrorMessage(error));
    }
  }

  async function handleAddOverride(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();

    if (!selectedOwner?.activePlan) {
      addToast("error", "The selected owner does not have an active plan.");
      return;
    }

    try {
      const parsedValue = parseOverrideValue(overrideValue);
      const payload: AddFeatureOverrideDto = { key: overrideKey, value: parsedValue };
      await addFeatureOverride(selectedOwner.id, selectedOwner.activePlan.id, payload);
      addToast("success", "Feature override saved.");
      await loadData();
    } catch (error) {
      addToast("error", readErrorMessage(error));
    }
  }

  async function handleCancelPlan() {
    if (!selectedOwner?.activePlan) {
      addToast("error", "The selected owner does not have an active plan.");
      return;
    }

    try {
      await cancelOwnerPlan(selectedOwner.id, selectedOwner.activePlan.id);
      addToast("success", "Owner plan cancelled.");
      await loadData();
    } catch (error) {
      addToast("error", readErrorMessage(error));
    }
  }

  return (
    <div className="admin-stack">
      <section className="admin-hero-card">
        <div>
          <p className="admin-section-eyebrow">Owner management</p>
          <h2>Inspect plan history and make manual subscription adjustments.</h2>
        </div>
      </section>

      <div className="admin-grid admin-grid--two-columns">
        <section className="admin-card">
          <h3>Owners</h3>
          {isLoading ? <p>Loading owners...</p> : null}

          <div className="admin-list">
            {owners.map((owner) => (
              <button
                key={owner.id}
                className={owner.id === selectedOwnerId ? "admin-list__item admin-list__item--active" : "admin-list__item"}
                title={`${owner.firstName} ${owner.lastName} (${owner.email})`}
                type="button"
                onClick={() => setSelectedOwnerId(owner.id)}
              >
                <strong>{owner.firstName} {owner.lastName}</strong>
                <span>{owner.email}</span>
              </button>
            ))}
          </div>
        </section>

        <section className="admin-card admin-stack">
          {selectedOwner ? (
            <>
              <div>
                <p className="admin-section-eyebrow">Selected owner</p>
                <h3>{selectedOwner.firstName} {selectedOwner.lastName}</h3>
                <p title={selectedOwner.email}>{selectedOwner.email}</p>
              </div>

              <form className="admin-form" onSubmit={handleAssignPlan}>
                <h4>Assign plan</h4>
                <label>
                  <span>Plan</span>
                  <select value={selectedPlanId} onChange={(event) => setSelectedPlanId(event.target.value)}>
                    <option value="">Select a plan</option>
                    {plans.map((plan) => (
                      <option key={plan.id} value={plan.id}>{plan.name}</option>
                    ))}
                  </select>
                </label>
                <button className="admin-submit-button" type="submit">Assign plan</button>
              </form>

              <form className="admin-form" onSubmit={handleAddOverride}>
                <h4>Add feature override</h4>
                <label>
                  <span>Feature key</span>
                  <select disabled={!selectedOwner.activePlan} value={overrideKey} onChange={(event) => setOverrideKey(event.target.value)}>
                    {activeFeatureKeys.length === 0 ? <option value="">No active plan features</option> : null}
                    {activeFeatureKeys.map((key) => (
                      <option key={key} value={key}>{key}</option>
                    ))}
                  </select>
                </label>
                <label>
                  <span>Override value</span>
                  <input value={overrideValue} onChange={(event) => setOverrideValue(event.target.value)} />
                </label>
                <button className="admin-submit-button" disabled={!selectedOwner.activePlan} type="submit">Save override</button>
              </form>

              <div className="admin-card admin-card--inset">
                <div className="admin-inline-header">
                  <h4>Active plan</h4>
                  <button className="admin-action-button admin-action-button--ghost" disabled={!selectedOwner.activePlan} type="button" onClick={handleCancelPlan}>
                    Cancel plan
                  </button>
                </div>
                {selectedOwner.activePlan ? (
                  <div className="admin-plan-summary">
                    <p>Plan: {selectedOwner.activePlan.planName}</p>
                    <p>Started: {new Date(selectedOwner.activePlan.startedAt).toLocaleString()}</p>
                    <p>Max restaurants: {selectedOwner.activePlan.maxRestaurants}</p>
                  </div>
                ) : (
                  <p>No active plan.</p>
                )}
              </div>

              <div className="admin-card admin-card--inset">
                <h4>Plan history</h4>
                {selectedOwner.planHistory.length === 0 ? <p>No plan history yet.</p> : null}
                <div className="admin-timeline">
                  {selectedOwner.planHistory.map((plan) => (
                    <article key={plan.id} className="admin-timeline__item">
                      <strong>{plan.planName}</strong>
                      <span>Started {new Date(plan.startedAt).toLocaleDateString()}</span>
                      <span>{plan.isCancelled ? "Cancelled" : plan.isActive ? "Active" : "Inactive"}</span>
                    </article>
                  ))}
                </div>
              </div>
            </>
          ) : (
            <p>Select an owner to inspect plan history.</p>
          )}
        </section>
      </div>
    </div>
  );
}

function parseOverrideValue(rawValue: string) {
  const trimmedValue = rawValue.trim();

  if (!trimmedValue) {
    return "";
  }

  try {
    return JSON.parse(trimmedValue) as unknown;
  } catch {
    if (trimmedValue === "true") {
      return true;
    }

    if (trimmedValue === "false") {
      return false;
    }

    const numericValue = Number(trimmedValue);
    if (!Number.isNaN(numericValue)) {
      return numericValue;
    }

    return trimmedValue;
  }
}