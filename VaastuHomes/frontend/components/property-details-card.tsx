import { Colors } from '@/constants/theme';
import { useColorScheme } from '@/hooks/use-color-scheme';
import { StyleSheet, TouchableOpacity, View } from 'react-native';
import { ThemedText } from './themed-text';
import { ThemedView } from './themed-view';

export interface PropertyDetail {
  id: string;
  name: string;
  address: string;
  type: string;
  price: string;
  status: 'active' | 'inactive' | 'sold';
}

interface PropertyDetailsCardProps {
  property: PropertyDetail;
  onPress?: () => void;
}

export function PropertyDetailsCard({
  property,
  onPress,
}: PropertyDetailsCardProps) {
  const colorScheme = useColorScheme();
  const colors = Colors[colorScheme ?? 'light'];

  const getStatusColor = (status: string) => {
    switch (status) {
      case 'active':
        return colors.success;
      case 'sold':
        return colors.accent;
      case 'inactive':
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
                ? 'rgba(143, 181, 255, 0.08)'
                : 'rgba(51, 102, 255, 0.03)',
          },
        ]}
      >
        <View style={styles.header}>
          <View style={styles.titleSection}>
            <ThemedText type="defaultSemiBold" style={styles.propertyName}>
              {property.name}
            </ThemedText>
            <ThemedText style={styles.propertyType}>
              {property.type}
            </ThemedText>
          </View>
          <View
            style={[
              styles.statusBadge,
              { backgroundColor: getStatusColor(property.status) },
            ]}
          >
            <ThemedText
              style={[
                styles.statusText,
                { color: '#FFFFFF' },
              ]}
            >
              {property.status.charAt(0).toUpperCase() + property.status.slice(1)}
            </ThemedText>
          </View>
        </View>

        <ThemedText style={styles.address} numberOfLines={1}>
          📍 {property.address}
        </ThemedText>

        <View style={styles.footer}>
          <ThemedText type="defaultSemiBold" style={styles.price}>
            {property.price}
          </ThemedText>
          <ThemedText style={styles.moreInfo}>→</ThemedText>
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
    borderColor: 'rgba(51, 102, 255, 0.1)',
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
  propertyName: {
    fontSize: 15,
    marginBottom: 2,
  },
  propertyType: {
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
    fontSize: 11,
    fontWeight: '600',
  },
  address: {
    fontSize: 12,
    opacity: 0.7,
    marginBottom: 10,
  },
  footer: {
    flexDirection: 'row',
    justifyContent: 'space-between',
    alignItems: 'center',
  },
  price: {
    fontSize: 14,
  },
  moreInfo: {
    fontSize: 16,
    opacity: 0.6,
  },
});
