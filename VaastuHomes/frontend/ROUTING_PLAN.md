# 🗺️ VaastuHomes CRM - Complete Routing Plan

**Status**: 📋 **PLAN FOR REVIEW**  
**Date**: December 2025

---

## 📌 Executive Summary

This document outlines the **complete routing structure** for the VaastuHomes CRM application. The current routing has critical issues and needs a complete restructure. This plan provides the correct architecture for:

- ✅ Authentication flow
- ✅ Role-based navigation
- ✅ Protected routes
- ✅ Initial app routing
- ✅ Complete file structure

**Please review and confirm this plan before implementation.**

---

## ❌ Current Issues (What's Wrong)

### Problem 1: No Initial Route Handler
- ❌ Missing `app/index.tsx` file
- ❌ App uses `unstable_settings.anchor = '(tabs)'` which forces tabs route
- ❌ No authentication check on app startup

### Problem 2: No Authentication Guard
- ❌ Unauthenticated users can access all tabs
- ❌ No protected route wrapper
- ❌ Security vulnerability

### Problem 3: Wrong Navigation Flow
- ❌ Login/Signup don't use role-based routing
- ❌ All users go to same screen after login
- ❌ Signup goes to wrong route

### Problem 4: Missing Routes
- ❌ Role-specific routes don't exist (my-listings, agent-dashboard, etc.)
- ❌ Tab structure doesn't match role requirements

---

## ✅ Proposed Correct Routing Structure

### 📁 Complete File Structure

```
app/
├── _layout.tsx                    # ✅ Root Stack Navigator (UPDATED)
├── index.tsx                      # ✅ NEW: Initial route handler (AUTH CHECK)
│
├── (auth)/                        # ✅ Auth Stack (Unauthenticated)
│   ├── _layout.tsx               # ✅ NEW: Auth layout (redirect if logged in)
│   ├── login.tsx                 # Route: /login
│   ├── signup.tsx                # Route: /signup
│   └── forgot-password.tsx       # Route: /forgot-password
│
├── (tabs)/                        # ✅ Main App Tabs (Authenticated Only)
│   ├── _layout.tsx               # ✅ UPDATED: Dynamic tabs based on role
│   │
│   ├── # BUYER ROUTES
│   ├── explore.tsx               # ✅ EXISTS: Browse properties
│   ├── favorites.tsx             # ✅ NEW: Saved properties
│   │
│   ├── # SELLER ROUTES
│   ├── my-listings.tsx           # ✅ NEW: Seller's property listings
│   ├── inquiries.tsx             # ✅ NEW: Property inquiries
│   │
│   ├── # AGENT ROUTES
│   ├── agent-dashboard.tsx       # ✅ NEW: Agent dashboard
│   ├── clients.tsx               # ✅ NEW: Manage clients
│   ├── properties.tsx            # ✅ NEW: Manage properties
│   ├── analytics.tsx             # ✅ NEW: Analytics & reports
│   │
│   ├── # ADMIN ROUTES
│   ├── admin-dashboard.tsx       # ✅ NEW: Admin dashboard
│   ├── users.tsx                 # ✅ NEW: User management
│   ├── reports.tsx               # ✅ NEW: System reports
│   ├── settings.tsx              # ✅ NEW: System settings
│   │
│   ├── # COMMON ROUTES (All Roles)
│   ├── messages.tsx              # ✅ NEW: Messages/chat
│   ├── profile.tsx               # ✅ NEW: User profile
│   │
│   └── # OLD ROUTES (TO REMOVE/REPLACE)
│   ├── index.tsx                 # ❌ REMOVE: Template content
│   └── dashboard.tsx             # ⚠️ KEEP: General dashboard (or remove if not needed)
│
├── property/                      # ✅ NEW: Property detail routes
│   ├── [id].tsx                  # ✅ NEW: Property detail page
│   └── add.tsx                   # ✅ NEW: Add new property (seller/agent)
│
├── customer/                      # ✅ NEW: Customer routes (agent/admin)
│   ├── [id].tsx                  # ✅ NEW: Customer detail
│   └── add.tsx                   # ✅ NEW: Add customer
│
├── enquiry/                       # ✅ NEW: Enquiry routes
│   └── [id].tsx                  # ✅ NEW: Enquiry detail
│
└── modal.tsx                      # ✅ KEEP: Modal screen
```

