import { useEffect, useState } from "react";
import { useToast } from "@/contexts/ToastContext";
import { updateSchedule } from "@/services/scheduleService";
import type { UpdateScheduleEntryRequest, UpdateWorkScheduleDto, WorkScheduleDto } from "@/types";
import { readManageTabError } from "../manageTabUtils";
import styles from "./WorkScheduleSection.module.scss";

type WorkScheduleSectionProps = {
  restaurantId: string | null;
  schedule: WorkScheduleDto | null;
  onSaved?: (schedule: WorkScheduleDto) => void;
};

type ScheduleEntryFormState = {
  entryId: string;
  dayOfWeek: number;
  dayName: string;
  isDayOff: boolean;
  openTime: string;
  closeTime: string;
};

const orderedDays = [1, 2, 3, 4, 5, 6, 0];

export default function WorkScheduleSection({ restaurantId, schedule, onSaved }: WorkScheduleSectionProps) {
  const { addToast } = useToast();
  const [entries, setEntries] = useState<ScheduleEntryFormState[]>(() => buildEntries(schedule));
  const [announcement, setAnnouncement] = useState(schedule?.announcement ?? "");
  const [validationErrors, setValidationErrors] = useState<Record<string, string>>({});
  const [isSaving, setIsSaving] = useState(false);

  useEffect(() => {
    setEntries(buildEntries(schedule));
    setAnnouncement(schedule?.announcement ?? "");
    setValidationErrors({});
  }, [restaurantId, schedule]);

  async function handleSave() {
    if (!restaurantId || !schedule) {
      addToast("error", "Select a restaurant before saving its work schedule.");
      return;
    }

    const nextErrors = validateEntries(entries);
    setValidationErrors(nextErrors);

    if (Object.keys(nextErrors).length > 0) {
      addToast("error", "Fix the highlighted time range errors before saving.");
      return;
    }

    setIsSaving(true);

    try {
      const updatedSchedule = await updateSchedule(restaurantId, buildUpdatePayload(entries, announcement));
      setEntries(buildEntries(updatedSchedule));
      setAnnouncement(updatedSchedule.announcement ?? "");
      setValidationErrors({});
      addToast("success", "Work schedule saved.");
      onSaved?.(updatedSchedule);
    } catch (error) {
      addToast("error", readManageTabError(error));
    } finally {
      setIsSaving(false);
    }
  }

  if (!restaurantId) {
    return (
      <div className={styles.emptyState}>
        <h3>No restaurant selected</h3>
        <p>Select a restaurant from the sidebar to edit its weekly schedule and announcement.</p>
      </div>
    );
  }

  if (!schedule) {
    return (
      <div className={styles.emptyState}>
        <h3>Work schedule unavailable</h3>
        <p>This restaurant does not have a schedule payload yet.</p>
      </div>
    );
  }

  return (
    <div className={styles.section}>
      <div className={styles.layout}>
        <div className={styles.leftPanel}>
          <div className={styles.grid}>
            <div className={`${styles.headerCell} ${styles.headerDay}`}>Day</div>
            <div className={`${styles.headerCell} ${styles.headerOpen}`}>Open Time</div>
            <div className={`${styles.headerCell} ${styles.headerClose}`}>Close Time</div>
            <div className={`${styles.headerCell} ${styles.headerOff}`}>Is Day Off</div>

            {entries.map((entry) => (
              <EntryRow
                key={entry.entryId}
                entry={entry}
                error={validationErrors[entry.entryId]}
                onDayOffChange={(checked) => {
                  setEntries((currentEntries) => currentEntries.map((currentEntry) => (
                    currentEntry.entryId === entry.entryId
                      ? { ...currentEntry, isDayOff: checked }
                      : currentEntry
                  )));
                  clearValidationError(entry.entryId, setValidationErrors);
                }}
                onTimeChange={(field, value) => {
                  setEntries((currentEntries) => currentEntries.map((currentEntry) => (
                    currentEntry.entryId === entry.entryId
                      ? { ...currentEntry, [field]: value }
                      : currentEntry
                  )));
                  clearValidationError(entry.entryId, setValidationErrors);
                }}
              />
            ))}
          </div>
        </div>

        <div className={styles.rightPanel}>
          <label className={styles.announcementField}>
            <span className={styles.announcementLabel}>Announcement</span>
            <textarea
              className={styles.announcementInput}
              value={announcement}
              maxLength={500}
              onChange={(event) => setAnnouncement(event.target.value)}
            />
            <span className={styles.counter}>{announcement.length} / 500</span>
          </label>
        </div>
      </div>

      <div className={styles.footer}>
        <button type="button" className={styles.saveButton} disabled={isSaving} onClick={() => void handleSave()}>
          {isSaving ? "Saving..." : "Save"}
        </button>
      </div>
    </div>
  );
}

