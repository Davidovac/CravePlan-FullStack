import type { DishImageAssignmentDto } from "@/types";
import { resolveRestaurantImageUrl } from "../manageTabUtils";

type DishImageGalleryProps = {
  assignments: DishImageAssignmentDto[];
};

export default function DishImageGallery({ assignments }: DishImageGalleryProps) {
  if (assignments.length === 0) {
    return <div style={{ color: "rgba(42, 42, 42, 0.68)" }}>No dish photos uploaded for this menu yet.</div>;
  }

  return (
    <div style={{ display: "flex", gap: "0.9rem", overflowX: "auto", paddingBottom: "0.35rem" }}>
      {assignments.map((assignment) => (
        <article
          key={assignment.id}
          style={{
            minWidth: "11rem",
            padding: "0.75rem",
            borderRadius: "1rem",
            backgroundColor: "white",
            boxShadow: "0 12px 30px rgba(31, 31, 31, 0.1)",
          }}
        >
          <img
            src={resolveRestaurantImageUrl(assignment.dishImage.url) ?? undefined}
            alt={assignment.menuItemName}
            style={{ width: "100%", height: "8rem", objectFit: "cover", borderRadius: "0.85rem" }}
          />
          <p style={{ margin: "0.65rem 0 0", textAlign: "center", fontSize: "0.9rem" }}>{assignment.menuItemName}</p>
        </article>
      ))}
    </div>
  );
}