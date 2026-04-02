import { useState } from "react";
import type { DishImageAssignmentDto } from "@/types";
import { resolveRestaurantImageUrl } from "../manageTabUtils";

type DishImageGalleryProps = {
  assignments: DishImageAssignmentDto[];
  onDelete?: (assignmentId: string) => Promise<void>;
};

export default function DishImageGallery({ assignments, onDelete }: DishImageGalleryProps) {
  const [pendingDeletionId, setPendingDeletionId] = useState<string | null>(null);

  if (assignments.length === 0) {
    return <div style={{ color: "rgba(42, 42, 42, 0.68)" }}>No dish photos uploaded for this menu yet.</div>;
  }

  async function handleDelete(assignmentId: string) {
    if (!onDelete) {
      return;
    }

    setPendingDeletionId(assignmentId);

    try {
      await onDelete(assignmentId);
    } finally {
      setPendingDeletionId(null);
    }
  }

  return (
    <div style={{ display: "flex", gap: "0.9rem", overflowX: "auto", paddingBottom: "0.35rem" }}>
      {assignments.map((assignment) => (
        <article
          key={assignment.id}
          style={{
            position: "relative",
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
          {onDelete ? (
            <button
              type="button"
              title="Remove"
              disabled={pendingDeletionId === assignment.id}
              onClick={() => void handleDelete(assignment.id)}
              style={{
                position: "absolute",
                top: "1rem",
                right: "1rem",
                width: "2rem",
                height: "2rem",
                border: 0,
                borderRadius: "999px",
                background: "rgba(31, 31, 31, 0.8)",
                color: "white",
                cursor: pendingDeletionId === assignment.id ? "not-allowed" : "pointer",
                opacity: pendingDeletionId === assignment.id ? 0.6 : 1,
              }}
            >
              ×
            </button>
          ) : null}
        </article>
      ))}
    </div>
  );
}