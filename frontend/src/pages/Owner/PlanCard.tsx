import type { PlanDto } from "@/types";
import styles from "./PlanCard.module.scss";

type PlanCardProps = {
  plan: PlanDto;
  isSubmitting: boolean;
  onSubscribe: (planId: string) => void;
};

function formatPrice(price: number) {
  return `${price.toLocaleString("sr-RS")} RSD`;
}

export default function PlanCard({ plan, isSubmitting, onSubscribe }: PlanCardProps) {
  return (
    <article className={styles.card}>
      <div className={styles.header}>
        <p className={styles.eyebrow}>Owner plan</p>
        <h2 className={styles.name}>{plan.name}</h2>
        <p className={styles.description}>{plan.description}</p>
      </div>

      <div className={styles.bottomWrapper}>
        <div className={styles.meta}>
          <div className={styles.priceBlock}>
            <span className={styles.price}>{formatPrice(plan.price)}</span>
            <span className={styles.priceSuffix}>/ mesecno</span>
          </div>
          <span className={styles.trialPill}>{plan.trialDays}-day free trial</span>
        </div>

        <dl className={styles.limits}>
          <div className={styles.limitItem}>
            <dt>Restaurants</dt>
            <dd>{plan.maxRestaurants}</dd>
          </div>
          <div className={styles.limitItem}>
            <dt>Menus per restaurant</dt>
            <dd>{plan.maxMenusPerRestaurant}</dd>
          </div>
          <div className={styles.limitItem}>
            <dt>Reservations</dt>
            <dd>{plan.reservationEnabled ? "Unlimited" : "Disabled"}</dd>
          </div>
        </dl>

        <button className={styles.subscribeButton} type="button" disabled={isSubmitting} onClick={() => onSubscribe(plan.id)}>
          {isSubmitting ? "Subscribing..." : "Subscribe"}
        </button>
      </div>
    </article>
  );
}