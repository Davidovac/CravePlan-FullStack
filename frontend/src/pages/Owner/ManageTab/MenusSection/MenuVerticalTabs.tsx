import type { MenuDto } from "@/types";
import styles from "./MenuVerticalTabs.module.scss";

type MenuVerticalTabsProps = {
  menus: MenuDto[];
  selectedMenuId: string | null;
  isCreatingMenu: boolean;
  canCreateMenu: boolean;
  onSelectMenu: (menuId: string) => void;
  onCreateMenu: () => void;
};

export default function MenuVerticalTabs({
  menus,
  selectedMenuId,
  isCreatingMenu,
  canCreateMenu,
  onSelectMenu,
  onCreateMenu,
}: MenuVerticalTabsProps) {
  return (
    <aside className={styles.sidebar}>
      <div className={styles.header}>
        <p className={styles.eyebrow}>Menus</p>
        <span className={styles.count}>{menus.length}</span>
      </div>

      <div className={styles.stack}>
        {menus.map((menu) => (
          <button
            key={menu.id}
            type="button"
            className={[styles.tab, selectedMenuId === menu.id ? styles.active : ""].filter(Boolean).join(" ")}
            onClick={() => onSelectMenu(menu.id)}
          >
            <span>{menu.name}</span>
          </button>
        ))}

        {canCreateMenu ? (
          <button
            type="button"
            className={[styles.tab, styles.plusTab, isCreatingMenu ? styles.active : ""].filter(Boolean).join(" ")}
            onClick={onCreateMenu}
          >
            <span>+</span>
          </button>
        ) : null}
      </div>
    </aside>
  );
}