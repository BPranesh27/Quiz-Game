# 🔍 Routing Debug Guide

## Issue: App Opens `/explore` Directly

If your app is opening `/explore` (or any role-based route) directly on startup, this is **CORRECT BEHAVIOR** if you have cached authentication data.

### Why This Happens

1. **App starts** → `app/index.tsx` loads
2. **AuthContext checks AsyncStorage** → Finds user token/data from previous session
3. **User is authenticated** → `isSignedIn = true`
4. **Redirects to role-based route** → For buyer role, that's `/explore`
5. **User sees `/explore`** ✅

### Expected Behavior

**If you have cached auth data:**
- ✅ App opens → Redirects to role-based route (e.g., `/explore` for buyers)
- ✅ This is correct! User is already logged in

**If you DON'T have cached auth data:**
- ✅ App opens → Shows loading spinner briefly → Redirects to `/login`
- ✅ This is correct! User needs to log in

---

## How to Test the Full Flow

### Option 1: Clear Browser Storage (Web)

1. Open DevTools (F12)
2. Go to **Application** tab (Chrome) or **Storage** tab (Firefox)
3. Click **Local Storage** → `http://localhost:8081`
4. Delete `user` and `authToken` keys
5. Refresh the page
6. Should now go to `/login` ✅

### Option 2: Clear AsyncStorage Programmatically

Add a temporary button to clear storage:

```typescript
// In any component, add:
import AsyncStorage from '@react-native-async-storage/async-storage';

const clearAuth = async () => {
  await AsyncStorage.removeItem('user');
  await AsyncStorage.removeItem('authToken');
  // Reload app
};
```

### Option 3: Use Browser Incognito/Private Mode

1. Open browser in incognito/private mode
2. Navigate to `http://localhost:8081`
3. No cached data → Should go to `/login` ✅

---

## Verify the Flow is Working

### Test Case 1: No Auth (Should go to Login)
1. Clear all storage/cache
2. Start app
3. **Expected**: Brief loading → `/login` ✅

### Test Case 2: With Auth - Buyer Role (Should go to Explore)
1. Login as buyer
2. Close app
3. Restart app
4. **Expected**: Brief loading → `/explore` ✅

### Test Case 3: With Auth - Seller Role (Should go to My Listings)
1. Login as seller
2. Close app
3. Restart app
4. **Expected**: Brief loading → `/my-listings` ✅

---

## Current Flow Breakdown

```
App Launch
  ↓
app/index.tsx (Initial Route Handler)
  ↓
AuthContext checks AsyncStorage
  ↓
IF user token found:
  ├─→ Set isSignedIn = true
  ├─→ Set user = { ...userData, role: 'buyer' }
  └─→ Redirect to getRoleNavigationRoot('buyer')
       ↓
       '/(tabs)/explore'
       ↓
       User sees /explore ✅

IF no user token:
  ├─→ Set isSignedIn = false
  ├─→ Set user = null
  └─→ Redirect to /(auth)/login
       ↓
       User sees /login ✅
```

---

## Quick Check: Is Your Route Working?

### Check 1: Verify index.tsx exists
```bash
# Should see the file
ls app/index.tsx
```

### Check 2: Check if you're logged in
Open browser console (F12) and check:
```javascript
// Check if there's stored auth data
localStorage.getItem('user')
localStorage.getItem('authToken')
```

If these return values, you're logged in! That's why it goes to `/explore`.

---

## If You Want to Force Login Screen

### Temporary: Comment out auth check

**⚠️ Only for testing! Don't commit this!**

In `app/index.tsx`:
```typescript
export default function Index() {
  const { isSignedIn, user, loading } = useAuth();

  // FORCE LOGIN (TEMPORARY - FOR TESTING ONLY)
  return <Redirect href="/(auth)/login" />;
  
  // ... rest of code commented out
}
```

---

## Summary

**If app opens `/explore` directly:**
- ✅ This is **CORRECT** if you have cached auth data
- ✅ User is already logged in as buyer
- ✅ System is working as designed

**To see login screen:**
- Clear browser storage/cache
- Or use incognito mode
- Or log out first

The routing is working correctly! 🎉

