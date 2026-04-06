import { useEffect, useState } from "react";
import { useToast } from "@/contexts/ToastContext";
import { saveTables } from "@/services/tableService";
import type { SaveTableBatchRequest, TableBatch, TableDto } from "@/types";
import { readManageTabError } from "../../manageTabUtils";
import styles from "./TableForm.module.scss";

type TableFormProps = {
  restaurantId: string | null;
  selectedBatch: TableBatch | null;
  onSaved: (tables: TableDto[]) => void;
};

type FormErrors = Partial<Record<"placement" | "tableCount" | "seatOption" | "startTime" | "endTime", string>>;

const SEAT_OPTIONS = ["1", "2", "3", "4", "5-6", "6-7", "6-8", "7-8", "8-10", "10-12"] as const;
const PLACEMENT_OPTIONS = [
  { value: 0, label: "Indoor" },
  { value: 1, label: "Bar" },
  { value: 2, label: "Terrace" },
  { value: 3, label: "Patio" },
  { value: 4, label: "Rooftop" },
  { value: 5, label: "Outdoor" },
  { value: 6, label: "Private room" },
  { value: 7, label: "Lounge" },
] as const;

export default function TableForm({ restaurantId, selectedBatch, onSaved }: TableFormProps) {
  const { addToast } = useToast();
  const [placement, setPlacement] = useState("");
  const [tableCount, setTableCount] = useState("");
  const [seatOption, setSeatOption] = useState("");
  const [smokingArea, setSmokingArea] = useState(false);
  const [isRegularTimes, setIsRegularTimes] = useState(true);
  const [startTime, setStartTime] = useState("");
  const [endTime, setEndTime] = useState("");
  const [errors, setErrors] = useState<FormErrors>({});
  const [isSaving, setIsSaving] = useState(false);

  useEffect(() => {
    if (!restaurantId || !selectedBatch) {
      resetForm();
      return;
    }

    const derivedSeatOption = selectedBatch.minGuests != null
      ? `${selectedBatch.minGuests}-${selectedBatch.maxGuests}`
      : String(selectedBatch.maxGuests);

    setPlacement(String(selectedBatch.placement));
    setTableCount(String(selectedBatch.tableCount));
    setSeatOption(SEAT_OPTIONS.includes(derivedSeatOption as (typeof SEAT_OPTIONS)[number]) ? derivedSeatOption : "");
    setSmokingArea(selectedBatch.smokingArea);
    setIsRegularTimes(selectedBatch.isRegularTimes);
    setStartTime(toInputTime(selectedBatch.reservableFrom));
    setEndTime(toInputTime(selectedBatch.reservableTo));
    setErrors({});
  }, [restaurantId, selectedBatch]);

  async function handleSave() {
    if (!restaurantId) {
      addToast("error", "Select and save a restaurant before managing its tables.");
      return;
    }

    const nextErrors = validateForm({ placement, tableCount, seatOption, isRegularTimes, startTime, endTime });
    setErrors(nextErrors);

    if (Object.keys(nextErrors).length > 0) {
      addToast("error", "Fix the highlighted table form errors before saving.");
      return;
    }

    const payload: SaveTableBatchRequest = {
      batchIds: selectedBatch?.tableIds ?? null,
      tableCount: Number(tableCount),
      placedAt: Number(placement),
      ...parseSeatOption(seatOption),
      smokingArea,
      isRegularTimes,
      reservableFrom: isRegularTimes ? null : toApiTime(startTime),
      reservableTo: isRegularTimes ? null : toApiTime(endTime),
    };

    setIsSaving(true);

    try {
      const updatedTables = await saveTables(restaurantId, payload);
      setErrors({});
      resetForm();
      addToast("success", selectedBatch ? "Table batch updated." : "Table batch saved.");
      onSaved(updatedTables);
    } catch (error) {
      addToast("error", readManageTabError(error));
    } finally {
      setIsSaving(false);
    }
  }

  const controlsDisabled = !restaurantId || isSaving;

  return (
    <div className={styles.form}>
      <div className={styles.header}>
        <p className={styles.kicker}>{selectedBatch ? "Edit batch" : "Create batch"}</p>
        <h3 className={styles.title}>Table settings</h3>
        <p className={styles.description}>
          {restaurantId
            ? "Configure placement, capacity, smoking rules, and reservable hours for a table batch."
            : "Save a restaurant first, then configure the tables assigned to it."}
        </p>
      </div>

      <div className={styles.fields}>
        <label className={styles.field}>
          <span className={styles.label}>Select a place</span>
          <select
            className={styles.select}
            value={placement}
            disabled={controlsDisabled}
            onChange={(event) => setPlacement(event.target.value)}
          >
            <option value="">Choose placement</option>
            {PLACEMENT_OPTIONS.map((option) => (
              <option key={option.value} value={option.value}>{option.label}</option>
            ))}
          </select>
          {errors.placement ? <span className={styles.errorText}>{errors.placement}</span> : null}
        </label>

        <label className={styles.field}>
          <span className={styles.label}>Enter the tables count</span>
          <input
            className={styles.input}
            type="number"
            min={1}
            step={1}
            inputMode="numeric"
            value={tableCount}
            disabled={controlsDisabled}
            onChange={(event) => setTableCount(event.target.value)}
          />
          {errors.tableCount ? <span className={styles.errorText}>{errors.tableCount}</span> : null}
        </label>

        <label className={styles.field}>
          <span className={styles.label}>Choose the seats count</span>
          <select
            className={styles.select}
            value={seatOption}
            disabled={controlsDisabled}
            onChange={(event) => setSeatOption(event.target.value)}
          >
            <option value="">Choose seats</option>
            {SEAT_OPTIONS.map((option) => (
              <option key={option} value={option}>{option}</option>
            ))}
          </select>
          {errors.seatOption ? <span className={styles.errorText}>{errors.seatOption}</span> : null}
        </label>

        <label className={`${styles.checkboxField} ${styles.checkboxCard}`}>
          <span className={styles.checkboxCopy}>
            <span className={styles.label}>Smoking area?</span>
            <span className={styles.meta}>Mark this batch if the surrounding seating area permits smoking.</span>
          </span>
          <input
            className={styles.checkbox}
            type="checkbox"
            checked={smokingArea}
            disabled={controlsDisabled}
            onChange={(event) => setSmokingArea(event.target.checked)}
          />
        </label>

        <label className={`${styles.checkboxField} ${styles.checkboxCard}`}>
          <span className={styles.checkboxCopy}>
            <span className={styles.label}>Regular times?</span>
            <span className={styles.meta}>Keep tables bookable during the restaurant's normal working hours.</span>
          </span>
          <input
            className={styles.checkbox}
            type="checkbox"
            checked={isRegularTimes}
            disabled={controlsDisabled}
            onChange={(event) => {
              setIsRegularTimes(event.target.checked);
              setErrors((currentErrors) => {
                const nextErrors = { ...currentErrors };
                delete nextErrors.startTime;
                delete nextErrors.endTime;
                return nextErrors;
              });
            }}
          />
        </label>

        <div className={styles.timeGrid}>
          <label className={styles.field}>
            <span className={styles.label}>Open from</span>
            <input
              className={styles.input}
              type="time"
              step={60}
              value={startTime}
              disabled={controlsDisabled || isRegularTimes}
              onChange={(event) => setStartTime(event.target.value)}
            />
            {errors.startTime ? <span className={styles.errorText}>{errors.startTime}</span> : null}
          </label>

          <label className={styles.field}>
            <span className={styles.label}>Close at</span>
            <input
              className={styles.input}
              type="time"
              step={60}
              value={endTime}
              disabled={controlsDisabled || isRegularTimes}
              onChange={(event) => setEndTime(event.target.value)}
            />
            {errors.endTime ? <span className={styles.errorText}>{errors.endTime}</span> : null}
          </label>
        </div>
      </div>

      <div className={styles.footer}>
        <button
          type="button"
          className={styles.saveButton}
          disabled={controlsDisabled}
          onClick={() => void handleSave()}
        >
          {isSaving ? "Saving..." : "Save"}
        </button>
      </div>
    </div>
  );

  function resetForm() {
    setPlacement("");
    setTableCount("");
    setSeatOption("");
    setSmokingArea(false);
    setIsRegularTimes(true);
    setStartTime("");
    setEndTime("");
    setErrors({});
  }
}

