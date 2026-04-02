import { FormEvent, useEffect, useState } from "react";
import { useDebounce } from "@/hooks/useDebounce";
import { useToast } from "@/contexts/ToastContext";
import { activateUser, createUser, deactivateUser, demoteToUser, getUsers, promoteToOwner, updateUser } from "@/services/adminService";
import type { CreateUserInviteDto, UpdateUserDto, UserDto } from "@/types";

function readErrorMessage(error: unknown) {
  if (
    typeof error === "object" &&
    error !== null &&
    "errors" in error &&
    Array.isArray((error as { errors?: unknown }).errors)
  ) {
    const [firstError] = (error as { errors: string[] }).errors;
    return firstError ?? "Something went wrong.";
  }

  return "Something went wrong.";
}

const emptyCreateForm: CreateUserInviteDto = {
  email: "",
  firstName: "",
  lastName: "",
};

const emptyEditForm: UpdateUserDto = {
  email: "",
  phoneNumber: "",
  firstName: "",
  lastName: "",
};

export default function AdminUsersPage() {
  const { addToast } = useToast();
  const [users, setUsers] = useState<UserDto[]>([]);
  const [query, setQuery] = useState("");
  const [isLoading, setIsLoading] = useState(true);
  const [selectedUserId, setSelectedUserId] = useState<string | null>(null);
  const [createForm, setCreateForm] = useState<CreateUserInviteDto>(emptyCreateForm);
  const [editForm, setEditForm] = useState<UpdateUserDto>(emptyEditForm);
  const debouncedQuery = useDebounce(query, 300);

  useEffect(() => {
    void loadUsers(debouncedQuery);
  }, [debouncedQuery]);

  async function loadUsers(nextQuery?: string) {
    setIsLoading(true);

    try {
      const result = await getUsers(nextQuery?.trim() ? nextQuery : undefined);
      setUsers(result);

      if (selectedUserId) {
        const selectedUser = result.find((user) => user.id === selectedUserId);
        if (selectedUser) {
          setEditForm({
            email: selectedUser.email,
            phoneNumber: selectedUser.phoneNumber ?? "",
            firstName: selectedUser.firstName,
            lastName: selectedUser.lastName,
          });
        }
      }
    } catch (error) {
      addToast("error", readErrorMessage(error));
    } finally {
      setIsLoading(false);
    }
  }

  function handleSelectUser(user: UserDto) {
    setSelectedUserId(user.id);
    setEditForm({
      email: user.email,
      phoneNumber: user.phoneNumber ?? "",
      firstName: user.firstName,
      lastName: user.lastName,
    });
  }

  async function handleCreateUser(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();

    try {
      await createUser(createForm);
      addToast("success", `Invite sent to ${createForm.email}.`);
      setCreateForm(emptyCreateForm);
      await loadUsers(debouncedQuery);
    } catch (error) {
      addToast("error", readErrorMessage(error));
    }
  }

  async function handleUpdateUser(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();

    if (!selectedUserId) {
      addToast("error", "Select a user before editing.");
      return;
    }

    try {
      await updateUser(selectedUserId, editForm);
      addToast("success", "User details updated.");
      await loadUsers(debouncedQuery);
    } catch (error) {
      addToast("error", readErrorMessage(error));
    }
  }

  async function handleOwnerRoleToggle(user: UserDto) {
    const isOwner = user.roles.includes("Owner");

    try {
      if (isOwner) {
        await demoteToUser(user.id);
        addToast("success", `${user.email} was demoted to user.`);
      } else {
        await promoteToOwner(user.id);
        addToast("success", `${user.email} is now an owner.`);
      }

      await loadUsers(debouncedQuery);
    } catch (error) {
      addToast("error", readErrorMessage(error));
    }
  }

  async function handleDeactivationToggle(user: UserDto) {
    const isDeactivated = user.isDeactivated;

    if (!isDeactivated) {
      const confirmed = window.confirm(`Deactivate ${user.email}?`);
      if (!confirmed) {
        return;
      }
    }

    try {
      if (isDeactivated) {
        await activateUser(user.id);
        addToast("success", `${user.email} was activated.`);
      } else {
        await deactivateUser(user.id);
        addToast("success", `${user.email} was deactivated.`);
      }

      await loadUsers(debouncedQuery);
    } catch (error) {
      addToast("error", readErrorMessage(error));
    }
  }

  const selectedUser = users.find((user) => user.id === selectedUserId) ?? null;

  return (
    <div className="admin-stack">
      <section className="admin-hero-card">
        <div>
          <p className="admin-section-eyebrow">User management</p>
          <h2>Search, invite, update, and promote users.</h2>
        </div>
        <label className="admin-search-field">
          <span>Search by first name, last name, or email</span>
          <input
            placeholder="Type a name or email"
            type="search"
            value={query}
            onChange={(event) => setQuery(event.target.value)}
          />
        </label>
      </section>

      <div className="admin-grid admin-grid--two-columns">
        <section className="admin-card">
          <h3>Users</h3>
          {isLoading ? <p>Loading users...</p> : null}
          {!isLoading && users.length === 0 ? <p>No users match the current search.</p> : null}

          {users.length > 0 ? (
            <div className="admin-table-wrapper">
              <table className="admin-table">
                <thead>
                  <tr>
                    <th>Name</th>
                    <th>Email</th>
                    <th>Roles</th>
                    <th>Status</th>
                    <th>Actions</th>
                  </tr>
                </thead>
                <tbody>
                  {users.map((user) => (
                    <tr key={user.id}>
                      <td title={`${user.firstName} ${user.lastName}`.trim()}>
                        <button className="admin-link-button" type="button" onClick={() => handleSelectUser(user)}>
                          {user.firstName} {user.lastName}
                        </button>
                      </td>
                      <td title={user.email}>{user.email}</td>
                      <td>{user.roles.join(", ")}</td>
                      <td>{user.isDeactivated ? "Deactivated" : "Active"}</td>
                      <td className="admin-actions-cell">
                        <button
                          className={user.roles.includes("Owner") ? "admin-action-button admin-action-button--demote" : "admin-action-button"}
                          type="button"
                          onClick={() => handleOwnerRoleToggle(user)}
                        >
                          {user.roles.includes("Owner") ? "Demote" : "Promote"}
                        </button>
                        <button
                          className={user.isDeactivated ? "admin-action-button admin-action-button--success" : "admin-action-button admin-action-button--danger"}
                          type="button"
                          onClick={() => handleDeactivationToggle(user)}
                        >
                          {user.isDeactivated ? "Activate" : "Deactivate"}
                        </button>
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          ) : null}
        </section>

        <section className="admin-card admin-stack">
          <form className="admin-form" onSubmit={handleCreateUser}>
            <h3>Create invited user</h3>
            <label>
              <span>Email</span>
              <input value={createForm.email} onChange={(event) => setCreateForm((current) => ({ ...current, email: event.target.value }))} />
            </label>
            <label>
              <span>First name</span>
              <input value={createForm.firstName} onChange={(event) => setCreateForm((current) => ({ ...current, firstName: event.target.value }))} />
            </label>
            <label>
              <span>Last name</span>
              <input value={createForm.lastName} onChange={(event) => setCreateForm((current) => ({ ...current, lastName: event.target.value }))} />
            </label>
            <button className="admin-submit-button" type="submit">Send invite</button>
          </form>

          <form className="admin-form" onSubmit={handleUpdateUser}>
            <h3>Edit selected user</h3>
            <p>{selectedUser ? `Editing ${selectedUser.email}` : "Select a user from the list to edit."}</p>
            <label>
              <span>Email</span>
              <input disabled={!selectedUser} value={editForm.email} onChange={(event) => setEditForm((current) => ({ ...current, email: event.target.value }))} />
            </label>
            <label>
              <span>Phone number</span>
              <input disabled={!selectedUser} value={editForm.phoneNumber ?? ""} onChange={(event) => setEditForm((current) => ({ ...current, phoneNumber: event.target.value }))} />
            </label>
            <label>
              <span>First name</span>
              <input disabled={!selectedUser} value={editForm.firstName} onChange={(event) => setEditForm((current) => ({ ...current, firstName: event.target.value }))} />
            </label>
            <label>
              <span>Last name</span>
              <input disabled={!selectedUser} value={editForm.lastName} onChange={(event) => setEditForm((current) => ({ ...current, lastName: event.target.value }))} />
            </label>
            <button className="admin-submit-button" disabled={!selectedUser} type="submit">Save changes</button>
          </form>
        </section>
      </div>
    </div>
  );
}