import { useCallback, useState } from 'react';
import { RefreshControl, ScrollView, StyleSheet, View } from 'react-native';

import { Builder, BuilderCard } from '@/components/builder-card';
import { Customer, CustomerCard } from '@/components/customer-card';
import { DashboardCard } from '@/components/dashboard-card';
import { DashboardSection } from '@/components/dashboard-section';
import { Enquiry, EnquiryCard } from '@/components/enquiry-card';
import { PropertyDetail, PropertyDetailsCard } from '@/components/property-details-card';
import { ThemedText } from '@/components/themed-text';
import { ThemedView } from '@/components/themed-view';
import { Colors } from '@/constants/theme';
import { useColorScheme } from '@/hooks/use-color-scheme';

// Mock data - Replace with API calls later
const mockProperties: PropertyDetail[] = [
  {
    id: '1',
    name: 'Luxury Apartments',
    address: 'Downtown Area, City Center',
    type: '2/3 BHK',
    price: '₹45,00,000 - ₹75,00,000',
    status: 'active',
  },
  {
    id: '2',
    name: 'Villa Paradise',
    address: 'Suburb Heights, Outskirts',
    type: '4/5 BHK',
    price: '₹1,20,00,000 - ₹1,80,00,000',
    status: 'active',
  },
  {
    id: '3',
    name: 'Commercial Space',
    address: 'Business District, Main Road',
    type: 'Commercial',
    price: '₹50,00,000 - ₹1,00,00,000',
    status: 'inactive',
  },
];

const mockCustomers: Customer[] = [
  {
    id: '1',
    name: 'Raj Kumar',
    phone: '+91 98765 43210',
    email: 'raj.kumar@email.com',
    interestedIn: '2/3 BHK Apartments',
    lastContact: '2 days ago',
  },
  {
    id: '2',
    name: 'Priya Sharma',
    phone: '+91 98765 43211',
    email: 'priya.sharma@email.com',
    interestedIn: 'Luxury Villas',
    lastContact: '5 days ago',
  },
  {
    id: '3',
    name: 'Amit Patel',
    phone: '+91 98765 43212',
    email: 'amit.patel@email.com',
    interestedIn: 'Commercial Spaces',
    lastContact: '1 week ago',
  },
];

const mockBuilders: Builder[] = [
  {
    id: '1',
    name: 'BuildRight Constructions',
    company: 'BuildRight Ltd.',
    propertiesCount: 12,
    activeProjects: 4,
    phone: '+91 98765 54321',
  },
  {
    id: '2',
    name: 'Premier Builders',
    company: 'Premier Group',
    propertiesCount: 8,
    activeProjects: 2,
    phone: '+91 98765 54322',
  },
];

const mockEnquiries: Enquiry[] = [
  {
    id: '1',
    customerName: 'Raj Kumar',
    propertyName: 'Luxury Apartments',
    enquiryDate: 'Dec 14, 2025',
    status: 'active',
    followUpDate: 'Dec 20, 2025',
  },
  {
    id: '2',
    customerName: 'Priya Sharma',
    propertyName: 'Villa Paradise',
    enquiryDate: 'Dec 12, 2025',
    status: 'pending',
    followUpDate: 'Dec 18, 2025',
  },
  {
    id: '3',
    customerName: 'Amit Patel',
    propertyName: 'Commercial Space',
    enquiryDate: 'Dec 10, 2025',
    status: 'completed',
  },
];

