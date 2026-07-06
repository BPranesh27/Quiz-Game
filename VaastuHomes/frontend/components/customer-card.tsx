import { Colors } from '@/constants/theme';
import { useColorScheme } from '@/hooks/use-color-scheme';
import { StyleSheet, TouchableOpacity, View } from 'react-native';
import { ThemedText } from './themed-text';
import { ThemedView } from './themed-view';

export interface Customer {
  id: string;
  name: string;
  phone: string;
  email: string;
  interestedIn: string;
  lastContact?: string;
}

interface CustomerCardProps {
  customer: Customer;
  onPress?: () => void;
}

export function CustomerCard({ customer, onPress }: CustomerCardProps) {
  const colorScheme = useColorScheme();
  const colors = Colors[colorScheme ?? 'light'];

  return (
    <TouchableOpacity onPress={onPress} activeOpacity={0.7}>
      <ThemedView
        style={[
          styles.card,
          {
            backgroundColor:
              colorScheme === 'dark'
                ? 'rgba(255, 107, 107, 0.08)'
                : 'rgba(255, 107, 107, 0.03)',
            borderColor: colors.accent,
          },
        ]}
      >
        <View style={styles.header}>
          <View style={styles.avatarContainer}>
            <ThemedText style={styles.avatar}>
              {customer.name.charAt(0).toUpperCase()}
            </ThemedText>
          </View>
          <View style={styles.info}>
            <ThemedText type="defaultSemiBold" style={styles.name}>
              {customer.name}
            </ThemedText>
            <ThemedText style={styles.contact}>{customer.phone}</ThemedText>
          </View>
        </View>

        <View style={styles.details}>
          <View style={styles.detailRow}>
            <ThemedText style={styles.label}>Interested In:</ThemedText>
            <ThemedText style={styles.value}>{customer.interestedIn}</ThemedText>
          </View>
          {customer.lastContact && (
            <View style={styles.detailRow}>
              <ThemedText style={styles.label}>Last Contact:</ThemedText>
              <ThemedText style={styles.value}>{customer.lastContact}</ThemedText>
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
    borderWidth: 1,
  },
  header: {
    flexDirection: 'row',
    alignItems: 'center',
    marginBottom: 12,
  },
  avatarContainer: {
    width: 40,
    height: 40,
    borderRadius: 20,
    backgroundColor: 'rgba(255, 107, 107, 0.2)',
    justifyContent: 'center',
    alignItems: 'center',
    marginRight: 12,
  },
  avatar: {
    fontSize: 18,
    fontWeight: '600',
  },
  info: {
    flex: 1,
  },
  name: {
    fontSize: 14,
    marginBottom: 2,
  },
  contact: {
    fontSize: 12,
    opacity: 0.6,
  },
  details: {
    gap: 6,
  },
  detailRow: {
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