---

## 🔀 Routing Flow Architecture

### Flow 1: App Startup

```
┌─────────────────┐
│   App Launch    │
└────────┬────────┘
         │
         ▼
┌─────────────────────────────┐
│  app/_layout.tsx            │
│  - ThemeProvider            │
│  - AuthProvider             │
│  - Stack Navigator          │
└────────┬────────────────────┘
         │
         ▼
┌─────────────────────────────┐
│  app/index.tsx              │ ← NEW: Initial Route Handler
│  - Check auth state         │
│  - Check loading state      │
└────────┬────────────────────┘
         │
    ┌────┴────┐
    │         │
    ▼         ▼
┌────────┐  ┌──────────────┐
│ LOADING│  │ Auth Check   │
│ Screen │  └──────┬───────┘
└────────┘         │
              ┌────┴────┐
              │         │
              ▼         ▼
        ┌─────────┐  ┌──────────────┐
        │ NOT AUTH│  │ AUTHENTICATED│
        └────┬────┘  └──────┬───────┘
             │              │
             ▼              ▼
    ┌─────────────────┐  ┌─────────────────────────┐
    │ /(auth)/login   │  │ getRoleNavigationRoot() │
    │ Redirect        │  │ Role-based route        │
    └─────────────────┘  └───────────┬─────────────┘
                                     │
                        ┌────────────┼────────────┬────────────┐
                        │            │            │            │
                        ▼            ▼            ▼            ▼
                  ┌──────────┐ ┌──────────┐ ┌──────────┐ ┌──────────┐
                  │ /explore │ │/my-      │ │/agent-   │ │/admin-   │
                  │ (Buyer)  │ │listings  │ │dashboard │ │dashboard │
                  └──────────┘ │(Seller)  │ └──────────┘ └──────────┘
                               └──────────┘
```

### Flow 2: Authentication Flow

```
┌──────────────────────┐
│  Login/Signup Screen │
└──────────┬───────────┘
           │
           ▼
┌──────────────────────┐
│  User submits form   │
└──────────┬───────────┘
           │
           ▼
┌──────────────────────┐
│  API Call            │
│  - Login/Signup      │
└──────────┬───────────┘
           │
      ┌────┴────┐
      │         │
      ▼         ▼
┌─────────┐  ┌──────────┐
│ SUCCESS │  │ FAILURE  │
└────┬────┘  └────┬─────┘
     │            │
     ▼            ▼
┌─────────────────────┐  ┌──────────────┐
│ Update AuthContext  │  │ Show Error   │
│ - Store token       │  │ Stay on form │
│ - Set user data     │  └──────────────┘
│ - Set isSignedIn    │
└──────────┬──────────┘
           │
           ▼
┌──────────────────────┐
│ Get user role        │
└──────────┬───────────┘
           │
           ▼
┌──────────────────────┐
│ router.replace(      │
│   getRoleNavigation  │
│   Root(user.role)    │
│ )                    │
└──────────┬───────────┘
           │
           ▼
┌──────────────────────┐
│ Navigate to role-    │
│ based route          │
└──────────────────────┘
```

### Flow 3: Protected Routes

```
┌──────────────────────┐
│  User tries to       │
│  access /(tabs)/*    │
└──────────┬───────────┘
           │
           ▼
┌──────────────────────┐
│  ProtectedRoute      │ ← NEW: Route Guard Component
│  Wrapper checks:     │
│  - isSignedIn        │
│  - loading state     │
└──────────┬───────────┘
           │
      ┌────┴────┐
      │         │
      ▼         ▼
┌─────────┐  ┌──────────────┐
│ NOT AUTH│  │ AUTHENTICATED│
└────┬────┘  └──────┬───────┘
     │              │
     ▼              ▼
┌──────────────┐  ┌─────────────────┐
│ Redirect to  │  │ Render protected│
│ /(auth)/login│  │ route content   │
└──────────────┘  └─────────────────┘
```

