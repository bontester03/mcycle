export interface UserDto {
  id: string;
  name: string;
  email: string;
  averageCycleLength: number;
  averagePeriodLength: number;
  createdAt: string;
}

export interface AuthResponse {
  accessToken: string;
  refreshToken: string;
  accessTokenExpiresAt: string;
  user: UserDto;
}

export interface RegisterRequest {
  name: string;
  email: string;
  password: string;
  averageCycleLength?: number | null;
  averagePeriodLength?: number | null;
}

export interface LoginRequest {
  email: string;
  password: string;
}
