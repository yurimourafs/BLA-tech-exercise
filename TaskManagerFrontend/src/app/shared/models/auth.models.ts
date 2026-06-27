import { UserDto } from "./user.models";

export interface AuthResponseDto {
  success: boolean;
  message: string;
  token: string | null;
  user: UserDto | null;
}

export interface LoginUserDto {
  email: string;
  password: string;
}

export interface RegisterUserDto {
  name: string;
  email: string;
  password: string;
  confirmPassword: string;
}