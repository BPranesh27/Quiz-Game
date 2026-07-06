import { Redirect, Stack } from 'expo-router';
import { useAuth } from '@/contexts/auth-context';
import { getRoleNavigationRoot } from '@/constants/roles';

/**
 * Auth Layout Guard
 * 
 * Prevents authenticated users from accessing auth screens.
 * If user is already logged in, redirects them to their role-based route.
 */
export default function AuthLayout() {
  const { isSignedIn, user, loading } = useAuth();

  // Show nothing while loading (prevents flash)
  if (loading) {
    return null;
  }

  // If already authenticated, redirect to role-based route
  if (isSignedIn && user) {
    const roleRoute = getRoleNavigationRoot(user.role || 'buyer');
    return <Redirect href={roleRoute} />;
  }

  // Not authenticated → show auth screens
  return (
    <Stack screenOptions={{ headerShown: false }}>
      <Stack.Screen name="login" />
      <Stack.Screen name="signup" />
      <Stack.Screen name="forgot-password" />
    </Stack>
  );
}

