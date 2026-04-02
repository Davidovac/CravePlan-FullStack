import { useEffect, useState } from "react";
import { useToast } from "@/contexts/ToastContext";
import { createRestaurant, publishRestaurant, unpublishRestaurant, updateRestaurant } from "@/services/restaurantService";
import type { RestaurantAddressInputDto, RestaurantDetailDto, UpdateCustomTagDto, UpdateRestaurantDto } from "@/types";
import ImageRow from "./ImageRow";
import TagManager from "./TagManager";
import { readManageTabError } from "./manageTabUtils";
import ToggleSwitch from "./ToggleSwitch";
import styles from "./RestaurantDetailsSection.module.scss";

type RestaurantDetailsSectionProps = {
  mode: "create" | "edit";
  restaurant: RestaurantDetailDto | null;
  onSaved: (restaurant: RestaurantDetailDto) => void;
};

type RestaurantFormState = {
  name: string;
  phoneNumber: string;
  description: string;
  website: string;
  email: string;
  streetAndNumber: string;
  city: string;
  postalCode: string;
  reservationEnabled: boolean;
  isPublished: boolean;
};

const emptyFormState: RestaurantFormState = {
  name: "",
  phoneNumber: "",
  description: "",
  website: "",
  email: "",
  streetAndNumber: "",
  city: "",
  postalCode: "",
  reservationEnabled: true,
  isPublished: false,
};

const emptyTags: RestaurantDetailDto["tags"] = [];