---

## 🎯 Route Definitions

### Public Routes (Unauthenticated)

| Route | File | Description | Guard |
|-------|------|-------------|-------|
| `/` | `app/index.tsx` | Initial route (auth check) | None (redirects) |
| `/login` | `app/(auth)/login.tsx` | Login screen | Auth guard (redirect if logged in) |
| `/signup` | `app/(auth)/signup.tsx` | Signup screen | Auth guard (redirect if logged in) |
| `/forgot-password` | `app/(auth)/forgot-password.tsx` | Password reset | Auth guard |

### Protected Routes (Authenticated)

#### Tab Routes (Main Navigation)

##### Buyer Routes
| Route | File | Tab Name | Icon | Description |
|-------|------|----------|------|-------------|
| `/(tabs)/explore` | `app/(tabs)/explore.tsx` | Explore | 🔍 | Browse properties |
| `/(tabs)/favorites` | `app/(tabs)/favorites.tsx` | Favorites | ⭐ | Saved properties |
| `/(tabs)/messages` | `app/(tabs)/messages.tsx` | Messages | 💬 | Messages/chat |
| `/(tabs)/profile` | `app/(tabs)/profile.tsx` | Profile | 👤 | User profile |

##### Seller Routes
| Route | File | Tab Name | Icon | Description |
|-------|------|----------|------|-------------|
| `/(tabs)/my-listings` | `app/(tabs)/my-listings.tsx` | My Listings | 📋 | Seller's properties |
| `/(tabs)/inquiries` | `app/(tabs)/inquiries.tsx` | Inquiries | 📥 | Property inquiries |
| `/(tabs)/messages` | `app/(tabs)/messages.tsx` | Messages | 💬 | Messages/chat |
| `/(tabs)/profile` | `app/(tabs)/profile.tsx` | Profile | 👤 | User profile |

##### Agent Routes
| Route | File | Tab Name | Icon | Description |
|-------|------|----------|------|-------------|
| `/(tabs)/agent-dashboard` | `app/(tabs)/agent-dashboard.tsx` | Dashboard | 📊 | Agent dashboard |
| `/(tabs)/clients` | `app/(tabs)/clients.tsx` | Clients | 👥 | Manage clients |
| `/(tabs)/properties` | `app/(tabs)/properties.tsx` | Properties | 🏠 | Manage properties |
| `/(tabs)/messages` | `app/(tabs)/messages.tsx` | Messages | 💬 | Messages/chat |
| `/(tabs)/analytics` | `app/(tabs)/analytics.tsx` | Analytics | 📈 | Analytics & reports |
| `/(tabs)/profile` | `app/(tabs)/profile.tsx` | Profile | 👤 | User profile |

##### Admin Routes
| Route | File | Tab Name | Icon | Description |
|-------|------|----------|------|-------------|
| `/(tabs)/admin-dashboard` | `app/(tabs)/admin-dashboard.tsx` | Dashboard | 📊 | Admin dashboard |
| `/(tabs)/users` | `app/(tabs)/users.tsx` | Users | 👥 | User management |
| `/(tabs)/reports` | `app/(tabs)/reports.tsx` | Reports | 📄 | System reports |
| `/(tabs)/settings` | `app/(tabs)/settings.tsx` | Settings | ⚙️ | System settings |
| `/(tabs)/profile` | `app/(tabs)/profile.tsx` | Profile | 👤 | User profile |

#### Detail Routes (Stack Navigation)

