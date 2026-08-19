export interface SignInRequest {
  email: string;
  password: string;
}

export interface SignInResponse {
  token?: string;
  expiresAt?: string;
}

const API_BASE = '/api';

export async function signIn(request: SignInRequest): Promise<SignInResponse> {
  const response = await fetch(`${API_BASE}/login`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    credentials: 'include',
    body: JSON.stringify(request),
  });

  if (!response.ok) {
    throw new Error(`Sign-in failed: ${response.statusText}`);
  }

  return (await response.json()) as SignInResponse;
}
