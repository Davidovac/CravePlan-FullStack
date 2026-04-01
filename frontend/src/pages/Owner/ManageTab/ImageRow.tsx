import type { ChangeEvent } from "react";
import { useEffect, useRef, useState } from "react";
import { useToast } from "@/contexts/ToastContext";
import { deleteRestaurantImage, uploadRestaurantImage } from "@/services/restaurantService";
import { readManageTabError, resolveRestaurantImageUrl } from "./manageTabUtils";
import styles from "./ImageRow.module.scss";

type ImageRowProps = {
  restaurantId: string | null;
  images: string[];
  thumbnail: string | null;
  onImagesChange: (images: string[]) => void;
  onThumbnailChange: (thumbnail: string | null) => void;
  disabled?: boolean;
};

export default function ImageRow({
  restaurantId,
  images,
  thumbnail,
  onImagesChange,
  onThumbnailChange,
  disabled = false,
}: ImageRowProps) {
  const { addToast } = useToast();
  const fileInputRef = useRef<HTMLInputElement | null>(null);
  const scrollerRef = useRef<HTMLDivElement | null>(null);
  const [canScrollPrev, setCanScrollPrev] = useState(false);
  const [canScrollNext, setCanScrollNext] = useState(false);
  const [isUploading, setIsUploading] = useState(false);
  const [pendingDeletionUrl, setPendingDeletionUrl] = useState<string | null>(null);

  useEffect(() => {
    function updateScrollState() {
      const element = scrollerRef.current;
      if (!element) {
        return;
      }

      setCanScrollPrev(element.scrollLeft > 0);
      setCanScrollNext(element.scrollLeft + element.clientWidth < element.scrollWidth - 1);
    }

    updateScrollState();
    const element = scrollerRef.current;
    element?.addEventListener("scroll", updateScrollState);
    window.addEventListener("resize", updateScrollState);

    return () => {
      element?.removeEventListener("scroll", updateScrollState);
      window.removeEventListener("resize", updateScrollState);
    };
  }, [images.length]);

  function handleAddTileClick() {
    if (disabled || !restaurantId) {
      addToast("error", "Save the restaurant before uploading images.");
      return;
    }

    fileInputRef.current?.click();
  }

  async function handleFileChange(event: ChangeEvent<HTMLInputElement>) {
    const file = event.target.files?.[0];
    if (!file || !restaurantId) {
      return;
    }

    setIsUploading(true);

    try {
      const { imageUrl } = await uploadRestaurantImage(restaurantId, file);
      onImagesChange([...images, imageUrl]);
      addToast("success", "Image uploaded.");
    } catch (error) {
      addToast("error", readManageTabError(error));
    } finally {
      event.target.value = "";
      setIsUploading(false);
    }
  }

  async function handleDelete(imageUrl: string) {
    if (!restaurantId) {
      return;
    }

    setPendingDeletionUrl(imageUrl);

    try {
      await deleteRestaurantImage(restaurantId, imageUrl);
      const nextImages = images.filter((existingImage) => existingImage !== imageUrl);
      onImagesChange(nextImages);

      if (thumbnail === imageUrl) {
        onThumbnailChange(null);
        addToast("success", "Image removed. Choose a new thumbnail.");
      } else {
        addToast("success", "Image removed.");
      }
    } catch (error) {
      addToast("error", readManageTabError(error));
    } finally {
      setPendingDeletionUrl(null);
    }
  }

  function scrollBy(offset: number) {
    scrollerRef.current?.scrollBy({ left: offset, behavior: "smooth" });
  }

  return (
    <div className={styles.wrapper}>
      <div className={styles.header}>
        <h3>Images</h3>
        <div className={styles.imagesLinkLine}></div>
        <div className={styles.sliderControls}>
          <button type="button" className={styles.sliderButton} disabled={!canScrollPrev} onClick={() => scrollBy(-160)}>
            Prev
          </button>
          <button type="button" className={styles.sliderButton} disabled={!canScrollNext} onClick={() => scrollBy(160)}>
            Next
          </button>
        </div>
      </div>

      <input
        ref={fileInputRef}
        className={styles.hiddenInput}
        type="file"
        accept=".jpg,.jpeg,.png,.webp"
        onChange={handleFileChange}
      />

      <div ref={scrollerRef} className={styles.scroller}>
        <button type="button" className={styles.addTile} disabled={disabled || isUploading} onClick={handleAddTileClick}
          title={disabled ? "Save the restaurant before uploading images" : ""}>
          <span className={styles.plus}>{isUploading ? "..." : "+"}</span>
          <span className={styles.addLabel}>Add image</span>
        </button>

        {images.map((imageUrl) => {
          const resolvedImageUrl = resolveRestaurantImageUrl(imageUrl);
          const isSelected = thumbnail === imageUrl;
          const isDeleting = pendingDeletionUrl === imageUrl;

          return (
            <div key={imageUrl} className={[styles.tile, isSelected ? styles.selected : ""].filter(Boolean).join(" ")}
                title={isSelected ? "Thumbnail" : "Click to set as thumbnail"}>
              <button type="button" className={styles.imageButton}
               onClick={() => onThumbnailChange(imageUrl)}> 
               {resolvedImageUrl ? <img src={resolvedImageUrl} alt="Restaurant" /> : null}
              </button>
              <button
                type="button"
                className={styles.removeButton}
                title="Remove"
                disabled={isDeleting}
                onClick={() => void handleDelete(imageUrl)}
              >
                ×
              </button>
            </div>
          );
        })}
      </div>
    </div>
  );
}
