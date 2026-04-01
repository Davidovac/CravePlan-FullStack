import type { RestaurantTagDto } from "@/types";
import styles from "./TagChip.module.scss";

type TagChipProps = {
  tag: RestaurantTagDto;
  onRemove: (tag: RestaurantTagDto) => void;
};

export default function TagChip({ tag, onRemove }: TagChipProps) {
  return (
    <div className={styles.chip}>
      <span className={styles.label}>{tag.tagTypeName}: {tag.tagName ?? tag.customValue}</span>
      <button type="button" className={styles.removeButton} onClick={() => onRemove(tag)}>
        ×
      </button>
    </div>
  );
}
