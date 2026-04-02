import { useEffect, useState } from "react";
import { useToast } from "@/contexts/ToastContext";
import { deleteMenuSection } from "@/services/menuService";
import type { MenuItemDto, MenuSectionDto } from "@/types";
import { readManageTabError } from "../manageTabUtils";
import MenuItemRow, { type EditableMenuItemRow } from "./MenuItemRow";
import MenuNameField from "./MenuNameField";
import styles from "./MenuItemSectionContent.module.scss";

type MenuItemSectionContentProps = {
  menuId: string;
  section: MenuSectionDto | null;
  isCreatingSection: boolean;
  onAutoSaveSectionName: (name: string) => Promise<string>;
  onSaveItems: (sectionId: string, payload: { id?: string | null; name: string; price: number }[]) => Promise<MenuItemDto[]>;
  onSectionDeleted: (sectionId: string) => Promise<void>;
};

export default function MenuItemSectionContent({
  menuId,
  section,
  isCreatingSection,
  onAutoSaveSectionName,
  onSaveItems,
  onSectionDeleted,
}: MenuItemSectionContentProps) {
  const { addToast } = useToast();
  const [rows, setRows] = useState<EditableMenuItemRow[]>([]);
  const [isDeleting, setIsDeleting] = useState(false);
  const [isSaving, setIsSaving] = useState(false);

  useEffect(() => {
    if (!section) {
      setRows([createBlankRow()]);
      return;
    }

    const mappedRows = section.items.length > 0 ? section.items.map(mapItemToRow) : [createBlankRow()];
    setRows(mappedRows);
  }, [section]);

  async function handleSave() {
    if (!section) {
      addToast("error", "Wait for the section name to save before saving menu items.");
      return;
    }

    const normalizedRows = rows
      .map((row) => ({
        id: row.id ?? null,
        name: row.name.trim(),
        price: Number.parseFloat(row.price),
      }))
      .filter((row) => row.name.length > 0);

    if (normalizedRows.length === 0) {
      addToast("error", "Add at least one menu item before saving.");
      return;
    }

    if (normalizedRows.some((row) => Number.isNaN(row.price))) {
      addToast("error", "Each saved menu item needs a valid price.");
      return;
    }

    setIsSaving(true);

    try {
      const savedItems = await onSaveItems(section.id, normalizedRows);
      setRows(savedItems.length > 0 ? savedItems.map(mapItemToRow) : [createBlankRow()]);
      addToast("success", "Section items saved.");
    } catch (error) {
      addToast("error", readManageTabError(error));
    } finally {
      setIsSaving(false);
    }
  }

  async function handleDeleteSection() {
    if (!section) {
      addToast("error", "Wait for the section to be created before deleting it.");
      return;
    }

    setIsDeleting(true);

    try {
      await deleteMenuSection(menuId, section.id);
      addToast("success", "Section removed.");
      await onSectionDeleted(section.id);
    } catch (error) {
      addToast("error", readManageTabError(error));
    } finally {
      setIsDeleting(false);
    }
  }

  return (
    <section className={styles.panel}>
      <MenuNameField
        key={section?.id ?? `create-section-${menuId}`}
        label="Section name"
        placeholder="Type a section name"
        initialValue={section?.name ?? ""}
        autoFocus={isCreatingSection}
        onAutoSave={onAutoSaveSectionName}
      />

      <div className={styles.rows}>
        {rows.map((row) => (
          <MenuItemRow
            key={row.clientId}
            menuId={menuId}
            row={row}
            onChange={(nextRow) => {
              setRows((currentRows) => currentRows.map((candidate) => candidate.clientId === row.clientId ? nextRow : candidate));
            }}
          />
        ))}
      </div>

      <div className={styles.actions}>
        <button type="button" className={styles.secondaryButton} onClick={() => setRows((currentRows) => [...currentRows, createBlankRow()])}>
          Add item
        </button>
        <div className={styles.primaryActions}>
          <button type="button" className={styles.dangerButton} disabled={!section || isDeleting} onClick={() => void handleDeleteSection()}>
            {isDeleting ? "Removing..." : "Remove Section"}
          </button>
          <button type="button" className={styles.saveButton} disabled={!section || isSaving} onClick={() => void handleSave()}>
            {isSaving ? "Saving..." : "Save"}
          </button>
        </div>
      </div>
    </section>
  );
}

function mapItemToRow(item: MenuItemDto): EditableMenuItemRow {
  return {
    clientId: item.id,
    id: item.id,
    name: item.name,
    price: item.price.toString(),
  };
}

function createBlankRow(): EditableMenuItemRow {
  return {
    clientId: crypto.randomUUID(),
    id: null,
    name: "",
    price: "",
  };
}