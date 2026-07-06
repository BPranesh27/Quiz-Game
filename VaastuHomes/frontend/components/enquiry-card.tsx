import { Colors } from '@/constants/theme';
import { useColorScheme } from '@/hooks/use-color-scheme';
import { StyleSheet, TouchableOpacity, View } from 'react-native';
import { ThemedText } from './themed-text';
import { ThemedView } from './themed-view';

export interface Enquiry {
  id: string;
  customerName: string;
  propertyName: string;
  enquiryDate: string;
  status: 'active' | 'pending' | 'completed' | 'closed';
  followUpDate?: string;
}

interface EnquiryCardProps {
  enquiry: Enquiry;
  onPress?: () => void;
}

export function EnquiryCard({ enquiry, onPress }: EnquiryCardProps) {
  const colorScheme = useColorScheme();
  const colors = Colors[colorScheme ?? 'light'];

  const getStatusColor = (status: string) => {
    switch (status) {
      case 'active':
        return colors.success;
      case 'pending':
        return colors.accent2;
      case 'completed':
        return colors.tint;
      case 'closed':
        return colors.muted;
      default:
        return colors.muted;
    }
  };

  return (
    <TouchableOpacity onPress={onPress} activeOpacity={0.7}>
      <ThemedView
        style={[
          styles.card,
          {
            backgroundColor:
              colorScheme === 'dark'
                ? 'rgba(62, 225, 181, 0.08)'
                : 'rgba(62, 225, 181, 0.03)',
          },
        ]}
      >
        <View style={styles.header}>
          <View style={styles.titleSection}>
            <ThemedText type="defaultSemiBold" style={styles.customerName}>
              {enquiry.customerName}
            </ThemedText>
            <ThemedText style={styles.propertyName}>
              {enquiry.propertyName}
            </ThemedText>
          </View>
          <View
            style={[
              styles.statusBadge,
              { backgroundColor: getStatusColor(enquiry.status) },
            ]}
          >
            <ThemedText style={styles.statusText}>
              {enquiry.status.charAt(0).toUpperCase() + enquiry.status.slice(1)}
            </ThemedText>
          </View>
        </View>

        <View style={styles.details}>
          <View style={styles.detailItem}>
            <ThemedText style={styles.label}>Enquiry Date:</ThemedText>
            <ThemedText style={styles.value}>{enquiry.enquiryDate}</ThemedText>
          </View>
          {enquiry.followUpDate && (
            <View style={styles.detailItem}>
              <ThemedText style={styles.label}>Follow-up:</ThemedText>
              <ThemedText style={styles.value}>{enquiry.followUpDate}</ThemedText>
            </View>
          )}
        </View>
      </ThemedView>
    </TouchableOpacity>
  );
}

const styles = StyleSheet.create({
  card: {
    borderRadius: 12,
    padding: 14,
    marginBottom: 10,
    borderLeftWidth: 4,
    borderLeftColor: 'rgba(62, 225, 181, 0.4)',
  },
  header: {
    flexDirection: 'row',
    justifyContent: 'space-between',
    alignItems: 'flex-start',
    marginBottom: 10,
  },
  titleSection: {
    flex: 1,
  },
  customerName: {
    fontSize: 14,
    marginBottom: 2,
  },
  propertyName: {
    fontSize: 12,
    opacity: 0.6,
  },
  statusBadge: {
    paddingHorizontal: 10,
    paddingVertical: 4,
    borderRadius: 20,
    marginLeft: 8,
  },
  statusText: {
    fontSize: 10,
    fontWeight: '600',
    color: '#FFFFFF',
  },
  details: {
    gap: 6,
  },
  detailItem: {
    flexDirection: 'row',
    justifyContent: 'space-between',
    alignItems: 'center',
  },
  label: {
    fontSize: 11,
    opacity: 0.6,
  },
  value: {
    fontSize: 11,
    fontWeight: '500',
  },
});
