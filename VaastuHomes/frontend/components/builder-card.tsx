import { Colors } from '@/constants/theme';
import { useColorScheme } from '@/hooks/use-color-scheme';
import { StyleSheet, TouchableOpacity, View } from 'react-native';
import { ThemedText } from './themed-text';
import { ThemedView } from './themed-view';

export interface Builder {
  id: string;
  name: string;
  company: string;
  propertiesCount: number;
  activeProjects: number;
  phone: string;
}

interface BuilderCardProps {
  builder: Builder;
  onPress?: () => void;
}

export function BuilderCard({ builder, onPress }: BuilderCardProps) {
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
                ? 'rgba(255, 209, 102, 0.08)'
                : 'rgba(255, 209, 102, 0.03)',
            borderColor: colors.accent2,
          },
        ]}
      >
        <View style={styles.header}>
          <View>
            <ThemedText type="defaultSemiBold" style={styles.name}>
              {builder.name}
            </ThemedText>
            <ThemedText style={styles.company}>{builder.company}</ThemedText>
          </View>
          <View style={styles.statsContainer}>
            <View style={styles.stat}>
              <ThemedText style={styles.statValue}>
                {builder.propertiesCount}
              </ThemedText>
              <ThemedText style={styles.statLabel}>Properties</ThemedText>
            </View>
          </View>
        </View>

        <View style={styles.divider} />

        <View style={styles.footer}>
          <View style={styles.footerItem}>
            <ThemedText style={styles.label}>Active Projects:</ThemedText>
            <ThemedText type="defaultSemiBold">
              {builder.activeProjects}
            </ThemedText>
          </View>
          <View style={styles.footerItem}>
            <ThemedText style={styles.label}>Contact:</ThemedText>
            <ThemedText type="defaultSemiBold" style={styles.phone}>
              {builder.phone}
            </ThemedText>
          </View>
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
    justifyContent: 'space-between',
    alignItems: 'flex-start',
    marginBottom: 12,
  },
  name: {
    fontSize: 14,
    marginBottom: 2,
  },
  company: {
    fontSize: 12,
    opacity: 0.6,
  },
  statsContainer: {
    flexDirection: 'row',
    gap: 8,
  },
  stat: {
    alignItems: 'center',
  },
  statValue: {
    fontSize: 18,
    fontWeight: '600',
  },
  statLabel: {
    fontSize: 10,
    opacity: 0.6,
  },
  divider: {
    height: 1,
    backgroundColor: 'rgba(100, 100, 100, 0.1)',
    marginBottom: 12,
  },
  footer: {
    gap: 8,
  },
  footerItem: {
    flexDirection: 'row',
    justifyContent: 'space-between',
    alignItems: 'center',
  },
  label: {
    fontSize: 12,
    opacity: 0.6,
  },
  phone: {
    fontSize: 12,
  },
});
