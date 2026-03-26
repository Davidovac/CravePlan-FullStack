import { NavLink, Outlet } from "react-router";
import "@/styles/admin.scss";

const navigationItems = [
  { to: "/admin/users", label: "Users" },
  { to: "/admin/owners", label: "Owners" },
  { to: "/admin/analytics", label: "Analytics" },
  { to: "/admin/feedback", label: "Feedback" },
  { to: "/admin/reports", label: "Reports" },
];

export default function AdminDashboard() {
  return (
    <main className="admin-layout">
      <aside className="admin-sidebar">
        <div>
          <p className="admin-sidebar__eyebrow">Control room</p>
          <h1>CravePlan Admin</h1>
          <p className="admin-sidebar__copy">
            Manage users, owners, and subscription adjustments from one protected workspace.
          </p>
        </div>

        <nav className="admin-nav" aria-label="Admin sections">
          {navigationItems.map((item) => (
            <NavLink
              key={item.to}
              className={({ isActive }) => isActive ? "admin-nav__link admin-nav__link--active" : "admin-nav__link"}
              to={item.to}
            >
              {item.label}
            </NavLink>
          ))}
        </nav>
      </aside>

      <section className="admin-content">
        <Outlet />
      </section>
    </main>
  );
}