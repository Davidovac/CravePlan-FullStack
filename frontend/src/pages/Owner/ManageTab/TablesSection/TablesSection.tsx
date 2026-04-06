import { useEffect, useState } from "react";
import { useToast } from "@/contexts/ToastContext";
import { getTables } from "@/services/tableService";
import type { TableBatch, TableDto } from "@/types";
import { readManageTabError } from "../manageTabUtils";
import TableForm from "./TableForm/TableForm";
import TableGroupsAccordion from "./TableGroupsAccordion/TableGroupsAccordion";
import styles from "./TablesSection.module.scss";

type TablesSectionProps = {
  restaurantId: string | null;
  onTablesChanged?: (tables: TableDto[]) => void;
};

export default function TablesSection({ restaurantId, onTablesChanged }: TablesSectionProps) {
  const { addToast } = useToast();
  const [tables, setTables] = useState<TableDto[]>([]);
  const [selectedBatch, setSelectedBatch] = useState<TableBatch | null>(null);
  const [isLoading, setIsLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    let isMounted = true;

    async function loadTables() {
      if (!restaurantId) {
        setTables([]);
        setSelectedBatch(null);
        setError(null);
        setIsLoading(false);
        return;
      }

      setIsLoading(true);
      setError(null);
      setSelectedBatch(null);

      try {
        const result = await getTables(restaurantId);
        if (!isMounted) {
          return;
        }

        setTables(result);
      } catch (loadError) {
        if (!isMounted) {
          return;
        }

        const message = readManageTabError(loadError);
        setError(message);
        addToast("error", message);
      } finally {
        if (isMounted) {
          setIsLoading(false);
        }
      }
    }

    void loadTables();

    return () => {
      isMounted = false;
    };
  }, [addToast, restaurantId]);

  function handleSaved(updatedTables: TableDto[]) {
    setTables(updatedTables);
    setSelectedBatch(null);
    setError(null);
    onTablesChanged?.(updatedTables);
  }

  return (
    <div className={styles.container}>
      <div className={styles.leftPanel}>
        <TableForm
          restaurantId={restaurantId}
          selectedBatch={selectedBatch}
          onSaved={handleSaved}
        />
      </div>

      <div className={styles.rightPanel}>
        {isLoading ? (
          <div className={styles.statePanel}>
            <h3>Loading tables...</h3>
            <p>Fetching table groups for the selected restaurant.</p>
          </div>
        ) : error ? (
          <div className={styles.statePanel}>
            <h3>Unable to load tables</h3>
            <p>{error}</p>
          </div>
        ) : (
          <TableGroupsAccordion
            tables={tables}
            onCardClick={setSelectedBatch}
          />
        )}
      </div>
    </div>
  );
}