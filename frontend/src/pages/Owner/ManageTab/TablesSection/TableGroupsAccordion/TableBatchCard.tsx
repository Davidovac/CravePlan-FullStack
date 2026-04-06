import type { TableBatch } from "@/types";
import styles from "./TableBatchCard.module.scss";

type TableBatchCardProps = {
  batch: TableBatch;
  onClick: () => void;
};

export default function TableBatchCard({ batch, onClick }: TableBatchCardProps) {
  const seatsLabel = batch.minGuests != null ? `${batch.minGuests}-${batch.maxGuests}` : String(batch.maxGuests);
  const timeLabel = batch.isRegularTimes
    ? "Regular times"
    : `${formatTime(batch.reservableFrom)} - ${formatTime(batch.reservableTo)}`;

  return (
    <button type="button" className={styles.card} onClick={onClick}>
      <div className={styles.row}>
        <span className={styles.metricLabel}>Tables</span>
        <strong className={styles.metricValue}>{batch.tableCount}</strong>
      </div>

      <div className={styles.row}>
        <span className={styles.metricLabel}>Seats</span>
        <span className={styles.metricText}>{seatsLabel}</span>
      </div>

      <div className={styles.row}>
        <span className={styles.metricLabel}>Time</span>
        <span className={styles.metricText}>{timeLabel}</span>
      </div>

      <div className={styles.badgeRow}>
        <span className={`${styles.badge} ${batch.smokingArea ? styles.badgeSmoking : styles.badgeFresh}`}>
          {batch.smokingArea ? "Smoking" : "Non-smoking"}
        </span>
      </div>
    </button>
  );
}

function formatTime(value: string | null) {
  return value ? value.slice(0, 5) : "--:--";
}