/**
 * User roles and types for real estate application
 */

export type UserRole = 'buyer' | 'seller' | 'agent' | 'admin';

export interface RoleConfig {
  value: UserRole;
  label: string;
  icon: string;
  description: string;
  permissions: string[];
}

export const USER_ROLES: RoleConfig[] = [
  {
    value: 'buyer',
    label: 'Buyer',
    icon: '🏠',
    description: 'Looking to purchase a property',
    permissions: [
      'view_properties',
      'search_properties',
      'save_favorites',
      'contact_agents',
      'view_property_details',
      'schedule_tours',
    ],
  },
  {
    value: 'seller',
    label: 'Seller',
    icon: '📋',
    description: 'Want to sell your property',
    permissions: [
      'list_property',
      'edit_property',
      'view_inquiries',
      'manage_listings',
      'upload_media',
      'view_analytics',
    ],
  },
  {
    value: 'agent',
    label: 'Agent',
    icon: '👨‍💼',
    description: 'Real estate professional',
    permissions: [
      'list_property',
      'view_all_properties',
      'contact_buyers_sellers',
      'manage_clients',
      'view_analytics',
      'commission_tracking',
      'manage_team',
    ],
  },
];

/**
 * Get role configuration by value
 */
export const getRoleConfig = (role: UserRole): RoleConfig | undefined => {
  return USER_ROLES.find((r) => r.value === role);
};

/**
 * Check if user has permission
 */
export const hasPermission = (userRole: UserRole, permission: string): boolean => {
  const roleConfig = getRoleConfig(userRole);
  return roleConfig ? roleConfig.permissions.includes(permission) : false;
};

/**
 * Get all permissions for a role
 */
export const getRolePermissions = (role: UserRole): string[] => {
  const roleConfig = getRoleConfig(role);
  return roleConfig ? roleConfig.permissions : [];
};

/**
 * Navigation routes based on user role
 */
export const getRoleNavigationRoot = (role: UserRole): string => {
  switch (role) {
    case 'buyer':
      return '/(tabs)/explore';
    case 'seller':
      return '/(tabs)/my-listings';
    case 'agent':
      return '/(tabs)/agent-dashboard';
    case 'admin':
      return '/(tabs)/admin-dashboard';
    default:
      return '/(tabs)';
  }
};

/**
 * Role-specific tab screens
 */
export const getRoleTabs = (role: UserRole): string[] => {
  switch (role) {
    case 'buyer':
      return ['explore', 'favorites', 'messages', 'profile'];
    case 'seller':
      return ['my-listings', 'inquiries', 'messages', 'profile'];
    case 'agent':
      return [
        'agent-dashboard',
        'clients',
        'properties',
        'messages',
        'analytics',
        'profile',
      ];
    case 'admin':
      return ['admin-dashboard', 'users', 'reports', 'settings', 'profile'];
    default:
      return [];
  }
};
