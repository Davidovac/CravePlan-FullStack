import { useRef, useState } from "react";
import { useToast } from "@/contexts/ToastContext";
import { uploadDishImage } from "@/services/menuService";
import { readManageTabError } from "../manageTabUtils";
import styles from "./MenuItemRow.module.scss";

export type EditableMenuItemRow = {
  clientId: string;
  id?: string | null;
  name: string;
  price: string;
};

type MenuItemRowProps = {
  menuId: string;
  row: EditableMenuItemRow;
  onChange: (nextRow: EditableMenuItemRow) => void;
};

export default function MenuItemRow({ menuId, row, onChange }: MenuItemRowProps) {
  const { addToast } = useToast();
  const fileInputRef = useRef<HTMLInputElement | null>(null);
  const [isUploading, setIsUploading] = useState(false);

  async function handleFileSelected(file: File) {
    if (!row.id) {
      addToast("error", "Save the section items before uploading a dish photo.");
      return;
    }

    setIsUploading(true);

    try {
      await uploadDishImage(menuId, row.id, file);
      addToast("success", "Dish image uploaded.");
    } catch (error) {
      addToast("error", readManageTabError(error));
    } finally {
      setIsUploading(false);
    }
  }

  return (
    <div className={styles.row}>
      <label className={styles.field}>
        <span>Item</span>
        <input value={row.name} onChange={(event) => onChange({ ...row, name: event.target.value })} />
      </label>

      <label className={`${styles.field} ${styles.priceField}`}>
        <span>Price</span>
        <input
          inputMode="decimal"
          value={row.price}
          onChange={(event) => onChange({ ...row, price: event.target.value })}
        />
      </label>

      <input
        ref={fileInputRef}
        className={styles.hiddenInput}
        type="file"
        accept=".jpg,.jpeg,.png,.webp"
        onChange={(event) => {
          const file = event.target.files?.[0];
          if (file) {
            void handleFileSelected(file);
          }
          event.target.value = "";
        }}
      />

      <button
        type="button"
        className={styles.uploadButton}
        disabled={!row.id || isUploading}
        title={!row.id ? "Save items before uploading photos" : undefined}
        onClick={() => fileInputRef.current?.click()}
      >
        {isUploading ? "Uploading..." : "+ add photo"}
      </button>
    </div>
  );
}