type EntryRowProps = {
  entry: ScheduleEntryFormState;
  error?: string;
  onTimeChange: (field: "openTime" | "closeTime", value: string) => void;
  onDayOffChange: (checked: boolean) => void;
};

function EntryRow({ entry, error, onTimeChange, onDayOffChange }: EntryRowProps) {
  return (
    <>
      <div className={`${styles.cell} ${styles.cellDay}`}>
        <span className={styles.dayLabel}>{entry.dayName}</span>
      </div>
      <div className={`${styles.cell} ${styles.cellOpen}`}>
        <input
          type="time"
          step={60}
          className={styles.timeInput}
          disabled={entry.isDayOff}
          value={entry.openTime}
          onChange={(event) => onTimeChange("openTime", event.target.value)}
        />
      </div>
      <div className={`${styles.cell} ${styles.cellClose}`}>
        <input
          type="time"
          step={60}
          className={styles.timeInput}
          disabled={entry.isDayOff}
          value={entry.closeTime}
          onChange={(event) => onTimeChange("closeTime", event.target.value)}
        />
      </div>
      <label className={`${styles.cell} ${styles.cellOff} ${entry.isDayOff ? styles.cellOffActive : ""}`}>
        <span className={styles.checkboxWrap}>
          <input
            type="checkbox"
            className={styles.checkbox}
            checked={entry.isDayOff}
            onChange={(event) => onDayOffChange(event.target.checked)}
          />
          <span>{entry.isDayOff ? "Closed" : "Open"}</span>
        </span>
      </label>
      {error ? <p className={styles.validationMessage}>{error}</p> : null}
    </>
  );
}

function buildEntries(schedule: WorkScheduleDto | null): ScheduleEntryFormState[] {
  if (!schedule) {
    return orderedDays.map((dayOfWeek) => ({
      entryId: `pending-${dayOfWeek}`,
      dayOfWeek,
      dayName: resolveDayName(dayOfWeek),
      isDayOff: false,
      openTime: "",
      closeTime: "",
    }));
  }

  const entriesByDay = new Map(schedule.entries.map((entry) => [entry.dayOfWeek, entry]));

  return orderedDays.map((dayOfWeek) => {
    const entry = entriesByDay.get(dayOfWeek);

    return {
      entryId: entry?.id ?? `pending-${dayOfWeek}`,
      dayOfWeek,
      dayName: entry?.dayName ?? resolveDayName(dayOfWeek),
      isDayOff: entry?.isDayOff ?? false,
      openTime: toInputTime(entry?.openTime ?? null),
      closeTime: toInputTime(entry?.closeTime ?? null),
    };
  });
}

function validateEntries(entries: ScheduleEntryFormState[]) {
  return entries.reduce<Record<string, string>>((errors, entry) => {
    if (!entry.isDayOff && entry.openTime && entry.closeTime && entry.closeTime <= entry.openTime) {
      errors[entry.entryId] = "Close Time must be after Open Time.";
    }

    return errors;
  }, {});
}

function buildUpdatePayload(entries: ScheduleEntryFormState[], announcement: string): UpdateWorkScheduleDto {
  return {
    announcement: normalizeAnnouncement(announcement),
    entries: entries.map<UpdateScheduleEntryRequest>((entry) => ({
      entryId: entry.entryId,
      isDayOff: entry.isDayOff,
      openTime: entry.isDayOff ? null : toApiTime(entry.openTime),
      closeTime: entry.isDayOff ? null : toApiTime(entry.closeTime),
    })),
  };
}

function toInputTime(value: string | null) {
  return value ? value.slice(0, 5) : "";
}

function toApiTime(value: string) {
  return value ? `${value}:00` : null;
}

function normalizeAnnouncement(value: string) {
  const trimmedValue = value.trim();
  return trimmedValue ? trimmedValue : null;
}

function resolveDayName(dayOfWeek: number) {
  return new Intl.DateTimeFormat("en-US", { weekday: "long", timeZone: "UTC" }).format(new Date(Date.UTC(2024, 0, dayOfWeek === 0 ? 7 : dayOfWeek)));
}

function clearValidationError(entryId: string, setValidationErrors: React.Dispatch<React.SetStateAction<Record<string, string>>>) {
  setValidationErrors((currentErrors) => {
    if (!(entryId in currentErrors)) {
      return currentErrors;
    }

    const nextErrors = { ...currentErrors };
    delete nextErrors[entryId];
    return nextErrors;
  });
}