export default function DashboardScreen() {
  const colorScheme = useColorScheme();
  const colors = Colors[colorScheme ?? 'light'];
  const [refreshing, setRefreshing] = useState(false);

  // Mock refresh function - Replace with actual API calls
  const onRefresh = useCallback(() => {
    setRefreshing(true);
    // Simulate API call
    setTimeout(() => {
      setRefreshing(false);
    }, 1500);
  }, []);

  return (
    <ThemedView style={styles.container}>
      <ScrollView
        style={styles.scrollView}
        refreshControl={
          <RefreshControl refreshing={refreshing} onRefresh={onRefresh} />
        }
        showsVerticalScrollIndicator={false}
      >
        {/* Header */}
        <View style={styles.header}>
          <ThemedText type="title" style={styles.headerTitle}>
            Dashboard
          </ThemedText>
          <ThemedText style={styles.headerSubtitle}>
            Welcome back! Here's your overview.
          </ThemedText>
        </View>

        {/* Key Metrics */}
        <View style={styles.metricsContainer}>
          <DashboardCard
            title="Total Enquiries"
            value="24"
            subtitle="This month"
            color="primary"
            style={{ width: '48%' }}
          />
          <DashboardCard
            title="Active Enquiries"
            value="8"
            subtitle="Requires follow-up"
            color="success"
            style={{ width: '48%' }}
          />
          <DashboardCard
            title="Total Customers"
            value="156"
            subtitle="Registered users"
            color="accent"
            style={{ width: '48%' }}
          />
          <DashboardCard
            title="Properties Listed"
            value="32"
            subtitle="Active listings"
            color="primary"
            style={{ width: '48%' }}
          />
        </View>

        {/* Properties Section */}
        <DashboardSection
          title="📍 Property Details"
          onViewAll={() => {
            // Navigate to properties list
            console.log('View all properties');
          }}
          grid
        >
          {mockProperties.map((property) => (
            <PropertyDetailsCard
              key={property.id}
              property={property}
              onPress={() => {
                // Navigate to property details
                console.log('Open property:', property.id);
              }}
            />
          ))}
        </DashboardSection>

        {/* Customers Section */}
        <DashboardSection
          title="👥 Customer Details"
          onViewAll={() => {
            // Navigate to customers list
            console.log('View all customers');
          }}
          grid
        >
          {mockCustomers.map((customer) => (
            <CustomerCard
              key={customer.id}
              customer={customer}
              onPress={() => {
                // Navigate to customer details
                console.log('Open customer:', customer.id);
              }}
            />
          ))}
        </DashboardSection>

        {/* Builders Section */}
        <DashboardSection
          title="🏗️ Builder Details"
          onViewAll={() => {
            // Navigate to builders list
            console.log('View all builders');
          }}
          grid
        >
          {mockBuilders.map((builder) => (
            <BuilderCard
              key={builder.id}
              builder={builder}
              onPress={() => {
                // Navigate to builder details
                console.log('Open builder:', builder.id);
              }}
            />
          ))}
        </DashboardSection>

        {/* Enquiries Section */}
        <DashboardSection
          title="📋 Current Active Enquiries"
          onViewAll={() => {
            // Navigate to all enquiries
            console.log('View all enquiries');
          }}
          grid
        >
          {mockEnquiries
            .filter((e) => e.status === 'active' || e.status === 'pending')
            .map((enquiry) => (
              <EnquiryCard
                key={enquiry.id}
                enquiry={enquiry}
                onPress={() => {
                  // Navigate to enquiry details
                  console.log('Open enquiry:', enquiry.id);
                }}
              />
            ))}
        </DashboardSection>

        {/* All Enquiries Section */}
        <DashboardSection
          title="📊 Total Enquiries"
          onViewAll={() => {
            // Navigate to all enquiries
            console.log('View all enquiries');
          }}
          grid
        >
          {mockEnquiries.map((enquiry) => (
            <EnquiryCard
              key={enquiry.id}
              enquiry={enquiry}
              onPress={() => {
                // Navigate to enquiry details
                console.log('Open enquiry:', enquiry.id);
              }}
            />
          ))}
        </DashboardSection>

        {/* Footer spacer */}
        <View style={styles.spacer} />
      </ScrollView>
    </ThemedView>
  );
}

const styles = StyleSheet.create({
  container: {
    flex: 1,
  },
  scrollView: {
    flex: 1,
  },
  header: {
    paddingHorizontal: 16,
    paddingTop: 20,
    paddingBottom: 12,
  },
  headerTitle: {
    fontSize: 28,
    fontWeight: '700',
    marginBottom: 4,
  },
  headerSubtitle: {
    fontSize: 14,
    opacity: 0.6,
  },
  metricsContainer: {
    paddingHorizontal: 16,
    marginBottom: 24,
    flexDirection: 'row',
    flexWrap: 'wrap',
    justifyContent: 'space-between',
  },
  spacer: {
    height: 30,
  },
});
