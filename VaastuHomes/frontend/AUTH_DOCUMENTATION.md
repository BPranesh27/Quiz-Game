# VaastuHomes - Authentication & Authorization Documentation

## Overview
This document describes the authentication and authorization system implemented for the VaastuHomes real estate application.

## Project Structure

```
├── app/
│   └── (auth)/
│       ├── signup.tsx          # Signup page
│       └── login.tsx           # Login page
├── components/
│   └── role-based-view.tsx     # Role-based view components
├── constants/
│   └── roles.ts                # Role definitions and configurations
├── contexts/
│   └── auth-context.tsx        # Authentication context provider
├── hooks/
│   └── use-role-access.ts      # Role-based access control hook
└── utils/
    └── validation.ts           # Form validation utilities
```

## Features Implemented

### 1. **User Registration (Signup)**
- **Location**: `app/(auth)/signup.tsx`
- **Form Fields**:
  - Full Name
  - Username
  - Email
  - Phone Number
  - Password
  - Confirm Password
  - Account Type/Role Selection

- **Validation Rules**:
  - Full Name: 2-50 characters, letters/spaces/hyphens/apostrophes only
  - Username: 3-20 characters, alphanumeric and underscores
  - Email: Valid email format, max 100 characters
  - Phone: Valid international phone format
  - Password: Min 8 characters, 1 uppercase, 1 number, 1 special character
  - Password Confirmation: Must match password

### 2. **User Login**
- **Location**: `app/(auth)/login.tsx`
- **Form Fields**:
  - Email
  - Password
- **Features**:
  - Show/hide password toggle
  - Forgot password link (placeholder)
  - Sign up link for new users

### 3. **Role-Based Access Control (RBAC)**

#### User Roles
- **Buyer** 🏠
  - Can browse and search properties
  - Can save favorite properties
  - Can contact agents
  - Can schedule property tours
  
- **Seller** 📋
  - Can list new properties
  - Can edit own listings
  - Can view inquiries
  - Can upload property media
  
- **Agent** 👨‍💼
  - Can list properties
  - Can view all properties
  - Can contact buyers/sellers
  - Can manage client relationships
  - Can view analytics
  - Can track commissions
  - Can manage team members

- **Admin** (Infrastructure in place)
  - Full system access

#### Permissions System
Each role has specific permissions that control what features they can access:

```typescript
// Example permissions
'view_properties'
'search_properties'
'list_property'
'edit_property'
'view_analytics'
'manage_team'
// ... and more
```

### 4. **Authentication State Management**
- **Provider**: `AuthProvider` in `contexts/auth-context.tsx`
- **Hook**: `useAuth()` for accessing auth state
- **Persistent Storage**: Uses AsyncStorage to maintain user session

### 5. **Form Validation**
- **Location**: `utils/validation.ts`
- **Features**:
  - Comprehensive validation for all signup fields
  - Real-time error display
  - Field-specific and form-wide validation
  - Individual validation functions for reuse

## Usage

### Setup Auth Provider
Wrap your app with `AuthProvider`:

```typescript
import { AuthProvider } from '@/contexts/auth-context';

export default function App() {
  return (
    <AuthProvider>
      {/* Your app content */}
    </AuthProvider>
  );
}
```

### Using Authentication in Components

```typescript
import { useAuth } from '@/contexts/auth-context';

function MyComponent() {
  const { user, isSignedIn, signup, login, logout } = useAuth();

  if (isSignedIn) {
    return <Text>Welcome, {user?.fullName}!</Text>;
  }

  return <Text>Please sign in</Text>;
}
```

### Role-Based Content
Use the `RoleBasedView` component to show content for specific roles:

```typescript
import { RoleBasedView } from '@/components/role-based-view';

<RoleBasedView role="agent">
  <Text>Agent-only content</Text>
</RoleBasedView>

<RoleBasedView role={['seller', 'agent']}>
  <Text>Visible to sellers and agents</Text>
</RoleBasedView>
```