export default function RestaurantDetailsSection({ mode, restaurant, onSaved }: RestaurantDetailsSectionProps) {
  const { addToast } = useToast();
  const [form, setForm] = useState<RestaurantFormState>(emptyFormState);
  const [images, setImages] = useState<string[]>([]);
  const [thumbnail, setThumbnail] = useState<string | null>(null);
  const [tagIds, setTagIds] = useState<string[]>([]);
  const [customTags, setCustomTags] = useState<UpdateCustomTagDto[]>([]);
  const [isSaving, setIsSaving] = useState(false);
  const [isUpdatingPublishState, setIsUpdatingPublishState] = useState(false);
  const initialTags = mode === "edit" && restaurant ? restaurant.tags : emptyTags;

  useEffect(() => {
    if (mode === "edit" && restaurant) {
      setForm({
        name: restaurant.name,
        phoneNumber: restaurant.phoneNumber,
        description: restaurant.description,
        website: restaurant.website ?? "",
        email: restaurant.email ?? "",
        streetAndNumber: restaurant.address.streetAndNumber,
        city: restaurant.address.city,
        postalCode: restaurant.address.postalCode,
        reservationEnabled: restaurant.reservationEnabled,
        isPublished: restaurant.isPublished,
      });
      setImages(restaurant.images);
      setThumbnail(restaurant.thumbnail);
      setTagIds(restaurant.tags.flatMap((tag) => (tag.tagId ? [tag.tagId] : [])));
      setCustomTags(restaurant.tags.flatMap((tag) => (
        !tag.tagId && tag.customValue
          ? [{ tagTypeId: tag.tagTypeId, value: tag.customValue }]
          : []
      )));
      return;
    }

    setForm(emptyFormState);
    setImages([]);
    setThumbnail(null);
    setTagIds([]);
    setCustomTags([]);
  }, [mode, restaurant]);

  const isCreateMode = mode === "create";

  function handleFieldChange<K extends keyof RestaurantFormState>(field: K, value: RestaurantFormState[K]) {
    setForm((currentForm) => ({ ...currentForm, [field]: value }));
  }

  async function handlePublishToggle(nextValue: boolean) {
    if (!restaurant) {
      addToast("error", "Save the restaurant before changing publish status.");
      return;
    }

    const previousValue = form.isPublished;
    setForm((currentForm) => ({ ...currentForm, isPublished: nextValue }));
    setIsUpdatingPublishState(true);

    try {
      if (nextValue) {
        await publishRestaurant(restaurant.id);
        addToast("success", "Restaurant published.");
      } else {
        await unpublishRestaurant(restaurant.id);
        addToast("success", "Restaurant unpublished.");
      }
    } catch (error) {
      setForm((currentForm) => ({ ...currentForm, isPublished: previousValue }));
      addToast("error", readManageTabError(error));
    } finally {
      setIsUpdatingPublishState(false);
    }
  }

  async function handleSave() {
    setIsSaving(true);

    try {
      if (isCreateMode) {
        const createdRestaurant = await createRestaurant(buildCreatePayload(form, images, thumbnail));
        let nextRestaurant = createdRestaurant;

        if (tagIds.length > 0 || customTags.length > 0) {
          try {
            nextRestaurant = await updateRestaurant(createdRestaurant.id, buildUpdatePayload(form, images, thumbnail, tagIds, customTags));
          } catch (error) {
            addToast("error", `Restaurant created, but tags could not be saved. ${readManageTabError(error)}`);
          }
        }

        addToast("success", "Restaurant created.");
        onSaved(nextRestaurant);
        return;
      }

      if (!restaurant) {
        addToast("error", "Select a restaurant before saving.");
        return;
      }

      const updatedRestaurant = await updateRestaurant(
        restaurant.id,
        buildUpdatePayload(form, images, thumbnail, tagIds, customTags),
      );

      addToast("success", "Restaurant details saved.");
      onSaved(updatedRestaurant);
    } catch (error) {
      addToast("error", readManageTabError(error));
    } finally {
      setIsSaving(false);
    }
  }

  return (
    <div className={styles.section}>
      <div className={styles.sectionHeader}>
        <div>
          <p className={styles.eyebrow}>Section 1</p>
          <h2>{isCreateMode ? "Create restaurant" : form.name || "Restaurant details"}</h2>
        </div>
        <button type="button" className={styles.saveButton} disabled={isSaving} onClick={() => void handleSave()}>
          {isSaving ? "Saving..." : "Save"}
        </button>
      </div>

      <ImageRow
        restaurantId={restaurant?.id ?? null}
        images={images}
        thumbnail={thumbnail}
        onImagesChange={setImages}
        onThumbnailChange={setThumbnail}
        disabled={isCreateMode}
      />

      <div className={styles.fieldsGrid}>
        <label className={styles.field}>
          <span>Name</span>
          <input value={form.name} onChange={(event) => handleFieldChange("name", event.target.value)} />
        </label>
        <label className={styles.field}>
          <span>Phone number</span>
          <input value={form.phoneNumber} onChange={(event) => handleFieldChange("phoneNumber", event.target.value)} />
        </label>
        <label className={`${styles.field} ${styles.fieldWide}`}>
          <span>Description</span>
          <textarea rows={5} value={form.description} onChange={(event) => handleFieldChange("description", event.target.value)} />
        </label>
        <label className={styles.field}>
          <span>Website</span>
          <input value={form.website} onChange={(event) => handleFieldChange("website", event.target.value)} />
        </label>
        <label className={styles.field}>
          <span>Email</span>
          <input value={form.email} onChange={(event) => handleFieldChange("email", event.target.value)} />
        </label>
        <label className={styles.field}>
          <span>Street and number</span>
          <input value={form.streetAndNumber} onChange={(event) => handleFieldChange("streetAndNumber", event.target.value)} />
        </label>
        <label className={styles.field}>
          <span>City</span>
          <input value={form.city} onChange={(event) => handleFieldChange("city", event.target.value)} />
        </label>
        <label className={styles.field}>
          <span>Postal code</span>
          <input value={form.postalCode} onChange={(event) => handleFieldChange("postalCode", event.target.value)} />
        </label>
        <div className={`${styles.field} ${styles.fieldWide}`}>
          <span>Formatted address</span>
          <p>{formatAddressPreview(form)}</p>
        </div>
      </div>

      <div className={styles.toggleGrid}>
        <div className={styles.toggleCard}>
          <ToggleSwitch
            checked={form.isPublished}
            disabled={isCreateMode || isUpdatingPublishState}
            label="Is published"
            onChange={(nextValue) => void handlePublishToggle(nextValue)}
          />
          <p>{isCreateMode ? "Save the restaurant before publishing it." : "This toggle updates immediately."}</p>
        </div>
        <div className={styles.toggleCard}>
          <ToggleSwitch
            checked={form.reservationEnabled}
            label="Reservation enabled"
            onChange={(nextValue) => handleFieldChange("reservationEnabled", nextValue)}
          />
          <p>This setting is stored with the Save button.</p>
        </div>
      </div>

      <div className={styles.tagSection}>
        <div className={styles.subsectionHeader}>
          <h3>Tags</h3>
          <p>Mix searchable standard tags with custom labels.</p>
        </div>
        <TagManager
          initialTags={initialTags}
          onTagsChange={(nextValue) => {
            setTagIds(nextValue.tagIds);
            setCustomTags(nextValue.customTags);
          }}
        />
      </div>
    </div>
  );
}

function buildCreatePayload(form: RestaurantFormState, images: string[], thumbnail: string | null) {
  return {
    name: form.name.trim(),
    phoneNumber: form.phoneNumber.trim(),
    description: form.description.trim(),
    website: normalizeOptionalValue(form.website),
    email: normalizeOptionalValue(form.email),
    images,
    thumbnail,
    reservationEnabled: form.reservationEnabled,
    address: buildAddress(form),
    coordinates: null,
  };
}

function buildUpdatePayload(
  form: RestaurantFormState,
  images: string[],
  thumbnail: string | null,
  tagIds: string[],
  customTags: UpdateCustomTagDto[],
): UpdateRestaurantDto {
  return {
    ...buildCreatePayload(form, images, thumbnail),
    tagIds,
    customTags,
  };
}

function buildAddress(form: RestaurantFormState): RestaurantAddressInputDto {
  return {
    streetAndNumber: form.streetAndNumber.trim(),
    city: form.city.trim(),
    postalCode: form.postalCode.trim(),
  };
}

function normalizeOptionalValue(value: string) {
  const trimmedValue = value.trim();
  return trimmedValue ? trimmedValue : null;
}

function formatAddressPreview(form: RestaurantFormState) {
  const cityPostal = `${form.city.trim()} ${form.postalCode.trim()}`.trim();
  return [form.streetAndNumber.trim(), cityPostal].filter(Boolean).join(", ") || "Address will be formatted automatically.";
}
