import { useEffect, useRef, useState } from "react";
import type { TableBatch, TableDto } from "@/types";
import TableBatchCard from "./TableBatchCard";
import styles from "./TableGroupsAccordion.module.scss";

type TableGroupsAccordionProps = {
  tables: TableDto[];
  onCardClick: (batch: TableBatch) => void;
};

const ACCORDION_DURATION_MS = 280;
const PLACEMENT_LABELS: Record<number, string> = {
  0: "Indoor",
  1: "Bar",
  2: "Terrace",
  3: "Patio",
  4: "Rooftop",
  5: "Outdoor",
  6: "Private room",
  7: "Lounge",
};

export default function TableGroupsAccordion({ tables, onCardClick }: TableGroupsAccordionProps) {
  const [expandedPlacement, setExpandedPlacement] = useState<number | null>(null);
  const [pendingPlacement, setPendingPlacement] = useState<number | null>(null);
  const collapseTimeoutRef = useRef<number | null>(null);
  const batchesByPlacement = buildBatchesByPlacement(tables);

  useEffect(() => () => {
    if (collapseTimeoutRef.current !== null) {
      window.clearTimeout(collapseTimeoutRef.current);
    }
  }, []);

  function handleToggle(placement: number) {
    if (expandedPlacement === placement) {
      clearPendingTransition();
      setExpandedPlacement(null);
      return;
    }

    if (expandedPlacement !== null) {
      setExpandedPlacement(null);
      scheduleExpand(placement);
      return;
    }

    if (pendingPlacement !== null) {
      scheduleExpand(placement);
      return;
    }

    setExpandedPlacement(placement);
  }

  if (tables.length === 0) {
    return (
      <div className={styles.emptyState}>
        <h3>No table groups yet</h3>
        <p>Create your first batch on the left to organize tables by placement.</p>
      </div>
    );
  }

  return (
    <div className={styles.accordion}>
      {batchesByPlacement.map(({ placement, batches }) => {
        const isExpanded = expandedPlacement === placement;

        return (
          <section key={placement} className={styles.groupContainer}>
            <button
              type="button"
              className={styles.groupHeader}
              aria-expanded={isExpanded}
              onClick={() => handleToggle(placement)}
            >
              <span className={styles.groupLabel}>{PLACEMENT_LABELS[placement] ?? `Placement ${placement}`}</span>
              <span className={`${styles.chevron} ${isExpanded ? styles.chevronOpen : ""}`}>⌄</span>
            </button>

            <div className={`${styles.groupContent} ${isExpanded ? styles.groupContentExpanded : ""}`}>
              <div className={styles.groupCards}>
                {batches.map((batch) => (
                  <TableBatchCard
                    key={`${batch.placement}-${batch.tableIds[0]}`}
                    batch={batch}
                    onClick={() => onCardClick(batch)}
                  />
                ))}
              </div>
            </div>
          </section>
        );
      })}
    </div>
  );

  function scheduleExpand(placement: number) {
    clearPendingTransition();
    setPendingPlacement(placement);
    collapseTimeoutRef.current = window.setTimeout(() => {
      setExpandedPlacement(placement);
      setPendingPlacement(null);
      collapseTimeoutRef.current = null;
    }, ACCORDION_DURATION_MS);
  }

  function clearPendingTransition() {
    if (collapseTimeoutRef.current !== null) {
      window.clearTimeout(collapseTimeoutRef.current);
      collapseTimeoutRef.current = null;
    }

    setPendingPlacement(null);
  }
}

function buildBatchesByPlacement(tables: TableDto[]) {
  const tablesByPlacement = new Map<number, TableDto[]>();

  for (const table of [...tables].sort((left, right) => left.code.localeCompare(right.code))) {
    const placementTables = tablesByPlacement.get(table.placedAt) ?? [];
    placementTables.push(table);
    tablesByPlacement.set(table.placedAt, placementTables);
  }

  return [...tablesByPlacement.entries()]
    .sort(([leftPlacement], [rightPlacement]) => leftPlacement - rightPlacement)
    .map(([placement, placementTables]) => ({
      placement,
      batches: buildBatches(placement, placementTables),
    }));
}

function buildBatches(placement: number, tables: TableDto[]): TableBatch[] {
  const groupedTables = new Map<string, TableDto[]>();

  for (const table of tables) {
    const key = [
      table.maxGuests,
      table.minGuests ?? "",
      table.smokingArea ? 1 : 0,
      table.reservableFrom ?? "",
      table.reservableTo ?? "",
    ].join("|");

    const batchTables = groupedTables.get(key) ?? [];
    batchTables.push(table);
    groupedTables.set(key, batchTables);
  }

  return [...groupedTables.values()]
    .map((batchTables) => ({
      placement,
      tableIds: batchTables.map((table) => table.id),
      tableCount: batchTables.length,
      maxGuests: batchTables[0].maxGuests,
      minGuests: batchTables[0].minGuests,
      smokingArea: batchTables[0].smokingArea,
      reservableFrom: batchTables[0].reservableFrom,
      reservableTo: batchTables[0].reservableTo,
      isRegularTimes: batchTables[0].reservableFrom == null && batchTables[0].reservableTo == null,
    }))
    .sort((left, right) => left.tableIds[0].localeCompare(right.tableIds[0]));
}