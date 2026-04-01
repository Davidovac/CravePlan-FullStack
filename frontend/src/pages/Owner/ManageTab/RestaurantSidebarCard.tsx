import type { RestaurantDetailDto } from "@/types";
import { resolveRestaurantImageUrl } from "./manageTabUtils";
import styles from "./RestaurantSidebarCard.module.scss";

type RestaurantSidebarCardProps = {
  restaurant: RestaurantDetailDto;
  isSelected: boolean;
  onClick: () => void;
  toneIndex: number;
};

const toneClasses = [styles.tone0, styles.tone1, styles.tone2, styles.tone3];

export default function RestaurantSidebarCard({ restaurant, isSelected, onClick, toneIndex }: RestaurantSidebarCardProps) {
  const imageUrl = resolveRestaurantImageUrl(restaurant.thumbnail ?? restaurant.images[0] ?? null);
  const address = [restaurant.address.streetAndNumber, restaurant.address.city].filter(Boolean).join(", ");
  const toneClass = toneClasses[toneIndex % toneClasses.length];

  return (
    <button
      type="button"
      className={[styles.card, toneClass, isSelected ? styles.selected : ""].filter(Boolean).join(" ")}
      onClick={onClick}
      aria-pressed={isSelected}
    >
      {imageUrl ? (
        <img className={styles.thumbnail} src={imageUrl} alt="" />
      ) : (
        <div className={styles.fallbackThumbnail} aria-hidden="true">
          {restaurant.name.charAt(0).toUpperCase() || "R"}
        </div>
      )}
      <div className={styles.body}>
        <h3>{restaurant.name}</h3>
        <p>{address || "Address not set"}</p>
      </div>
    </button>
  );
}
