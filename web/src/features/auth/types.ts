export type LoginRequest = {
  email: string;
  password: string;
};

export type RegisterRequest = {
  username: string;
  email: string;
  password: string;
};

export type UserProfile = {
  id: string;
  username: string;
  email: string;
  totalXp: number;
  level: number;
  createdAt: string; // ISO 8601 UTC string từ ASP.NET Core DateTime
};
