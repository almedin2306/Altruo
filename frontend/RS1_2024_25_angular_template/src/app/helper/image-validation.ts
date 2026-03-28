/**
 * Shared image validation constants and helpers.
 * Mirrors the backend ImageValidator limits — keep in sync.
 */
export const IMAGE_MAX_SIZE_BYTES = 5 * 1024 * 1024; // 5 MB
export const IMAGE_MAX_SIZE_DISPLAY = '5 MB';
export const IMAGE_ALLOWED_TYPES = ['image/png', 'image/jpeg', 'image/jpg'];

export interface ImageValidationResult {
  valid: boolean;
  error?: string;
}

export function validateImageFile(file: File): ImageValidationResult {
  if (!IMAGE_ALLOWED_TYPES.includes(file.type)) {
    return { valid: false, error: 'Only JPEG and PNG images are allowed.' };
  }
  if (file.size > IMAGE_MAX_SIZE_BYTES) {
    const sizeMB = (file.size / (1024 * 1024)).toFixed(1);
    return {
      valid: false,
      error: `Image is too large (${sizeMB} MB). Maximum allowed size is ${IMAGE_MAX_SIZE_DISPLAY}.`
    };
  }
  return { valid: true };
}
