import { useEffect, useState } from "react";
import { useToast } from "@/contexts/ToastContext";
import { getMenuDishImages } from "@/services/menuService";
import type { DishImageAssignmentDto, MenuDto } from "@/types";
import { readManageTabError } from "../manageTabUtils";
import DishImageGallery from "./DishImageGallery";
import styles from "./PhotosSectionContent.module.scss";

type PhotosSectionContentProps = {
  menu: MenuDto;
  onTogglePhotosPriority: (photosPriority: boolean) => Promise<void>;
};

export default function PhotosSectionContent({ menu, onTogglePhotosPriority }: PhotosSectionContentProps) {
  const { addToast } = useToast();
  const [assignments, setAssignments] = useState<DishImageAssignmentDto[]>([]);
  const [isLoading, setIsLoading] = useState(false);

  useEffect(() => {
    let isMounted = true;

    async function loadAssignments() {
      setIsLoading(true);

      try {
        const result = await getMenuDishImages(menu.id);
        if (isMounted) {
          setAssignments(result);
        }
      } catch (error) {
        if (isMounted) {
          addToast("error", readManageTabError(error));
        }
      } finally {
        if (isMounted) {
          setIsLoading(false);
        }
      }
    }

    void loadAssignments();

    return () => {
      isMounted = false;
    };
  }, [addToast, menu.id]);

  return (
    <section className={styles.panel}>
      <div className={styles.header}>
        <div>
          <p className={styles.eyebrow}>Photos</p>
          <h3>All dish images for this menu</h3>
        </div>
      </div>

      {isLoading ? <div className={styles.loading}>Loading photos...</div> : <DishImageGallery assignments={assignments} />}

      <label className={styles.checkboxRow}>
        <input
          type="checkbox"
          checked={menu.photosPriority}
          onChange={(event) => {
            void onTogglePhotosPriority(event.target.checked);
          }}
        />
        <span>Show photos before sections</span>
      </label>
    </section>
  );
}