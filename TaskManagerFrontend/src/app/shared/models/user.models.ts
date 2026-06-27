export interface UserDto {
  id: string;
  name: string;
  email?: string;
}

export interface GetUsersResponseDto {
  users: UserDto[];
  totalCount: number;
}