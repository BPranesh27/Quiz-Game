import { Redirect } from 'expo-router';
import { ActivityIndicator, View, StyleSheet } from 'react-native';
import { useAuth } from '@/contexts/auth-context';
import { getRoleNavigationRoot } from '@/constants/roles';

/**
 * Initial Route Handler
 * 
 * This is the first screen that loads when the app starts.
 * It checks authentication state and redirects accordingly:
 * - If not authenticated → Redirect to login
 * - If authenticated → Redirect to role-based route
 */
export default function Index() {
  const { isSignedIn, user, loading } = useAuth();

  // Show loading spinner while checking auth state
  if (loading) {
    return (
      <View style={styles.container}>
        <ActivityIndicator size="large" color="#3366FF" />
      </View>
    );
  }

  // Not authenticated → redirect to login
  if (!isSignedIn || !user) {
    return <Redirect href="/(auth)/login" />;
  }

  // Authenticated → redirect to role-based route
  const roleRoute = getRoleNavigationRoot(user.role || 'buyer');
  return <Redirect href={roleRoute} />;
}

const styles = StyleSheet.create({
  container: {
    flex: 1,
    justifyContent: 'center',
    alignItems: 'center',
    backgroundColor: '#FBFDFF',
  },
});

