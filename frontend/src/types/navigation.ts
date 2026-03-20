import type { ReactNode } from "react";

export type NavLink = {
  label: string;
  href: string;
  disabled?: boolean;
};

export type UtilityControl = {
  id: string;
  ariaLabel: string;
  icon: ReactNode;
  onClick: () => void;
};
