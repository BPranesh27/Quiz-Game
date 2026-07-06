import { ThemedText } from '@/components/themed-text';
import { useShowForPermission, useShowForRole } from '@/hooks/use-role-access';
import React from 'react';
import { StyleSheet, View } from 'react-native';

/**
 * Component that only renders for specific roles
 */
export const RoleBasedView: React.FC<{
  role: 'buyer' | 'seller' | 'agent' | 'admin' | ('buyer' | 'seller' | 'agent' | 'admin')[];
  children: React.ReactNode;
  fallback?: React.ReactNode;
}> = ({ role, children, fallback }) => {
  const shouldShow = useShowForRole(role);

  return shouldShow ? <>{children}</> : <>{fallback}</>;
};

/**
 * Component that only renders if user has specific permission
 */
export const PermissionBasedView: React.FC<{
  permission: string | string[];
  requireAll?: boolean;
  children: React.ReactNode;
  fallback?: React.ReactNode;
}> = ({ permission, children, fallback }) => {
  const shouldShow = useShowForPermission(permission);

  return shouldShow ? <>{children}</> : <>{fallback}</>;
};

/**
 * Example usage in a screen
 */
export const RoleBasedScreenExample = () => {
  return (
    <View style={styles.container}>
      {/* Show for buyers only */}
      <RoleBasedView
        role="buyer"
        fallback={<ThemedText>Not available for your role</ThemedText>}
      >
        <View style={styles.card}>
          <ThemedText style={styles.title}>Browse Properties</ThemedText>
          <ThemedText style={styles.description}>
            Explore available properties in your area
          </ThemedText>
        </View>
      </RoleBasedView>

      {/* Show for sellers and agents */}
      <RoleBasedView
        role={['seller', 'agent']}
        fallback={<ThemedText>Not available for your role</ThemedText>}
      >
        <View style={styles.card}>
          <ThemedText style={styles.title}>List Property</ThemedText>
          <ThemedText style={styles.description}>
            Add a new property to your listings
          </ThemedText>
        </View>
      </RoleBasedView>

      {/* Show for users with view_analytics permission */}
      <PermissionBasedView
        permission="view_analytics"
        fallback={<ThemedText>Not available for your role</ThemedText>}
      >
        <View style={styles.card}>
          <ThemedText style={styles.title}>Analytics</ThemedText>
          <ThemedText style={styles.description}>
            View detailed analytics for your properties
          </ThemedText>
        </View>
      </PermissionBasedView>

      {/* Show for agents only */}
      <RoleBasedView
        role="agent"
        fallback={<ThemedText>Agent feature not available</ThemedText>}
      >
        <View style={styles.card}>
          <ThemedText style={styles.title}>Manage Team</ThemedText>
          <ThemedText style={styles.description}>
            Manage your agent team and assignments
          </ThemedText>
        </View>
      </RoleBasedView>
    </View>
  );
};

const styles = StyleSheet.create({
  container: {
    flex: 1,
    padding: 16,
    gap: 16,
  },
  card: {
    backgroundColor: '#F5F9FF',
    padding: 16,
    borderRadius: 10,
    borderLeftWidth: 4,
    borderLeftColor: '#3366FF',
  },
  title: {
    fontSize: 16,
    fontWeight: '600',
    marginBottom: 8,
    color: '#333',
  },
  description: {
    fontSize: 14,
    color: '#666',
  },
});
