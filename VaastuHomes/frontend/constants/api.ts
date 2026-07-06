/**
 * API Configuration
 * Central place for all API endpoints and base URLs
 */

// Base URL for the backend API
// Note: For development on physical devices, replace 'localhost' with your machine's IP address
// Example: http://192.168.1.100:7193
export const API_BASE_URL = 'https://localhost:7193';

/**
 * Authentication Endpoints
 */
export const AUTH_ENDPOINTS = {
  SIGNUP: `${API_BASE_URL}/api/Auth/register`,
  LOGIN: `${API_BASE_URL}/api/Auth/login`,
  LOGOUT: `${API_BASE_URL}/api/Auth/logout`,
  REFRESH_TOKEN: `${API_BASE_URL}/api/Auth/refresh-token`,
} as const;

/**
 * Common Headers for API Requests
 */
export const API_HEADERS = {
  'Content-Type': 'application/json',
} as const;

/**
 * API Response Types
 */
export interface ApiResponse<T> {
  isSuccess: boolean;
  message: string;
  result?: T;
  errors?: Record<string, string[]>;
}

/**
 * Auth Response Types
 */
export interface SignupResponse {
  userId: number;
  fullName: string;
  username: string;
  phone: string;
  email: string;
  isActive: boolean;
  token?: string; // Add if backend returns token
}

export interface LoginResponse {
  userId: number;
  fullName: string;
  username: string;
  phone: string;
  email: string;
  role: string;
  token: string;
  isActive: boolean;
}
