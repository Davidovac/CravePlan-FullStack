import axios, { AxiosError } from "axios";

type ErrorPayload = {
  errors?: string[];
  title?: string;
};

let clearUserHandler: (() => void) | null = null;
let navigateHandler: ((path: string) => void) | null = null;

export const apiClient = axios.create({
  baseURL: import.meta.env.VITE_API_BASE_URL ?? "/api",
  withCredentials: true,
});

export function setAxiosAuthHandlers(clearUser: () => void, navigate: (path: string) => void) {
  clearUserHandler = clearUser;
  navigateHandler = navigate;
}

apiClient.interceptors.response.use(
  (response) => response,
  async (error: AxiosError<ErrorPayload>) => {
    if (error.response?.status === 401) {
      clearUserHandler?.();
      navigateHandler?.("/login");
    }

    const errors = error.response?.data?.errors;
    if (Array.isArray(errors) && errors.length > 0) {
      return Promise.reject({ errors });
    }

    const title = error.response?.data?.title;
    if (typeof title === "string" && title.trim().length > 0) {
      return Promise.reject({ errors: [title] });
    }

    return Promise.reject({ errors: ["Something went wrong."] });
  },
);