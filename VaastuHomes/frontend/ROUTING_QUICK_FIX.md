# 🚀 Routing Quick Fix Guide

## 🎯 Critical Issues Summary

### 1. ❌ No Initial Route Handler
**Problem**: App always goes to tabs, even when not logged in  
**Fix**: Create `app/index.tsx` to handle initial routing

### 2. ❌ No Authentication Guard
**Problem**: Unauthenticated users can access protected routes  
**Fix**: Add auth check in initial route handler

### 3. ⚠️ Login/Signup Don't Use Role-Based Navigation
**Problem**: All users go to same route after login  
**Fix**: Use `getRoleNavigationRoot()` function

---

## 🔧 Quick Implementation (30 minutes)

### Step 1: Create Initial Route Handler (10 min)

Create `app/index.tsx`:

```typescript
import { Redirect } from 'expo-router';
import { ActivityIndicator, View } from 'react-native';
import { useAuth } from '@/contexts/auth-context';
import { getRoleNavigationRoot } from '@/constants/roles';

export default function Index() {
  const { isSignedIn, user, loading } = useAuth();

  // Show loading while checking auth
  if (loading) {
    return (
      <View style={{ flex: 1, justifyContent: 'center', alignItems: 'center' }}>
        <ActivityIndicator size="large" />
      </View>
    );
  }

  // Not authenticated → go to login
  if (!isSignedIn) {
    return <Redirect href="/(auth)/login" />;
  }

  // Authenticated → go to role-based route
  const roleRoute = getRoleNavigationRoot(user?.role || 'buyer');
  return <Redirect href={roleRoute} />;
}
```

### Step 2: Update Root Layout (2 min)

Update `app/_layout.tsx`:

```typescript
import { DarkTheme, DefaultTheme, ThemeProvider } from '@react-navigation/native';
import { Stack } from 'expo-router';
import { StatusBar } from 'expo-status-bar';
import 'react-native-reanimated';

import { AuthProvider } from '@/contexts/auth-context';
import { useColorScheme } from '@/hooks/use-color-scheme';

// REMOVE or comment out this line:
// export const unstable_settings = {
//   anchor: '(tabs)',
// };

export default function RootLayout() {
  const colorScheme = useColorScheme();

  return (
    <ThemeProvider value={colorScheme === 'dark' ? DarkTheme : DefaultTheme}>
      <AuthProvider>
        <Stack>
          <Stack.Screen name="index" options={{ headerShown: false }} />
          <Stack.Screen name="(auth)" options={{ headerShown: false }} />
          <Stack.Screen name="(tabs)" options={{ headerShown: false }} />
          <Stack.Screen name="modal" options={{ presentation: 'modal', title: 'Modal' }} />
        </Stack>
        <StatusBar style="auto" />
      </AuthProvider>
    </ThemeProvider>
  );
}
```

### Step 3: Fix Login Navigation (5 min)

Update `app/(auth)/login.tsx` - Find the handleLogin function:

```typescript
// REPLACE THIS:
router.replace({
  pathname: '/(tabs)',
  params: { screen: 'dashboard' },
});

// WITH THIS:
import { getRoleNavigationRoot } from '@/constants/roles';

// In handleLogin function, after successful login:
if (res.isSuccess) {
  const { user } = useAuth(); // Get user from context
  if (user?.role) {
    router.replace(getRoleNavigationRoot(user.role));
  } else {
    router.replace('/(tabs)/dashboard'); // Fallback
  }
}
```

**Actually, better approach - wait for context to update:**

```typescript
if (res.isSuccess) {
  // The login function in auth-context already sets the user
  // So we can get it directly
  const authContext = useAuth();
  
  // Small delay to ensure context is updated
  setTimeout(() => {
    const roleRoute = authContext.user?.role 
      ? getRoleNavigationRoot(authContext.user.role)
      : '/(tabs)/dashboard';
    router.replace(roleRoute);
  }, 100);
}
```

### Step 4: Fix Signup Navigation (5 min)

Update `app/(auth)/signup.tsx` - Find the success handler:

```typescript
// REPLACE THIS:
router.replace({
  pathname: '/(tabs)',
  params: { userRole: formData.role },
});

// WITH THIS:
import { getRoleNavigationRoot } from '@/constants/roles';

// After successful signup:
if (res.isSuccess) {
  // If signup auto-logs in (user is set in context):
  const roleRoute = getRoleNavigationRoot(formData.role);
  router.replace(roleRoute);
  
  // OR if signup doesn't auto-login, show success and go to login:
  // Alert.alert('Success', 'Account created! Please login.', [
  //   { text: 'OK', onPress: () => router.replace('/(auth)/login') }
  // ]);
}
```

### Step 5: Test (8 min)

1. Clear app data / AsyncStorage
2. Launch app → Should go to login ✅
3. Login → Should go to role-based route ✅
4. Logout → Should go to login ✅
5. Close and reopen app (with token) → Should go to role-based route ✅

---

## 🎯 Expected Behavior After Fix

### Scenario 1: First Launch (No Auth)
```
App Launch → /index.tsx → Check auth → Not signed in → Redirect to /login ✅
```

### Scenario 2: Already Logged In
```
App Launch → /index.tsx → Check auth → Signed in → Redirect to role-based route ✅
```

### Scenario 3: After Login
```
Login Screen → Success → Context updated → Redirect to role-based route ✅
```

### Scenario 4: After Signup
```
Signup Screen → Success → Redirect to role-based route (or login if no auto-login) ✅
```

---

## ⚠️ Important Notes

1. **Role Routes That Don't Exist Yet**:
   - `/my-listings` (for sellers) - Will need to create this
   - `/agent-dashboard` (for agents) - Will need to create this
   - `/admin-dashboard` (for admin) - Will need to create this
   
   **Temporary Fix**: Update `getRoleNavigationRoot()` to return existing routes:
   ```typescript
   case 'seller':
     return '/(tabs)/dashboard'; // Temporary, until my-listings exists
   case 'agent':
     return '/(tabs)/dashboard'; // Temporary, until agent-dashboard exists
   case 'admin':
     return '/(tabs)/dashboard'; // Temporary, until admin-dashboard exists
   ```

2. **Loading State**: The loading spinner in index.tsx is important - don't skip it!

3. **Expo Router Redirect**: Make sure you import `Redirect` from `expo-router`, not React Router.

---

## ✅ Checklist

- [ ] Create `app/index.tsx`
- [ ] Remove `unstable_settings.anchor` from `_layout.tsx`
- [ ] Add `index` screen to Stack in `_layout.tsx`
- [ ] Update login navigation
- [ ] Update signup navigation
- [ ] Test all scenarios
- [ ] Update `getRoleNavigationRoot()` for missing routes (temporary)

---

## 🐛 Troubleshooting

### Issue: App still goes to tabs on launch
- **Solution**: Make sure you removed `unstable_settings.anchor`
- **Solution**: Make sure `app/index.tsx` exists and is added to Stack

### Issue: Redirect not working
- **Solution**: Make sure you're importing `Redirect` from `expo-router`
- **Solution**: Check that routes exist (e.g., `/my-listings` might not exist yet)

### Issue: Role-based route doesn't exist
- **Solution**: Temporarily update `getRoleNavigationRoot()` to return existing route (like `/dashboard`)

### Issue: Login redirects to wrong screen
- **Solution**: Check that `useAuth().user.role` is set correctly after login
- **Solution**: Add a small delay before redirect to ensure context is updated

---

**Time Estimate**: 30 minutes  
**Difficulty**: Easy  
**Impact**: HIGH - Fixes critical routing issues

