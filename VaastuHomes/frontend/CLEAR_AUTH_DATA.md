# 🔓 How to Clear Authentication Data for Testing

If the app is opening `/explore` (or any route) directly, it's because you have **cached authentication data** from a previous session. This is **correct behavior** - the routing system is working!

To test the login flow, you need to clear the cached auth data.

---

## 🌐 For Web (Browser)

### Method 1: Browser DevTools (Recommended)

1. Open your app in browser (`http://localhost:8081`)
2. Press **F12** to open DevTools
3. Go to **Application** tab (Chrome) or **Storage** tab (Firefox)
4. Click **Local Storage** → `http://localhost:8081`
5. Find and **delete** these keys:
   - `user`
   - `authToken`
6. **Refresh the page** (F5)
7. ✅ Should now go to `/login`

### Method 2: Browser Console

1. Open DevTools (F12)
2. Go to **Console** tab
3. Paste and run:
   ```javascript
   localStorage.removeItem('user');
   localStorage.removeItem('authToken');
   location.reload();
   ```
4. ✅ Should now go to `/login`

### Method 3: Incognito/Private Mode

1. Open browser in **Incognito** (Chrome) or **Private** (Firefox) mode
2. Navigate to `http://localhost:8081`
3. ✅ No cached data → Should go to `/login`

---

## 📱 For React Native (Mobile/Emulator)

### Method 1: Use AsyncStorage (Programmatic)

Add this temporary code to any component:

```typescript
import AsyncStorage from '@react-native-async-storage/async-storage';

// Clear auth data
const clearAuth = async () => {
  await AsyncStorage.removeItem('user');
  await AsyncStorage.removeItem('authToken');
  // Reload app or navigate to login
};
```

### Method 2: Uninstall and Reinstall App

1. Uninstall the app from device/emulator
2. Reinstall and run
3. ✅ No cached data → Should go to `/login`

---

## 🧪 Quick Test Checklist

After clearing auth data:

- [ ] App opens → Shows brief loading spinner
- [ ] Redirects to `/login` (not `/explore`)
- [ ] Login screen appears
- [ ] Can enter credentials and login
- [ ] After login → Redirects to role-based route

---

## ✅ Verify Routing is Working

### Test 1: No Auth (Should show Login)
1. Clear storage
2. Start app
3. **Expected**: `/login` ✅

### Test 2: Login as Buyer (Should go to Explore)
1. Login with buyer credentials
2. **Expected**: `/explore` ✅

### Test 3: Login as Seller (Should go to My Listings)
1. Login with seller credentials
2. **Expected**: `/my-listings` ✅

### Test 4: Login as Agent (Should go to Agent Dashboard)
1. Login with agent credentials
2. **Expected**: `/agent-dashboard` ✅

### Test 5: Login as Admin (Should go to Admin Dashboard)
1. Login with admin credentials
2. **Expected**: `/admin-dashboard` ✅

---

## 🔍 Understanding the Flow

```
App Launch
  ↓
app/index.tsx (Initial Route Handler)
  ↓
AuthContext checks AsyncStorage
  ↓
┌─────────────────┬──────────────────┐
│   Has Auth      │   No Auth        │
│   Data?         │   Data?          │
└────────┬────────┴────────┬─────────┘
         │                 │
         ▼                 ▼
  Redirect to          Redirect to
  Role Route          /(auth)/login
  (e.g., /explore)    (Login Screen)
```

---

## 📝 Summary

**Current Behavior (`/explore` opens directly):**
- ✅ This is **CORRECT** if you have cached auth data
- ✅ User is already logged in
- ✅ System redirecting to role-based route correctly

**To Test Login Flow:**
- Clear browser storage/localStorage
- Use incognito mode
- Or log out first

**The routing implementation is working correctly!** 🎉

---

**Need Help?**
- Check browser console for any errors
- Verify `app/index.tsx` exists and is correct
- Check that `app/_layout.tsx` includes index screen in Stack