### Using Role Access Hook

```typescript
import { useRoleAccess } from '@/hooks/use-role-access';

function MyComponent() {
  const roleAccess = useRoleAccess();

  if (roleAccess.hasPermission('view_analytics')) {
    return <AnalyticsView />;
  }

  if (roleAccess.isRole('agent')) {
    return <AgentDashboard />;
  }

  return <DefaultView />;
}
```

## API Integration

### Endpoints to Connect

1. **Signup**
   - Method: POST
   - URL: `/api/auth/signup`
   - Body: `{ fullName, username, email, phone, password, role }`
   - Response: `{ userId, token, ... }`

2. **Login**
   - Method: POST
   - URL: `/api/auth/login`
   - Body: `{ email, password }`
   - Response: `{ userId, token, user: {...} }`

3. **Logout** (Optional)
   - Method: POST
   - URL: `/api/auth/logout`
   - Headers: `Authorization: Bearer {token}`

### Updating API Endpoints
Replace `https://your-api.com` in:
- `app/(auth)/signup.tsx` - Line where fetch is called
- `app/(auth)/login.tsx` - Line where fetch is called
- `contexts/auth-context.tsx` - All fetch calls

## UI Styling

### Color Scheme (Real Estate Theme)
- Primary: `#D4A574` (Gold/Tan)
- Secondary: `#8B7355` (Brown)
- Background: Light colors with real estate themed images
- Text: Dark grays for good contrast

### Design Features
- Professional real estate aesthetic
- Real estate background image
- Glass-morphism effect on form card
- Rounded corners and shadows
- Role-based icons for better UX

## Validation Rules Summary

| Field | Rules |
|-------|-------|
| Full Name | 2-50 chars, letters/spaces/hyphens/apostrophes |
| Username | 3-20 chars, alphanumeric + underscore |
| Email | Valid format, max 100 chars |
| Phone | Valid international format |
| Password | 8+ chars, 1 upper, 1 lower, 1 number, 1 special |

## Next Steps

1. **Backend Integration**
   - Update API endpoints in signup/login screens
   - Ensure backend returns user data with token
   - Implement token refresh mechanism

2. **Additional Features**
   - Email verification
   - Forgot password flow
   - Profile completion after signup
   - Social authentication options
   - Two-factor authentication

3. **Role-Specific Screens**
   - Create role-specific tab navigation
   - Implement buyer dashboard
   - Implement seller dashboard
   - Implement agent dashboard
   - Implement admin dashboard

4. **Security Enhancements**
   - Implement token refresh
   - Add request/response interceptors
   - Secure token storage
   - SSL pinning
   - Rate limiting

5. **Testing**
   - Unit tests for validation functions
   - Integration tests for auth flow
   - Role-based access tests
   - E2E tests for signup/login

## Dependencies

Make sure you have these installed:

```bash
npm install @react-native-async-storage/async-storage
npm install expo-router
```

## Troubleshooting

### Validation Errors
- Check console for specific validation error messages
- Each field has detailed error text shown in UI

### API Connection Issues
- Verify API endpoints are correct
- Check network connectivity
- Look for CORS issues if using web

### Auth State Not Persisting
- Ensure AsyncStorage is set up correctly
- Check browser/device storage permissions

## File References

- Form validation: [utils/validation.ts](utils/validation.ts)
- User roles: [constants/roles.ts](constants/roles.ts)
- Auth context: [contexts/auth-context.tsx](contexts/auth-context.tsx)
- Role access hook: [hooks/use-role-access.ts](hooks/use-role-access.ts)
- Signup screen: [app/(auth)/signup.tsx](app/(auth)/signup.tsx)
- Login screen: [app/(auth)/login.tsx](app/(auth)/login.tsx)
- Role-based components: [components/role-based-view.tsx](components/role-based-view.tsx)
