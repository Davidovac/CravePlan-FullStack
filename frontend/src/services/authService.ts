import { apiClient } from "@/services/axiosConfig";

export interface RegisterPayload {
  email: string;
  password: string;
  confirmPassword: string;
  firstName: string;
  lastName: string;
  phoneNumber?: string;
}

export interface LoginPayload {
  email: string;
  password: string;
}

export interface AuthResponse {
  userId: string;
  email: string;
  roles: string[];
}

export interface AuthSession {
  userId: string;
  email: string;
  roles: string[];
}

export interface AuthError {
  errors: string[];
}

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