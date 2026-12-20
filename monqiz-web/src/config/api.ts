export type ApiConfigStatus = 'configured' | 'missing' | 'invalid';

export interface ApiConfig {
  readonly status: ApiConfigStatus;
  readonly baseUrl: string | null;
  readonly isConfigured: boolean;
  readonly error: string | null;
}

const MISSING_API_URL_ERROR =
  'VITE_API_BASE_URL is not set. Copy .env.example to .env and configure the API base URL.';

function stripTrailingSlashes(value: string): string {
  return value.replace(/\/+$/, '');
}

function resolveApiConfig(rawValue: string | undefined): ApiConfig {
  const trimmed = rawValue?.trim() ?? '';

  if (!trimmed) {
    return {
      status: 'missing',
      baseUrl: null,
      isConfigured: false,
      error: MISSING_API_URL_ERROR,
    };
  }

  // Reject protocol-relative URLs (e.g. "//example.com") instead of treating them as relative paths.
  if (trimmed.startsWith('//')) {
    return {
      status: 'invalid',
      baseUrl: null,
      isConfigured: false,
      error:
        'VITE_API_BASE_URL must not start with "//". Use http://, https://, or a single-slash relative path.',
    };
  }

  // Allow single-slash relative base paths (for example when using a reverse proxy).
  // Root "/" normalizes to "" so appending "/<endpoint>" never creates a leading "//".
  if (trimmed.startsWith('/')) {
    return {
      status: 'configured',
      baseUrl: stripTrailingSlashes(trimmed),
      isConfigured: true,
      error: null,
    };
  }

  try {
    const parsed = new URL(trimmed);
    if (parsed.protocol !== 'http:' && parsed.protocol !== 'https:') {
      return {
        status: 'invalid',
        baseUrl: null,
        isConfigured: false,
        error:
          'VITE_API_BASE_URL must use http://, https://, or a single-slash relative path.',
      };
    }

    return {
      status: 'configured',
      baseUrl: stripTrailingSlashes(trimmed),
      isConfigured: true,
      error: null,
    };
  } catch {
    return {
      status: 'invalid',
      baseUrl: null,
      isConfigured: false,
      error:
        'VITE_API_BASE_URL is not a valid URL. Check your .env configuration.',
    };
  }
}

export const apiConfig: ApiConfig = resolveApiConfig(
  import.meta.env.VITE_API_BASE_URL,
);

if (import.meta.env.DEV && apiConfig.error) {
  console.warn(`[Monqiz API Config] ${apiConfig.error}`);
}

/**
 * Returns the normalized API base URL (trailing slashes removed; root "/"
 * becomes "" so appending "/<path>" never produces double slashes), or throws
 * an explicit error when VITE_API_BASE_URL is missing or invalid.
 * Never falls back to a hardcoded URL.
 */
export function getApiBaseUrl(): string {
  if (!apiConfig.isConfigured || apiConfig.baseUrl === null) {
    throw new Error(apiConfig.error ?? MISSING_API_URL_ERROR);
  }

  return apiConfig.baseUrl;
}
