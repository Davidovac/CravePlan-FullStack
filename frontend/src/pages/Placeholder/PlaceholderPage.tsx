type PlaceholderPageProps = {
  title: string;
};

export default function PlaceholderPage({ title }: PlaceholderPageProps) {
  return (
    <main
      style={{
        minHeight: "100dvh",
        display: "grid",
        placeItems: "center",
        padding: "calc(var(--header-height) + 2rem) 1.5rem 2rem",
      }}
    >
      <p>{title} page coming soon.</p>
    </main>
  );
}