function parseSeatOption(option: string) {
  if (option.includes("-")) {
    const [minGuests, maxGuests] = option.split("-").map(Number);
    return { maxGuests, minGuests };
  }

  return { maxGuests: Number(option), minGuests: null };
}

function validateForm({
  placement,
  tableCount,
  seatOption,
  isRegularTimes,
  startTime,
  endTime,
}: {
  placement: string;
  tableCount: string;
  seatOption: string;
  isRegularTimes: boolean;
  startTime: string;
  endTime: string;
}): FormErrors {
  const nextErrors: FormErrors = {};
  const parsedTableCount = Number(tableCount);

  if (!placement) {
    nextErrors.placement = "Select a place before saving.";
  }

  if (!tableCount || !Number.isInteger(parsedTableCount) || parsedTableCount < 1) {
    nextErrors.tableCount = "Must be at least 1.";
  }

  if (!seatOption) {
    nextErrors.seatOption = "Choose a seats configuration.";
  }

  if (!isRegularTimes) {
    if (!startTime) {
      nextErrors.startTime = "Enter a start time.";
    }

    if (!endTime) {
      nextErrors.endTime = "Enter an end time.";
    }

    if (startTime && endTime && endTime <= startTime) {
      nextErrors.endTime = "End time must be after start time.";
    }
  }

  return nextErrors;
}

function toInputTime(value: string | null) {
  return value ? value.slice(0, 5) : "";
}

function toApiTime(value: string) {
  return value ? `${value}:00` : null;
}