import { API_HEADERS, ApiResponse, AUTH_ENDPOINTS, SignupResponse } from '@/constants/api';
import { UserRole } from '@/constants/roles';
import AsyncStorage from '@react-native-async-storage/async-storage';
import React, { createContext, ReactNode, useContext, useEffect, useState } from 'react';

export interface AuthUser {
  id: string;
  fullName: string;
  username: string;
  email: string;
  phone: string;
  role: UserRole;
  token: string;
}

interface AuthContextType {
  user: AuthUser | null;
  loading: boolean;
  isSignedIn: boolean;
  signup: (userData: SignupData) => Promise<ApiResponse<SignupResponse>>;
  login: (email: string, password: string) => Promise<ApiResponse<any>>;
  logout: () => Promise<void>;
  updateUser: (userData: Partial<AuthUser>) => Promise<void>;
}

export interface SignupData {
  fullName: string;
  username: string;
  email: string;
  phone: string;
  password: string;
  role: UserRole;
}

const AuthContext = createContext<AuthContextType | undefined>(undefined);

export const AuthProvider: React.FC<{ children: ReactNode }> = ({ children }) => {
  const [user, setUser] = useState<AuthUser | null>(null);
  const [loading, setLoading] = useState(true);

  // Initialize auth state from storage
  useEffect(() => {
    const bootstrapAsync = async () => {
      try {
        const userStr = await AsyncStorage.getItem('user');
        const token = await AsyncStorage.getItem('authToken');

        if (userStr && token) {
          setUser(JSON.parse(userStr));
        }
      } catch (error) {
        console.error('Failed to restore token:', error);
      } finally {
        setLoading(false);
      }
    };

    bootstrapAsync();
  }, []);

  const signup = async (userData: SignupData) => {
    setLoading(true);
    try {
      const response = await fetch(AUTH_ENDPOINTS.SIGNUP, {
        method: 'POST',
        headers: API_HEADERS,
        body: JSON.stringify({
          fullName: userData.fullName,
          username: userData.username,
          email: userData.email,
          phone: userData.phone,
          password: userData.password,
        }),
      });

      // Handle HTTP errors
      if (response.status === 405) {
        throw new Error(
          'CORS Error: Backend does not allow signup requests. Ensure CORS is configured on the backend to allow requests from the frontend.'
        );
      }

      if (!response.ok) {
        throw new Error(`Network error: ${response.status} ${response.statusText}`);
      }

      const data: ApiResponse<SignupResponse> = await response.json();

      if (data.isSuccess && data.result) {
        // Generate a temporary token if backend doesn't return one yet
        const token = data.result.token || `temp_${data.result.userId}_${Date.now()}`;
        
        const authUser: AuthUser = {
          id: String(data.result.userId),
          fullName: data.result.fullName,
          username: data.result.username,
          email: data.result.email,
          phone: data.result.phone,
          role: userData.role, // Use the role from signup form since API doesn't return it
          token,
        };

        // Store user and token
        await AsyncStorage.setItem('user', JSON.stringify(authUser));
        await AsyncStorage.setItem('authToken', token);

        setUser(authUser);
        // Return backend response so callers can show messages
        return data;
      } else {
        throw new Error(data.message || 'Signup failed');
      }
    } catch (error: any) {
      // Provide detailed error messages for debugging
      if (error instanceof TypeError) {
        // Network/connection error
        throw new Error(
          `Connection Error: Cannot reach backend at ${AUTH_ENDPOINTS.SIGNUP}. Check if backend is running.`
        );
      }
      throw error;
    } finally {
      setLoading(false);
    }
  };

  const login = async (email: string, password: string) => {
    setLoading(true);
    try {
      const response = await fetch(AUTH_ENDPOINTS.LOGIN, {
        method: 'POST',
        headers: API_HEADERS,
        body: JSON.stringify({ email, password }),
      });

      // Try to parse JSON safely
      let data: any = undefined;
      try {
        data = await response.json();
      } catch (jsonError) {
        // Non-JSON response
        data = undefined;
      }

      // Basic response shape fallback
      const isSuccess = (data && typeof data.isSuccess === 'boolean') ? data.isSuccess : response.ok;

      // Normalize result object from common response shapes
      const result = (data && (data.result ?? data.data)) ?? data ?? undefined;

      // Extract token and user fields defensively from multiple possible keys
      const token = result?.token ?? result?.accessToken ?? result?.access_token ?? data?.token ?? data?.accessToken;
      const userId = result?.userId ?? result?.id ?? data?.userId ?? data?.id;
      const fullName = result?.fullName ?? result?.name ?? data?.fullName ?? data?.name;
      const username = result?.username ?? result?.userName ?? data?.username ?? data?.userName;
      const emailRes = result?.email ?? data?.email ?? email;
      const phone = result?.phone ?? data?.phone ?? '';
      const role = result?.role ?? data?.role ?? 'buyer';

      // If the backend indicates success, persist a user object (even if partial)
      if (isSuccess) {
        const resolvedToken = token ?? `temp_${userId ?? 'unknown'}_${Date.now()}`;

        const authUser: AuthUser = {
          id: String(userId ?? ''),
          fullName: String(fullName ?? ''),
          username: String(username ?? ''),
          email: String(emailRes ?? ''),
          phone: String(phone ?? ''),
          role: (role as UserRole) || 'buyer',
          token: String(resolvedToken),
        };

        try {
          await AsyncStorage.setItem('user', JSON.stringify(authUser));
          await AsyncStorage.setItem('authToken', resolvedToken);
          setUser(authUser);
        } catch (storageError) {
          // If storage fails, log but continue returning success so UI can react
          console.error('Failed to persist auth data:', storageError);
        }

        // Return the raw API body if available so callers can inspect messages/fields
        return (data && typeof data === 'object') ? data : { isSuccess: true, message: 'Login successful', result } as ApiResponse<any>;
      }

      // Not successful according to API; return the parsed body or a generic failure object
      return (data && typeof data === 'object') ? data : { isSuccess: false, message: response.statusText || 'Login failed' } as ApiResponse<any>;
    } catch (error: any) {
      // Network or unexpected errors -> return error-shaped ApiResponse rather than throwing
      if (error instanceof TypeError) {
        return { isSuccess: false, message: `Connection Error: Cannot reach backend at ${AUTH_ENDPOINTS.LOGIN}. Check if backend is running.` } as ApiResponse<any>;
      }
      return { isSuccess: false, message: error?.message ?? 'Unexpected error during login' } as ApiResponse<any>;
    } finally {
      setLoading(false);
    }
  };

  const logout = async () => {
    setLoading(true);
    try {
      // Call logout endpoint on backend if available
      if (user?.token) {
        try {
          await fetch(AUTH_ENDPOINTS.LOGOUT, {
            method: 'POST',
            headers: {
              ...API_HEADERS,
              Authorization: `Bearer ${user.token}`,
            },
          });
        } catch (error) {
          // Don't fail logout if API call fails
          console.error('Logout API error:', error);
        }
      }

      // Clear stored data
      await AsyncStorage.removeItem('user');
      await AsyncStorage.removeItem('authToken');

      setUser(null);
    } catch (error) {
      console.error('Logout error:', error);
      // Still clear local data even if API call fails
      await AsyncStorage.removeItem('user');
      await AsyncStorage.removeItem('authToken');
      setUser(null);
    } finally {
      setLoading(false);
    }
  };

  const updateUser = async (userData: Partial<AuthUser>) => {
    if (!user) return;

    try {
      const updatedUser = { ...user, ...userData };
      await AsyncStorage.setItem('user', JSON.stringify(updatedUser));
      setUser(updatedUser);
    } catch (error) {
      console.error('Failed to update user:', error);
      throw error;
    }
  };

  const value: AuthContextType = {
    user,
    loading,
    isSignedIn: !!user,
    signup,
    login,
    logout,
    updateUser,
  };

  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>;
};

/**
 * Hook to use auth context
 */
export const useAuth = () => {
  const context = useContext(AuthContext);
  if (context === undefined) {
    throw new Error('useAuth must be used within an AuthProvider');
  }
  return context;
};
