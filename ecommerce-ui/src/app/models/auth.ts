
export interface LoginRequest {
  email: string;
  password: string;
}

export interface AuthUser {
  userId: number;
  name: string;
  email: string;
  role: string;
  isActive: boolean;
}

export interface LoginData {
  token: string;
  tokenType: string;
  expiresAt: string;
  user: AuthUser;
}

export interface ApiResponse<T> {
  success: boolean;
  message: string;
  data: T;
}