| Route | File | Description | Access |
|-------|------|-------------|--------|
| `/property/[id]` | `app/property/[id].tsx` | Property detail | All authenticated |
| `/property/add` | `app/property/add.tsx` | Add property | Seller, Agent, Admin |
| `/customer/[id]` | `app/customer/[id].tsx` | Customer detail | Agent, Admin |
| `/customer/add` | `app/customer/add.tsx` | Add customer | Agent, Admin |
| `/enquiry/[id]` | `app/enquiry/[id].tsx` | Enquiry detail | All authenticated |

---

## 🔐 Route Protection Strategy

### Level 1: Initial Route Guard (`app/index.tsx`)
- **Purpose**: First check on app startup
- **Action**: Redirect to auth if not logged in, redirect to role route if logged in

### Level 2: Auth Group Guard (`app/(auth)/_layout.tsx`)
- **Purpose**: Prevent logged-in users from accessing auth screens
- **Action**: Redirect to role-based route if already logged in

### Level 3: Protected Route Wrapper (`components/protected-route.tsx`)
- **Purpose**: Protect tab routes and detail routes
- **Action**: Redirect to login if not authenticated

### Level 4: Role-Based Tab Visibility (`app/(tabs)/_layout.tsx`)
- **Purpose**: Show only relevant tabs for user role
- **Action**: Conditionally render tabs based on `getRoleTabs(user.role)`

---

## 📋 Implementation Plan

### Phase 1: Core Routing Infrastructure (Priority 1) 🔴 CRITICAL

#### 1.1 Create Initial Route Handler
- [ ] Create `app/index.tsx`
- [ ] Implement auth state check
- [ ] Implement loading state
- [ ] Implement redirect logic

#### 1.2 Update Root Layout
- [ ] Remove `unstable_settings.anchor`
- [ ] Add `index` screen to Stack
- [ ] Ensure proper Stack order

#### 1.3 Create Auth Layout Guard
- [ ] Create `app/(auth)/_layout.tsx`
- [ ] Implement redirect if logged in
- [ ] Prevent access to auth screens when authenticated

#### 1.4 Create Protected Route Component
- [ ] Create `components/protected-route.tsx`
- [ ] Implement auth check
- [ ] Implement redirect logic

#### 1.5 Update Tab Layout with Protection
- [ ] Wrap tabs with ProtectedRoute
- [ ] Implement role-based tab visibility
- [ ] Remove unused template tabs

### Phase 2: Navigation Updates (Priority 2) 🟡 HIGH

#### 2.1 Update Login Navigation
- [ ] Use `getRoleNavigationRoot()` in login
- [ ] Remove hardcoded dashboard route
- [ ] Add proper error handling

#### 2.2 Update Signup Navigation
- [ ] Use `getRoleNavigationRoot()` in signup
- [ ] Handle auto-login scenario
- [ ] Handle manual login scenario

#### 2.3 Update Logout Flow
- [ ] Clear AsyncStorage
- [ ] Update AuthContext
- [ ] Redirect to login

### Phase 3: Route Creation (Priority 3) 🟢 MEDIUM

#### 3.1 Create Buyer Routes
- [ ] Create `app/(tabs)/favorites.tsx`
- [ ] Update `app/(tabs)/explore.tsx` (remove template)
- [ ] Create `app/(tabs)/messages.tsx`
- [ ] Create `app/(tabs)/profile.tsx`

#### 3.2 Create Seller Routes
- [ ] Create `app/(tabs)/my-listings.tsx`
- [ ] Create `app/(tabs)/inquiries.tsx`
- [ ] Create `app/(tabs)/messages.tsx`
- [ ] Create `app/(tabs)/profile.tsx`

#### 3.3 Create Agent Routes
- [ ] Create `app/(tabs)/agent-dashboard.tsx`
- [ ] Create `app/(tabs)/clients.tsx`
- [ ] Create `app/(tabs)/properties.tsx`
- [ ] Create `app/(tabs)/analytics.tsx`
- [ ] Create `app/(tabs)/messages.tsx`
- [ ] Create `app/(tabs)/profile.tsx`

