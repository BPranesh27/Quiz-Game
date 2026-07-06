/**
 * Route Constants
 * 
 * Centralized route definitions for the application.
 * Use these constants instead of hardcoded strings for better maintainability.
 */

export const ROUTES = {
  // Public Routes
  INDEX: '/',
  LOGIN: '/(auth)/login',
  SIGNUP: '/(auth)/signup',
  FORGOT_PASSWORD: '/(auth)/forgot-password',
  
  // Buyer Routes
  EXPLORE: '/(tabs)/explore',
  FAVORITES: '/(tabs)/favorites',
  
  // Seller Routes
  MY_LISTINGS: '/(tabs)/my-listings',
  INQUIRIES: '/(tabs)/inquiries',
  
  // Agent Routes
  AGENT_DASHBOARD: '/(tabs)/agent-dashboard',
  CLIENTS: '/(tabs)/clients',
  PROPERTIES: '/(tabs)/properties',
  ANALYTICS: '/(tabs)/analytics',
  
  // Admin Routes
  ADMIN_DASHBOARD: '/(tabs)/admin-dashboard',
  USERS: '/(tabs)/users',
  REPORTS: '/(tabs)/reports',
  SETTINGS: '/(tabs)/settings',
  
  // Common Routes
  MESSAGES: '/(tabs)/messages',
  PROFILE: '/(tabs)/profile',
  
  // Detail Routes (functions to generate dynamic routes)
  PROPERTY_DETAIL: (id: string) => `/property/${id}`,
  PROPERTY_ADD: '/property/add',
  CUSTOMER_DETAIL: (id: string) => `/customer/${id}`,
  CUSTOMER_ADD: '/customer/add',
  ENQUIRY_DETAIL: (id: string) => `/enquiry/${id}`,
} as const;

