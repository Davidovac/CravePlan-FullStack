import { useEffect, useState } from "react";
import { useToast } from "@/contexts/ToastContext";
import { getMyRestaurants } from "@/services/restaurantService";
import type { ActivePlanDto, RestaurantDetailDto, WorkScheduleDto } from "@/types";
import MenusSection from "./MenusSection/MenusSection";
import RestaurantDetailsSection from "./RestaurantDetailsSection";
import TablesSection from "./TablesSection/TablesSection";
import WorkScheduleSection from "./WorkScheduleSection/WorkScheduleSection";
import { readManageTabError } from "./manageTabUtils";
import RestaurantSidebarCard from "./RestaurantSidebarCard";
import styles from "./ManageTab.module.scss";

type ManageTabProps = {
  activePlan: ActivePlanDto;
};

type ManageMode = "idle" | "create" | "edit";

export default function ManageTab({ activePlan }: ManageTabProps) {
  const { addToast } = useToast();
  const [restaurants, setRestaurants] = useState<RestaurantDetailDto[]>([]);
  const [activeRestaurantId, setActiveRestaurantId] = useState<string | null>(null);
  const [mode, setMode] = useState<ManageMode>("idle");
  const [isLoading, setIsLoading] = useState(true);

  useEffect(() => {
    let isMounted = true;

    async function loadRestaurants() {
      setIsLoading(true);

      try {
        const result = await getMyRestaurants();
        if (!isMounted) {
          return;
        }

        setRestaurants(result);

        if (result.length > 0) {
          setActiveRestaurantId((currentRestaurantId) => currentRestaurantId && result.some((restaurant) => restaurant.id === currentRestaurantId)
            ? currentRestaurantId
            : result[0].id);
          setMode("edit");
        } else {
          setActiveRestaurantId(null);
          setMode("idle");
        }
      } catch (error) {
        addToast("error", readManageTabError(error));
      } finally {
        if (isMounted) {
          setIsLoading(false);
        }
      }
    }

    void loadRestaurants();

    return () => {
      isMounted = false;
    };
  }, [addToast]);

  const activeRestaurant = restaurants.find((restaurant) => restaurant.id === activeRestaurantId) ?? null;
  const canCreateRestaurant = restaurants.length < activePlan.maxRestaurants;

  function handleSelectRestaurant(restaurantId: string) {
    setActiveRestaurantId(restaurantId);
    setMode("edit");
  }

  function handleCreateRestaurant() {
    if (!canCreateRestaurant) {
      addToast("error", "Upgrade your plan to add more restaurants.");
      return;
    }

    setActiveRestaurantId(null);
    setMode("create");
  }

  function handleSavedRestaurant(savedRestaurant: RestaurantDetailDto) {
    setRestaurants((currentRestaurants) => {
      const restaurantExists = currentRestaurants.some((restaurant) => restaurant.id === savedRestaurant.id);
      if (restaurantExists) {
        return currentRestaurants.map((restaurant) => (
          restaurant.id === savedRestaurant.id ? savedRestaurant : restaurant
        ));
      }

      return [...currentRestaurants, savedRestaurant];
    });

    setActiveRestaurantId(savedRestaurant.id);
    setMode("edit");
  }

  function handleSavedSchedule(savedSchedule: WorkScheduleDto) {
    setRestaurants((currentRestaurants) => currentRestaurants.map((restaurant) => (
      restaurant.id === savedSchedule.restaurantId
        ? { ...restaurant, workSchedule: savedSchedule }
        : restaurant
    )));
  }

  return (
    <div className={styles.layout}>
      <aside className={styles.sidebar}>
        <div className={styles.sidebarHeader}>
          <p className={styles.eyebrow}>Restaurants</p>
          <button
            type="button"
            className={styles.newButton}
            disabled={!canCreateRestaurant}
            title={!canCreateRestaurant ? "Upgrade your plan to add more restaurants" : "Create a new restaurant"}
            onClick={handleCreateRestaurant}
          >
            New restaurant
          </button>
        </div>

        <div className={styles.sidebarMeta}>
          <span>{restaurants.length} / {activePlan.maxRestaurants} available spots</span>
        </div>

        <div className={styles.cardStack}>
          {restaurants.map((restaurant, index) => (
            <RestaurantSidebarCard
              key={restaurant.id}
              restaurant={restaurant}
              isSelected={restaurant.id === activeRestaurantId && mode === "edit"}
              toneIndex={index}
              onClick={() => handleSelectRestaurant(restaurant.id)}
            />
          ))}
        </div>
      </aside>

      <div className={styles.content}>
        {isLoading ? (
          <section className={styles.loadingState}>Loading restaurants...</section>
        ) : (
          <>
            <section className={styles.contentSection}>
              {mode === "idle" ? (
                <div className={styles.idleState}>
                  <h2>Your manage workspace is ready.</h2>
                  <p>Select a restaurant from the sidebar or create a new one to start editing.</p>
                </div>
              ) : (
                <RestaurantDetailsSection
                  mode={mode === "create" ? "create" : "edit"}
                  restaurant={activeRestaurant}
                  onSaved={handleSavedRestaurant}
                />
              )}
            </section>

            <section className={`${styles.contentSection} ${styles.placeholderSection}`}>
              <div className={styles.placeholderHeader}>
                <p className={styles.eyebrow}>Section 2</p>
                <h2>Menus</h2>
              </div>
              <MenusSection
                restaurantId={activeRestaurant?.id ?? null}
                planMaxMenus={activePlan.maxMenusPerRestaurant}
              />
            </section>

            <section className={`${styles.contentSection} ${styles.workScheduleSection}`}>
              <div className={styles.sectionHeader}>
                <p className={styles.eyebrow}>Section 3</p>
                <h2>Work Schedule</h2>
              </div>
              <WorkScheduleSection
                restaurantId={activeRestaurant?.id ?? null}
                schedule={activeRestaurant?.workSchedule ?? null}
                onSaved={handleSavedSchedule}
              />
            </section>

            <section className={`${styles.contentSection} ${styles.tablesSection}`}>
              <div className={styles.sectionHeader}>
                <p className={styles.eyebrow}>Section 4</p>
                <h2>Tables</h2>
              </div>
              <TablesSection restaurantId={activeRestaurant?.id ?? null} />
            </section>
          </>
        )}
      </div>
    </div>
  );
}