#### 3.4 Create Admin Routes
- [ ] Create `app/(tabs)/admin-dashboard.tsx`
- [ ] Create `app/(tabs)/users.tsx`
- [ ] Create `app/(tabs)/reports.tsx`
- [ ] Create `app/(tabs)/settings.tsx`
- [ ] Create `app/(tabs)/profile.tsx`

#### 3.5 Create Detail Routes
- [ ] Create `app/property/[id].tsx`
- [ ] Create `app/property/add.tsx`
- [ ] Create `app/customer/[id].tsx`
- [ ] Create `app/customer/add.tsx`
- [ ] Create `app/enquiry/[id].tsx`

### Phase 4: Cleanup (Priority 4) 🔵 LOW

#### 4.1 Remove Unused Files
- [ ] Delete `app/dashboard.tsx` (duplicate)
- [ ] Remove template content from `app/(tabs)/index.tsx` or delete it
- [ ] Clean up unused routes

#### 4.2 Update Constants
- [ ] Create `constants/routes.ts` for route constants
- [ ] Update `constants/roles.ts` if needed
- [ ] Ensure route consistency

---

## 🎨 Visual Route Structure

```
app/
│
├── index.tsx ────────────────┐
│                            │
├── (auth)/                  │
│   ├── _layout.tsx          │
│   ├── login.tsx            │
│   ├── signup.tsx           │
│   └── forgot-password.tsx  │
│                            │
├── (tabs)/                  │
│   ├── _layout.tsx          │
│   │                        │
│   ├── # BUYER              │
│   ├── explore.tsx ─────────┼───┐
│   ├── favorites.tsx ───────┼───┤
│   │                        │   │
│   ├── # SELLER             │   │
│   ├── my-listings.tsx ─────┼───┤
│   ├── inquiries.tsx ───────┼───┤
│   │                        │   │
│   ├── # AGENT              │   │
│   ├── agent-dashboard.tsx ─┼───┤
│   ├── clients.tsx ─────────┼───┤
│   ├── properties.tsx ──────┼───┤
│   ├── analytics.tsx ───────┼───┤
│   │                        │   │
│   ├── # ADMIN              │   │
│   ├── admin-dashboard.tsx ─┼───┤
│   ├── users.tsx ───────────┼───┤
│   ├── reports.tsx ─────────┼───┤
│   ├── settings.tsx ────────┼───┤
│   │                        │   │
│   └── # COMMON             │   │
│       ├── messages.tsx ────┼───┤
│       └── profile.tsx ─────┘   │
│                                │
├── property/                    │
│   ├── [id].tsx                │
│   └── add.tsx                 │
│                                │
├── customer/                    │
│   ├── [id].tsx                │
│   └── add.tsx                 │
│                                │
└── enquiry/                     │
    └── [id].tsx                │
                                │
Protected Routes (All) ──────────┘
```

---

## ✅ Key Improvements

### 1. Proper Authentication Flow
- ✅ Initial route checks auth state
- ✅ Auth screens redirect if logged in
- ✅ Protected routes require authentication
- ✅ Role-based navigation after login

### 2. Role-Based Access
- ✅ Each role sees only relevant tabs
- ✅ Navigation routes are role-specific
- ✅ Dashboard routes match role permissions

### 3. Security
- ✅ Multiple layers of route protection
- ✅ Unauthenticated users can't access protected routes
- ✅ Authenticated users can't access auth screens

### 4. Scalability
- ✅ Easy to add new routes
- ✅ Easy to add new roles
- ✅ Clear route organization
- ✅ Consistent routing patterns

---

## 📝 Route Constants (Recommended)

Create `constants/routes.ts`:

