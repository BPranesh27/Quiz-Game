import {
    getRoleConfig,
    getRoleNavigationRoot,
    getRolePermissions,
    getRoleTabs,
    hasPermission,
    UserRole,
} from '@/constants/roles';
import { useAuth } from '@/contexts/auth-context';

/**
 * Hook for role-based access control
 */
export const useRoleAccess = () => {
  const { user } = useAuth();

  const currentRole = user?.role as UserRole | undefined;

  return {
    // Check if user has a specific permission
    hasPermission: (permission: string): boolean => {
      return currentRole ? hasPermission(currentRole, permission) : false;
    },

    // Get all permissions for current role
    getPermissions: (): string[] => {
      return currentRole ? getRolePermissions(currentRole) : [];
    },

    // Get role config
    getRoleInfo: () => {
      return currentRole ? getRoleConfig(currentRole) : undefined;
    },

    // Get navigation root for current role
    getNavigationRoot: (): string => {
      return currentRole ? getRoleNavigationRoot(currentRole) : '/(tabs)';
    },

    // Get available tabs for current role
    getTabs: (): string[] => {
      return currentRole ? getRoleTabs(currentRole) : [];
    },

    // Check if user is specific role
    isRole: (role: UserRole): boolean => {
      return currentRole === role;
    },

    // Get current role
    getCurrentRole: (): UserRole | undefined => {
      return currentRole;
    },

    // Check if user has any of the given permissions
    hasAnyPermission: (...permissions: string[]): boolean => {
      return permissions.some((permission) =>
        currentRole ? hasPermission(currentRole, permission) : false
      );
    },

    // Check if user has all of the given permissions
    hasAllPermissions: (...permissions: string[]): boolean => {
      return permissions.every((permission) =>
        currentRole ? hasPermission(currentRole, permission) : false
      );
    },
  };
};

/**
 * Component wrapper for role-based content
 */
export const useShowForRole = (requiredRole: UserRole | UserRole[]) => {
  const { user } = useAuth();

  if (!user) return false;

  const roles = Array.isArray(requiredRole) ? requiredRole : [requiredRole];
  return roles.includes(user.role);
};

/**
 * Component wrapper for permission-based content
 */
export const useShowForPermission = (requiredPermission: string | string[]) => {
  const { hasAnyPermission, hasAllPermissions } = useRoleAccess();

  if (Array.isArray(requiredPermission)) {
    // Check if user has all permissions
    return hasAllPermissions(...requiredPermission);
  }

  // Check single permission
  return hasAnyPermission(requiredPermission);
};
