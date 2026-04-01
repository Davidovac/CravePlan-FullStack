import { useId } from "react";
import styles from "./ToggleSwitch.module.scss";

type ToggleSwitchProps = {
  checked: boolean;
  onChange: (value: boolean) => void;
  disabled?: boolean;
  label?: string;
};

export default function ToggleSwitch({ checked, onChange, disabled = false, label }: ToggleSwitchProps) {
  const id = useId();

  return (
    <label className={styles.wrapper} htmlFor={id}>
      {label ? <span className={styles.label}>{label}</span> : null}
      <span className={styles.control}>
        <input
          id={id}
          className={styles.input}
          type="checkbox"
          checked={checked}
          disabled={disabled}
          onChange={(event) => onChange(event.target.checked)}
        />
        <span className={styles.track} aria-hidden="true">
          <span className={styles.knob} />
        </span>
      </span>
    </label>
  );
}
