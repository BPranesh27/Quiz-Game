import { Colors } from '@/constants/theme';
import { useColorScheme } from '@/hooks/use-color-scheme';
import { StyleSheet, View, ViewStyle } from 'react-native';
import { ThemedText } from './themed-text';
import { ThemedView } from './themed-view';

interface DashboardCardProps {
  title: string;
  value: string | number;
  icon?: string;
  subtitle?: string;
  color?: 'primary' | 'success' | 'accent' | 'muted';
  onPress?: () => void;
  style?: ViewStyle;
}

export function DashboardCard({
  title,
  value,
  subtitle,
  color = 'primary',
  onPress,
  style,
}: DashboardCardProps) {
  const colorScheme = useColorScheme();
  const colors = Colors[colorScheme ?? 'light'];

  const getColorValue = () => {
    switch (color) {
      case 'success':
        return colors.success;
      case 'accent':
        return colors.accent;
      case 'muted':
        return colors.muted;
      case 'primary':
      default:
        return colors.tint;
    }
  };

  return (
    <ThemedView
      style={[
        styles.card,
        style,
        {
          borderLeftColor: getColorValue(),
          backgroundColor:
            colorScheme === 'dark'
              ? 'rgba(143, 181, 255, 0.1)'
              : 'rgba(51, 102, 255, 0.05)',
        },
      ]}
    >
      <View style={styles.cardContent}>
        <ThemedText type="defaultSemiBold" style={styles.cardTitle}>
          {title}
        </ThemedText>
        <ThemedText
          type="title"
          style={[styles.cardValue, { color: getColorValue() }]}
        >
          {value}
        </ThemedText>
        {subtitle && (
          <ThemedText style={styles.cardSubtitle}>{subtitle}</ThemedText>
        )}
      </View>
    </ThemedView>
  );
}

const styles = StyleSheet.create({
  card: {
    borderRadius: 12,
    padding: 16,
    marginBottom: 12,
    borderLeftWidth: 5,
    shadowColor: '#000',
    shadowOffset: {
      width: 0,
      height: 2,
    },
    shadowOpacity: 0.1,
    shadowRadius: 3,
    elevation: 3,
  },
  cardContent: {
    gap: 8,
  },
  cardTitle: {
    fontSize: 14,
    opacity: 0.7,
  },
  cardValue: {
    fontSize: 28,
    fontWeight: '600',
  },
  cardSubtitle: {
    fontSize: 12,
    opacity: 0.6,
    marginTop: 4,
  },
});
