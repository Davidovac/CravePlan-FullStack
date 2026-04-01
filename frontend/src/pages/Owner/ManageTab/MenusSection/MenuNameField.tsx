import { useEffect, useRef, useState } from "react";
import { useToast } from "@/contexts/ToastContext";
import { AUTO_SAVE_DELAY_MS } from "@/constants/autoSave";
import { useDebounce } from "@/hooks/useDebounce";
import { readManageTabError } from "../manageTabUtils";
import styles from "./MenuNameField.module.scss";

type MenuNameFieldProps = {
  label: string;
  placeholder: string;
  initialValue: string;
  onAutoSave: (nextValue: string) => Promise<string>;
  autoFocus?: boolean;
};

export default function MenuNameField({ label, placeholder, initialValue, onAutoSave, autoFocus = false }: MenuNameFieldProps) {
  const { addToast } = useToast();
  const [value, setValue] = useState(initialValue);
  const [isSaving, setIsSaving] = useState(false);
  const debouncedValue = useDebounce(value, AUTO_SAVE_DELAY_MS);
  const lastSavedValueRef = useRef(initialValue.trim());

  useEffect(() => {
    setValue(initialValue);
    lastSavedValueRef.current = initialValue.trim();
  }, [initialValue]);

  useEffect(() => {
    const trimmedValue = debouncedValue.trim();
    if (!trimmedValue || trimmedValue === lastSavedValueRef.current) {
      return;
    }

    let cancelled = false;

    async function saveValue() {
      setIsSaving(true);

      try {
        const savedValue = await onAutoSave(trimmedValue);
        if (cancelled) {
          return;
        }

        lastSavedValueRef.current = savedValue.trim();
        setValue(savedValue);
      } catch (error) {
        if (!cancelled) {
          addToast("error", readManageTabError(error));
        }
      } finally {
        if (!cancelled) {
          setIsSaving(false);
        }
      }
    }

    void saveValue();

    return () => {
      cancelled = true;
    };
  }, [addToast, debouncedValue, onAutoSave]);

  return (
    <section className={styles.panel}>
      <label className={styles.field}>
        <span>{label}</span>
        <input
          autoFocus={autoFocus}
          value={value}
          placeholder={placeholder}
          onChange={(event) => setValue(event.target.value)}
        />
      </label>
      <p className={styles.status}>{isSaving ? "Saving..." : "Auto-saves after 1 second of no typing."}</p>
    </section>
  );
}