```typescript
export const ROUTES = {
  // Public
  INDEX: '/',
  LOGIN: '/(auth)/login',
  SIGNUP: '/(auth)/signup',
  FORGOT_PASSWORD: '/(auth)/forgot-password',
  
  // Buyer
  EXPLORE: '/(tabs)/explore',
  FAVORITES: '/(tabs)/favorites',
  
  // Seller
  MY_LISTINGS: '/(tabs)/my-listings',
  INQUIRIES: '/(tabs)/inquiries',
  
  // Agent
  AGENT_DASHBOARD: '/(tabs)/agent-dashboard',
  CLIENTS: '/(tabs)/clients',
  PROPERTIES: '/(tabs)/properties',
  ANALYTICS: '/(tabs)/analytics',
  
  // Admin
  ADMIN_DASHBOARD: '/(tabs)/admin-dashboard',
  USERS: '/(tabs)/users',
  REPORTS: '/(tabs)/reports',
  SETTINGS: '/(tabs)/settings',
  
  // Common
  MESSAGES: '/(tabs)/messages',
  PROFILE: '/(tabs)/profile',
  
  // Detail Routes
  PROPERTY_DETAIL: (id: string) => `/property/${id}`,
  PROPERTY_ADD: '/property/add',
  CUSTOMER_DETAIL: (id: string) => `/customer/${id}`,
  CUSTOMER_ADD: '/customer/add',
  ENQUIRY_DETAIL: (id: string) => `/enquiry/${id}`,
} as const;
```

---

## 🧪 Testing Checklist

### Authentication Flow
- [ ] App launch without token → redirects to login
- [ ] App launch with token → redirects to role-based route
- [ ] Login success → redirects to role-based route
- [ ] Signup success → redirects to role-based route (or login)
- [ ] Logout → redirects to login
- [ ] Access auth screen when logged in → redirects to role route

### Route Protection
- [ ] Access tabs without auth → redirects to login
- [ ] Access detail routes without auth → redirects to login
- [ ] Access protected routes with auth → shows content

### Role-Based Navigation
- [ ] Buyer login → sees buyer tabs → lands on explore
- [ ] Seller login → sees seller tabs → lands on my-listings
- [ ] Agent login → sees agent tabs → lands on agent-dashboard
- [ ] Admin login → sees admin tabs → lands on admin-dashboard

### Tab Visibility
- [ ] Buyer sees: explore, favorites, messages, profile
- [ ] Seller sees: my-listings, inquiries, messages, profile
- [ ] Agent sees: agent-dashboard, clients, properties, messages, analytics, profile
- [ ] Admin sees: admin-dashboard, users, reports, settings, profile

---

## ⏱️ Estimated Implementation Time

| Phase | Tasks | Estimated Time |
|-------|-------|----------------|
| Phase 1: Core Infrastructure | 5 tasks | 2-3 hours |
| Phase 2: Navigation Updates | 3 tasks | 1 hour |
| Phase 3: Route Creation | 15+ routes | 6-8 hours |
| Phase 4: Cleanup | 2 tasks | 1 hour |
| **TOTAL** | **~25 tasks** | **10-13 hours** |

---

## 🎯 Success Criteria

✅ **Routing is correct when:**
1. Unauthenticated users can only access auth screens
2. Authenticated users can only access their role-specific routes
3. App startup correctly routes based on auth state
4. Login/Signup correctly route to role-based screens
5. Each role sees only their relevant tabs
6. Protected routes are properly guarded
7. Navigation is smooth and intuitive

---

## ❓ Questions for Review

1. **Dashboard Route**: Should we keep the general `dashboard.tsx` or remove it since we have role-specific dashboards?

2. **Detail Routes**: Do you want property/customer/enquiry details as separate routes or modals?

3. **Tab Limits**: Expo Router has a 5-tab limit. Should we use a drawer/menu for additional navigation for roles with more tabs (Agent has 6, Admin has 5)?

4. **Default Tab**: For roles with multiple tabs, which should be the default/initial tab?

5. **Profile Route**: Should profile be a tab for all roles, or a stack screen accessible from settings/menu?

---

## ✅ Confirmation

**Please review this plan and confirm:**
- [ ] The routing structure looks correct
- [ ] All required routes are included
- [ ] The flow makes sense
- [ ] You're ready to proceed with implementation

**Once confirmed, we'll implement this routing structure step by step.**

---

**Last Updated**: December 2025  
**Status**: ⏳ Awaiting Review & Confirmation

