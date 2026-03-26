type AdminPlaceholderPageProps = {
  sectionName: string;
};

export default function AdminPlaceholderPage({ sectionName }: AdminPlaceholderPageProps) {
  return (
    <section className="admin-placeholder-card">
      <p className="admin-section-eyebrow">Admin roadmap</p>
      <h2>{sectionName}</h2>
      <p>
        {sectionName} is reserved for the next iteration. The shell is in place so navigation stays stable while the core management tools ship first.
      </p>
    </section>
  );
}