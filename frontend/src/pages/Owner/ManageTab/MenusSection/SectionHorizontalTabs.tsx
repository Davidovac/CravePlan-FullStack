import { useRef } from "react";
import type { MenuSectionDto } from "@/types";
import styles from "./SectionHorizontalTabs.module.scss";

type SectionHorizontalTabsProps = {
  sections: MenuSectionDto[];
  activeSectionKey: string | "photos" | null;
  isCreatingSection: boolean;
  onSelectSection: (sectionKey: string | "photos") => void;
  onCreateSection: () => void;
  onReorderSections: (sectionIds: string[]) => void;
};

export default function SectionHorizontalTabs({
  sections,
  activeSectionKey,
  isCreatingSection,
  onSelectSection,
  onCreateSection,
  onReorderSections,
}: SectionHorizontalTabsProps) {
  const orderedSections = [...sections].sort((left, right) => left.priorityNumber - right.priorityNumber || left.name.localeCompare(right.name));
  const draggedSectionIdRef = useRef<string | null>(null);

  function handleDrop(targetSectionId: string) {
    if (!draggedSectionIdRef.current || draggedSectionIdRef.current === targetSectionId) {
      draggedSectionIdRef.current = null;
      return;
    }

    const nextOrder = [...orderedSections];
    const draggedIndex = nextOrder.findIndex((section) => section.id === draggedSectionIdRef.current);
    const targetIndex = nextOrder.findIndex((section) => section.id === targetSectionId);
    if (draggedIndex < 0 || targetIndex < 0) {
      draggedSectionIdRef.current = null;
      return;
    }

    const [draggedSection] = nextOrder.splice(draggedIndex, 1);
    nextOrder.splice(targetIndex, 0, draggedSection);
    draggedSectionIdRef.current = null;
    onReorderSections(nextOrder.map((section) => section.id));
  }

  return (
    <div className={styles.bar}>
      <button
        type="button"
        className={[styles.tab, styles.photosTab, activeSectionKey === "photos" ? styles.active : ""].filter(Boolean).join(" ")}
        onClick={() => onSelectSection("photos")}
      >
        Photos
      </button>

      <div className={styles.scrollRow}>
        {orderedSections.map((section) => (
          <button
            key={section.id}
            type="button"
            draggable
            className={[styles.tab, activeSectionKey === section.id ? styles.active : ""].filter(Boolean).join(" ")}
            onClick={() => onSelectSection(section.id)}
            onDragStart={() => {
              draggedSectionIdRef.current = section.id;
            }}
            onDragOver={(event) => {
              event.preventDefault();
            }}
            onDrop={() => handleDrop(section.id)}
          >
            {section.name}
          </button>
        ))}

        <button
          type="button"
          className={[styles.tab, styles.plusTab, isCreatingSection ? styles.active : ""].filter(Boolean).join(" ")}
          onClick={onCreateSection}
        >
          +
        </button>
      </div>
    </div>
  );
}