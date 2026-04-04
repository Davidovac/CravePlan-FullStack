export function readManageTabError(error: unknown) {
  if (
    typeof error === "object" &&
    error !== null &&
    "response" in error &&
    typeof (error as { response?: unknown }).response === "object" &&
    (error as { response?: unknown }).response !== null
  ) {
    const responseData = ((error as { response: { data?: unknown } }).response.data ?? null) as {
      detail?: unknown;
      title?: unknown;
      errors?: unknown;
    } | null;

    if (typeof responseData?.detail === "string" && responseData.detail.trim()) {
      return responseData.detail;
    }

    if (Array.isArray(responseData?.errors)) {
      const [firstError] = responseData.errors;
      if (typeof firstError === "string" && firstError.trim()) {
        return firstError;
      }
    }

    if (typeof responseData?.title === "string" && responseData.title.trim()) {
      return responseData.title;
    }
  }

  if (
    typeof error === "object" &&
    error !== null &&
    "errors" in error &&
    Array.isArray((error as { errors?: unknown }).errors)
  ) {
    const [firstError] = (error as { errors: string[] }).errors;
    return firstError ?? "Something went wrong.";
  }

  if (
    typeof error === "object" &&
    error !== null &&
    "message" in error &&
    typeof (error as { message?: unknown }).message === "string" &&
    (error as { message: string }).message.trim()
  ) {
    return (error as { message: string }).message;
  }

  return "Something went wrong.";
}

export function resolveRestaurantImageUrl(imageUrl: string | null | undefined) {
  if (!imageUrl) {
    return null;
  }

  if (/^https?:\/\//i.test(imageUrl)) {
    return imageUrl;
  }

  const apiBaseUrl = import.meta.env.VITE_API_BASE_URL;
  if (typeof apiBaseUrl === "string" && /^https?:\/\//i.test(apiBaseUrl)) {
    return new URL(imageUrl, apiBaseUrl.replace(/\/api\/?$/i, "/")).toString();
  }

  return imageUrl;
}
