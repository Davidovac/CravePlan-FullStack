import type { FormEvent } from "react";
import styles from "./SearchBar.module.scss";

type SearchBarProps = {
  value: string;
  onChange: (value: string) => void;
  onSubmit: (query: string) => void;
  placeholder?: string;
  disabled?: boolean;
};

export default function SearchBar({
  value,
  onChange,
  onSubmit,
  placeholder = "What are you craving tonight?",
  disabled = false,
}: SearchBarProps) {
  const handleSubmit = (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault();
    onSubmit(value.trim());
  };

  return (
    <form className={styles.wrapper} onSubmit={handleSubmit} role="search" aria-label="Restaurant search">
      <input
        className={styles.input}
        type="text"
        value={value}
        onChange={(event) => onChange(event.target.value)}
        placeholder={placeholder}
        disabled={disabled}
        aria-label="Search restaurants"
      />
      <button className={styles.submitButton} type="submit" disabled={disabled} aria-label="Submit search">
        <svg aria-hidden="true" viewBox="0 0 24 24" width="20" height="20" fill="none">
          <circle cx="11" cy="11" r="6.5" stroke="currentColor" strokeWidth="1.8" />
          <path d="m16 16 5 5" stroke="currentColor" strokeWidth="1.8" strokeLinecap="round" />
        </svg>
        <span className={styles.submitText}>Search</span>
      </button>
    </form>
  );
}
