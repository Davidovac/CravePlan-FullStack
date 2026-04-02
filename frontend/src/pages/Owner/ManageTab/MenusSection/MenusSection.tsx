import { useEffect, useMemo, useState } from "react";
import { useToast } from "@/contexts/ToastContext";
import { AUTO_SAVE_DELAY_MS } from "@/constants/autoSave";
import {
  createMenu,
  getMenus,
  patchMenu,
  patchMenuSection,
  postMenuSection,
  reorderMenuSections,
  saveMenuItems,
} from "@/services/menuService";
import type { MenuDto, MenuItemDto, MenuSectionDto } from "@/types";
import { readManageTabError } from "../manageTabUtils";
import MenuItemSectionContent from "./MenuItemSectionContent";
import MenuNameField from "./MenuNameField";
import MenuVerticalTabs from "./MenuVerticalTabs";
import PhotosSectionContent from "./PhotosSectionContent";
import SectionHorizontalTabs from "./SectionHorizontalTabs";
import styles from "./MenusSection.module.scss";

type MenusSectionProps = {
  restaurantId: string | null;
  planMaxMenus: number;
};

type ActiveSectionKey = string | "photos" | null;

export default function MenusSection({ restaurantId, planMaxMenus }: MenusSectionProps) {
  const { addToast } = useToast();
  const [menus, setMenus] = useState<MenuDto[]>([]);
  const [selectedMenuId, setSelectedMenuId] = useState<string | null>(null);
  const [activeSectionKey, setActiveSectionKey] = useState<ActiveSectionKey>(null);
  const [isLoading, setIsLoading] = useState(false);
  const [isCreatingMenu, setIsCreatingMenu] = useState(false);
  const [isCreatingSection, setIsCreatingSection] = useState(false);

  useEffect(() => {
    if (!restaurantId) {
      setMenus([]);
      setSelectedMenuId(null);
      setActiveSectionKey(null);
      setIsCreatingMenu(false);
      setIsCreatingSection(false);
      return;
    }

    let isMounted = true;
    const currentRestaurantId = restaurantId;

    async function loadMenus() {
      setIsLoading(true);

      try {
        const result = await getMenus(currentRestaurantId);
        if (!isMounted) {
          return;
        }

        setMenus(sortMenus(result));
        setSelectedMenuId((currentId) => currentId && result.some((menu) => menu.id === currentId)
          ? currentId
          : (result[0]?.id ?? null));
        setActiveSectionKey(null);
        setIsCreatingMenu(false);
        setIsCreatingSection(false);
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

    void loadMenus();

    return () => {
      isMounted = false;
    };
  }, [addToast, restaurantId]);

  const selectedMenu = useMemo(
    () => menus.find((menu) => menu.id === selectedMenuId) ?? null,
    [menus, selectedMenuId],
  );

  const selectedSection = useMemo(() => {
    if (!selectedMenu || !activeSectionKey || activeSectionKey === "photos") {
      return null;
    }

    return selectedMenu.sections.find((section) => section.id === activeSectionKey) ?? null;
  }, [activeSectionKey, selectedMenu]);

  function handleSelectMenu(menuId: string) {
    setSelectedMenuId(menuId);
    setActiveSectionKey(null);
    setIsCreatingMenu(false);
    setIsCreatingSection(false);
  }

  function handleSelectSection(sectionKey: ActiveSectionKey) {
    setActiveSectionKey(sectionKey);
    setIsCreatingMenu(false);
  }

  async function handleCreateMenu(name: string) {
    if (!restaurantId) {
      throw new Error("Restaurant must be saved before menus can be managed.");
    }

    const createdMenu = await createMenu(restaurantId, { name });
    setMenus((currentMenus) => sortMenus([...currentMenus, createdMenu]));
    setSelectedMenuId(createdMenu.id);
    setActiveSectionKey(null);
    setIsCreatingMenu(false);
    setIsCreatingSection(false);
    return createdMenu.name;
  }

  async function handleRenameMenu(name: string) {
    if (!selectedMenuId) {
      return name;
    }

    const updatedMenu = await patchMenu(selectedMenuId, { name });
    replaceMenu(updatedMenu);
    return updatedMenu.name;
  }

  async function handleTogglePhotosPriority(photosPriority: boolean) {
    if (!selectedMenu) {
      return;
    }

    const previousMenu = selectedMenu;
    replaceMenu({ ...selectedMenu, photosPriority });

    try {
      const updatedMenu = await patchMenu(selectedMenu.id, { photosPriority });
      replaceMenu(updatedMenu);
    } catch (error) {
      replaceMenu(previousMenu);
      addToast("error", readManageTabError(error));
    }
  }

  async function handleCreateSection(name: string) {
    if (!selectedMenu) {
      throw new Error("Select a menu before creating a section.");
    }

    const createdSection = await postMenuSection(selectedMenu.id, { name });
    replaceMenu({
      ...selectedMenu,
      sections: sortSections([...selectedMenu.sections, createdSection]),
    });
    setActiveSectionKey(createdSection.id);
    setIsCreatingSection(false);
    return createdSection.name;
  }

  async function handleRenameSection(name: string) {
    if (!selectedSection) {
      return name;
    }

    const updatedSection = await patchMenuSection(selectedSection.id, { name });
    replaceSection(updatedSection);
    return updatedSection.name;
  }

  async function handleSaveSectionItems(sectionId: string, items: MenuItemDto[]) {
    if (!selectedMenu) {
      return;
    }

    replaceSectionItems(sectionId, items);
  }

  async function handlePersistSectionItems(sectionId: string, payload: { id?: string | null; name: string; price: number }[]) {
    const savedItems = await saveMenuItems(sectionId, { items: payload });
    await handleSaveSectionItems(sectionId, savedItems);
    return savedItems;
  }

  async function handleSectionDeleted() {
    if (!restaurantId) {
      return;
    }

    const result = await getMenus(restaurantId);
    setMenus(sortMenus(result));
    setSelectedMenuId((currentId) => currentId && result.some((menu) => menu.id === currentId)
      ? currentId
      : (result[0]?.id ?? null));
    setActiveSectionKey(null);
    setIsCreatingSection(false);
  }

  async function handleReorderSections(nextSectionIds: string[]) {
    if (!selectedMenu) {
      return;
    }

    const previousSections = selectedMenu.sections;
    const optimisticSections = nextSectionIds
      .map((sectionId, index) => {
        const section = previousSections.find((candidate) => candidate.id === sectionId)!;
        return {
          ...section,
          priorityNumber: index + 1,
        };
      });

    replaceMenu({
      ...selectedMenu,
      sections: optimisticSections,
    });

    try {
      const reorderedSections = await reorderMenuSections(selectedMenu.id, { sectionIds: nextSectionIds });
      replaceMenu({
        ...selectedMenu,
        sections: sortSections(reorderedSections),
      });
    } catch (error) {
      replaceMenu({
        ...selectedMenu,
        sections: previousSections,
      });
      addToast("error", readManageTabError(error));
    }
  }

  function replaceMenu(nextMenu: MenuDto) {
    setMenus((currentMenus) => sortMenus(currentMenus.map((menu) => menu.id === nextMenu.id ? nextMenu : menu)));
  }

  function replaceSection(nextSection: MenuSectionDto) {
    setMenus((currentMenus) => currentMenus.map((menu) => {
      if (menu.id !== nextSection.menuId) {
        return menu;
      }

      return {
        ...menu,
        sections: sortSections(menu.sections.map((section) => section.id === nextSection.id ? nextSection : section)),
      };
    }));
  }

  function replaceSectionItems(sectionId: string, items: MenuItemDto[]) {
    setMenus((currentMenus) => currentMenus.map((menu) => ({
      ...menu,
      sections: menu.sections.map((section) => section.id === sectionId ? { ...section, items } : section),
    })));
  }

  if (!restaurantId) {
    return <div className={styles.emptyState}>Save the restaurant first to unlock menus.</div>;
  }

  return (
    <div className={styles.wrapper}>
      <MenuVerticalTabs
        menus={menus}
        selectedMenuId={selectedMenuId}
        isCreatingMenu={isCreatingMenu}
        canCreateMenu={menus.length < planMaxMenus}
        onSelectMenu={handleSelectMenu}
        onCreateMenu={() => {
          setSelectedMenuId(null);
          setActiveSectionKey(null);
          setIsCreatingMenu(true);
          setIsCreatingSection(false);
        }}
      />

      <div className={styles.contentPane}>
        {isLoading ? <div className={styles.emptyState}>Loading menus...</div> : null}

        {!isLoading && !selectedMenu && !isCreatingMenu ? (
          <div className={styles.emptyState}>Create your first menu to start building sections and dishes.</div>
        ) : null}

        {!isLoading && isCreatingMenu ? (
          <MenuNameField
            key={`create-menu-${AUTO_SAVE_DELAY_MS}`}
            label="Menu name"
            placeholder="Type a menu name"
            initialValue=""
            autoFocus
            onAutoSave={handleCreateMenu}
          />
        ) : null}

        {!isLoading && selectedMenu ? (
          <>
            <SectionHorizontalTabs
              sections={selectedMenu.sections}
              activeSectionKey={activeSectionKey}
              isCreatingSection={isCreatingSection}
              onSelectSection={handleSelectSection}
              onCreateSection={() => {
                setActiveSectionKey(null);
                setIsCreatingSection(true);
              }}
              onReorderSections={handleReorderSections}
            />

            {activeSectionKey === null && !isCreatingSection ? (
              <MenuNameField
                key={`menu-${selectedMenu.id}`}
                label="Menu name"
                placeholder="Type a menu name"
                initialValue={selectedMenu.name}
                onAutoSave={handleRenameMenu}
              />
            ) : null}

            {(selectedSection || isCreatingSection) ? (
              <MenuItemSectionContent
                key={selectedSection?.id ?? `create-section-${selectedMenu.id}`}
                menuId={selectedMenu.id}
                section={selectedSection}
                isCreatingSection={isCreatingSection}
                onAutoSaveSectionName={selectedSection ? handleRenameSection : handleCreateSection}
                onSaveItems={handlePersistSectionItems}
                onSectionDeleted={handleSectionDeleted}
              />
            ) : null}

            {activeSectionKey === "photos" ? (
              <PhotosSectionContent
                menu={selectedMenu}
                onTogglePhotosPriority={handleTogglePhotosPriority}
              />
            ) : null}
          </>
        ) : null}
      </div>
    </div>
  );

  function sortSections(sections: MenuSectionDto[]) {
    return [...sections].sort((left, right) => left.priorityNumber - right.priorityNumber || left.name.localeCompare(right.name));
  }

  function sortMenus(menuList: MenuDto[]) {
    return [...menuList].map((menu) => ({
      ...menu,
      sections: sortSections(menu.sections),
    }));
  }
}