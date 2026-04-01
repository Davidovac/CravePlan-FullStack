import { useDeferredValue, useEffect, useState } from "react";
import { useToast } from "@/contexts/ToastContext";
import { getTagsByType, getTagTypes } from "@/services/tagService";
import type { RestaurantTagDto, TagDto, TagTypeDto, UpdateCustomTagDto } from "@/types";
import { readManageTabError } from "./manageTabUtils";
import TagChip from "./TagChip";
import styles from "./TagManager.module.scss";

type TagManagerProps = {
  initialTags: RestaurantTagDto[];
  onTagsChange: (value: { tagIds: string[]; customTags: UpdateCustomTagDto[] }) => void;
};

export default function TagManager({ initialTags, onTagsChange }: TagManagerProps) {
  const { addToast } = useToast();
  const [chips, setChips] = useState<RestaurantTagDto[]>(initialTags);
  const [tagTypes, setTagTypes] = useState<TagTypeDto[]>([]);
  const [selectedTagTypeId, setSelectedTagTypeId] = useState("");
  const [availableTags, setAvailableTags] = useState<TagDto[]>([]);
  const [selectedTagIds, setSelectedTagIds] = useState<string[]>([]);
  const [searchQuery, setSearchQuery] = useState("");
  const [customValue, setCustomValue] = useState("");
  const deferredSearchQuery = useDeferredValue(searchQuery);

  useEffect(() => {
    setChips(initialTags);
  }, [initialTags]);

  useEffect(() => {
    void loadTagTypes();
  }, []);

  useEffect(() => {
    const tagIds = chips.flatMap((tag) => (tag.tagId ? [tag.tagId] : []));
    const customTags = chips.flatMap((tag) => {
      if (!tag.tagId && tag.customValue) {
        return [{ tagTypeId: tag.tagTypeId, value: tag.customValue }];
      }

      return [];
    });

    onTagsChange({ tagIds, customTags });
  }, [chips]);

  useEffect(() => {
    const selectedType = tagTypes.find((tagType) => tagType.id === selectedTagTypeId);
    if (!selectedType || isCustomTagType(selectedType)) {
      setAvailableTags([]);
      setSelectedTagIds([]);
      return;
    }

    void loadTags(selectedType.id);
  }, [selectedTagTypeId, tagTypes]);

  async function loadTagTypes() {
    try {
      const result = await getTagTypes();
      setTagTypes(result);
      setSelectedTagTypeId((currentTagTypeId) => currentTagTypeId || result[0]?.id || "");
    } catch (error) {
      addToast("error", readManageTabError(error));
    }
  }

  async function loadTags(tagTypeId: string) {
    try {
      const result = await getTagsByType(tagTypeId);
      setAvailableTags(result);
    } catch (error) {
      addToast("error", readManageTabError(error));
    }
  }

  const selectedTagType = tagTypes.find((tagType) => tagType.id === selectedTagTypeId) ?? null;
  const filteredTags = availableTags.filter((tag) => tag.name.toLowerCase().includes(deferredSearchQuery.trim().toLowerCase()));

  function toggleTagSelection(tagId: string) {
    setSelectedTagIds((currentTagIds) => (
      currentTagIds.includes(tagId)
        ? currentTagIds.filter((currentTagId) => currentTagId !== tagId)
        : [...currentTagIds, tagId]
    ));
  }

  function handleAdd() {
    if (!selectedTagType) {
      addToast("error", "Select a tag type first.");
      return;
    }

    if (isCustomTagType(selectedTagType)) {
      const nextValue = customValue.trim();
      if (!nextValue) {
        addToast("error", "Enter a custom tag value.");
        return;
      }

      const nextChip: RestaurantTagDto = {
        tagId: null,
        tagName: null,
        tagTypeId: selectedTagType.id,
        tagTypeName: selectedTagType.name,
        customValue: nextValue,
      };

      setChips((currentChips) => addUniqueTags(currentChips, [nextChip]));
      setCustomValue("");
      return;
    }

    if (selectedTagIds.length === 0) {
      addToast("error", "Pick at least one tag to add.");
      return;
    }

    const nextChips = availableTags
      .filter((tag) => selectedTagIds.includes(tag.id))
      .map<RestaurantTagDto>((tag) => ({
        tagId: tag.id,
        tagName: tag.name,
        tagTypeId: tag.tagTypeId,
        tagTypeName: tag.tagTypeName ?? selectedTagType.name,
        customValue: null,
      }));

    setChips((currentChips) => addUniqueTags(currentChips, nextChips));
    setSelectedTagIds([]);
    setSearchQuery("");
  }

  return (
    <div className={styles.wrapper}>
      <div className={styles.addRow}>
        <select value={selectedTagTypeId} onChange={(event) => setSelectedTagTypeId(event.target.value)}>
          {tagTypes.map((tagType) => (
            <option key={tagType.id} value={tagType.id}>
              {tagType.name}
            </option>
          ))}
        </select>

        {selectedTagType && isCustomTagType(selectedTagType) ? (
          <input
            type="text"
            placeholder="Enter a custom tag"
            value={customValue}
            onChange={(event) => setCustomValue(event.target.value)}
          />
        ) : (
          <div className={styles.multiSelect}>
            <input
              type="search"
              placeholder="Search tags"
              value={searchQuery}
              onChange={(event) => setSearchQuery(event.target.value)}
            />
            <div className={styles.tagList}>
              {filteredTags.map((tag) => (
                <label key={tag.id} className={styles.tagOption}>
                  <input
                    type="checkbox"
                    checked={selectedTagIds.includes(tag.id)}
                    onChange={() => toggleTagSelection(tag.id)}
                  />
                  <span>{tag.name}</span>
                </label>
              ))}
            </div>
          </div>
        )}

        <button type="button" className={styles.addButton} onClick={handleAdd}>
          Add
        </button>
      </div>

      <div className={styles.chipRow}>
        {chips.map((tag) => (
          <TagChip key={buildTagKey(tag)} tag={tag} onRemove={(tagToRemove) => setChips((currentChips) => currentChips.filter((chip) => buildTagKey(chip) !== buildTagKey(tagToRemove)))} />
        ))}
      </div>
    </div>
  );
}

function isCustomTagType(tagType: TagTypeDto) {
  return tagType.name.trim().toLowerCase() === "custom";
}

function buildTagKey(tag: RestaurantTagDto) {
  return tag.tagId ?? `${tag.tagTypeId}:${tag.customValue?.trim().toLowerCase() ?? ""}`;
}

function addUniqueTags(existingTags: RestaurantTagDto[], nextTags: RestaurantTagDto[]) {
  const seenKeys = new Set(existingTags.map(buildTagKey));
  const uniqueTags = [...existingTags];

  for (const nextTag of nextTags) {
    const tagKey = buildTagKey(nextTag);
    if (!seenKeys.has(tagKey)) {
      seenKeys.add(tagKey);
      uniqueTags.push(nextTag);
    }
  }

  return uniqueTags;
}
