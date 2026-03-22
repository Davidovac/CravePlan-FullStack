export interface RegisterPayload {
  email: string;
  password: string;
  confirmPassword: string;
}

export interface LoginPayload {
  email: string;
  password: string;
}

export interface AuthResponse {
  userId: string;
  email: string;
  role: string;
}

export interface AuthError {
  errors: string[];
}

async function parseError(response: Response): Promise<AuthError> {
  try {
    const body = (await response.json()) as Partial<AuthError>;
    if (Array.isArray(body.errors) && body.errors.length > 0) {
      return { errors: body.errors };
    }
  } catch {
  }

  return { errors: ["Something went wrong."] };
}

async function request<TResponse>(path: string, method: string, payload?: unknown): Promise<TResponse> {
  const response = await fetch(path, {
    method,
    credentials: "include",
    headers: {
      "Content-Type": "application/json",
    },
    body: payload ? JSON.stringify(payload) : undefined,
  });

  if (!response.ok) {
    throw await parseError(response);
  }

  if (response.status === 204) {
    return undefined as TResponse;
  }

  return (await response.json()) as TResponse;
}

export function registerUser(payload: RegisterPayload) {
  return request<AuthResponse>("/api/auth/register", "POST", payload);
}

export function loginUser(payload: LoginPayload) {
  return request<AuthResponse>("/api/auth/login", "POST", payload);
}

export async function logoutUser() {
  await request<void>("/api/auth/logout", "POST");
}