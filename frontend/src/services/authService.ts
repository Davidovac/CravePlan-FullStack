import axios, { AxiosError } from "axios";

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

export interface AuthSession {
  userId: string;
  email: string;
  role: string;
}

export interface AuthError {
  errors: string[];
}

export const apiClient = axios.create({
  baseURL: "/api",
  withCredentials: true,
});

apiClient.interceptors.response.use(
  (response) => response,
  (error: AxiosError<Partial<AuthError> & { title?: string }>) => {
    const errors = error.response?.data?.errors;

    if (Array.isArray(errors) && errors.length > 0) {
      return Promise.reject({ errors });
    }

    if (typeof error.response?.data?.title === "string" && error.response.data.title.trim().length > 0) {
      return Promise.reject({ errors: [error.response.data.title] });
    }

    return Promise.reject({ errors: ["Something went wrong."] });
  },
);

export async function getCurrentUser() {
  const response = await apiClient.get<AuthSession>("/auth/me");
  return response.data;
}

export async function registerUser(payload: RegisterPayload) {
  const response = await apiClient.post<AuthResponse>("/auth/register", payload);
  return response.data;
}

export async function loginUser(payload: LoginPayload) {
  const response = await apiClient.post<AuthResponse>("/auth/login", payload);
  return response.data;
}

export async function logoutUser() {
  await apiClient.post("/auth/logout");
}