import { Tabs } from 'expo-router';
import React from 'react';

import { HapticTab } from '@/components/haptic-tab';
import { IconSymbol } from '@/components/ui/icon-symbol';
import { ProtectedRoute } from '@/components/protected-route';
import { Colors } from '@/constants/theme';
import { getRoleTabs } from '@/constants/roles';
import { useAuth } from '@/contexts/auth-context';
import { useColorScheme } from '@/hooks/use-color-scheme';

/**
 * Tab Layout with Role-Based Visibility
 * 
 * Shows only the tabs relevant to the user's role.
 * Protected by ProtectedRoute wrapper.
 */
export default function TabLayout() {
  const colorScheme = useColorScheme();
  const { user } = useAuth();
  
  // Get tabs for current user role
  const userRole = user?.role || 'buyer';
  const roleTabs = getRoleTabs(userRole);

  return (
    <ProtectedRoute>
      <Tabs
        screenOptions={{
          tabBarActiveTintColor: Colors[colorScheme ?? 'light'].tint,
          headerShown: false,
          tabBarButton: HapticTab,
        }}>
        {/* Buyer Tabs */}
        {roleTabs.includes('explore') && (
          <Tabs.Screen
            name="explore"
            options={{
              title: 'Explore',
              tabBarIcon: ({ color }) => <IconSymbol size={28} name="magnifyingglass" color={color} />,
            }}
          />
        )}
        {roleTabs.includes('favorites') && (
          <Tabs.Screen
            name="favorites"
            options={{
              title: 'Favorites',
              tabBarIcon: ({ color }) => <IconSymbol size={28} name="star.fill" color={color} />,
            }}
          />
        )}

        {/* Seller Tabs */}
        {roleTabs.includes('my-listings') && (
          <Tabs.Screen
            name="my-listings"
            options={{
              title: 'My Listings',
              tabBarIcon: ({ color }) => <IconSymbol size={28} name="list.bullet" color={color} />,
            }}
          />
        )}
        {roleTabs.includes('inquiries') && (
          <Tabs.Screen
            name="inquiries"
            options={{
              title: 'Inquiries',
              tabBarIcon: ({ color }) => <IconSymbol size={28} name="envelope.fill" color={color} />,
            }}
          />
        )}

        {/* Agent Tabs */}
        {roleTabs.includes('agent-dashboard') && (
          <Tabs.Screen
            name="agent-dashboard"
            options={{
              title: 'Dashboard',
              tabBarIcon: ({ color }) => <IconSymbol size={28} name="chart.bar.fill" color={color} />,
            }}
          />
        )}
        {roleTabs.includes('clients') && (
          <Tabs.Screen
            name="clients"
            options={{
              title: 'Clients',
              tabBarIcon: ({ color }) => <IconSymbol size={28} name="person.2.fill" color={color} />,
            }}
          />
        )}
        {roleTabs.includes('properties') && (
          <Tabs.Screen
            name="properties"
            options={{
              title: 'Properties',
              tabBarIcon: ({ color }) => <IconSymbol size={28} name="house.fill" color={color} />,
            }}
          />
        )}
        {roleTabs.includes('analytics') && (
          <Tabs.Screen
            name="analytics"
            options={{
              title: 'Analytics',
              tabBarIcon: ({ color }) => <IconSymbol size={28} name="chart.line.uptrend.xyaxis" color={color} />,
            }}
          />
        )}

        {/* Admin Tabs */}
        {roleTabs.includes('admin-dashboard') && (
          <Tabs.Screen
            name="admin-dashboard"
            options={{
              title: 'Dashboard',
              tabBarIcon: ({ color }) => <IconSymbol size={28} name="chart.bar.fill" color={color} />,
            }}
          />
        )}
        {roleTabs.includes('users') && (
          <Tabs.Screen
            name="users"
            options={{
              title: 'Users',
              tabBarIcon: ({ color }) => <IconSymbol size={28} name="person.3.fill" color={color} />,
            }}
          />
        )}
        {roleTabs.includes('reports') && (
          <Tabs.Screen
            name="reports"
            options={{
              title: 'Reports',
              tabBarIcon: ({ color }) => <IconSymbol size={28} name="doc.text.fill" color={color} />,
            }}
          />
        )}
        {roleTabs.includes('settings') && (
          <Tabs.Screen
            name="settings"
            options={{
              title: 'Settings',
              tabBarIcon: ({ color }) => <IconSymbol size={28} name="gearshape.fill" color={color} />,
            }}
          />
        )}

        {/* Common Tabs (All Roles) */}
        {roleTabs.includes('messages') && (
          <Tabs.Screen
            name="messages"
            options={{
              title: 'Messages',
              tabBarIcon: ({ color }) => <IconSymbol size={28} name="message.fill" color={color} />,
            }}
          />
        )}
        {roleTabs.includes('profile') && (
          <Tabs.Screen
            name="profile"
            options={{
              title: 'Profile',
              tabBarIcon: ({ color }) => <IconSymbol size={28} name="person.fill" color={color} />,
            }}
          />
        )}

        {/* Hide unused routes (but keep them for navigation) */}
        <Tabs.Screen
          name="index"
          options={{
            href: null, // Hide from tab bar
          }}
        />
        <Tabs.Screen
          name="dashboard"
          options={{
            href: null, // Hide from tab bar (keeping for backward compatibility if needed)
          }}
        />
      </Tabs>
    </ProtectedRoute>
  );
}
