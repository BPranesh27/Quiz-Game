import { ThemedText } from '@/components/themed-text';
import { ThemedView } from '@/components/themed-view';
import { Colors } from '@/constants/theme';
import { useRouter } from 'expo-router';
import React, { useState } from 'react';
import {
  ActivityIndicator,
  Alert,
  Image,
  ImageBackground,
  StyleSheet,
  TextInput,
  TouchableOpacity,
  View,
} from 'react-native';

export default function ForgotPasswordScreen() {
  const router = useRouter();
  const [email, setEmail] = useState('');
  const [loading, setLoading] = useState(false);

  const handleReset = async () => {
    if (!email) {
      Alert.alert('Validation', 'Please enter your email address');
      return;
    }

    setLoading(true);
    try {
      // TODO: call backend reset endpoint
      await new Promise((res) => setTimeout(res, 700));
      Alert.alert('Password Reset', 'If that email exists we sent reset instructions.');
      router.push('/(auth)/login' as any);
    } catch (err) {
      Alert.alert('Error', 'Failed to request password reset.');
    } finally {
      setLoading(false);
    }
  };

  return (
    <ImageBackground
      source={{
        uri: 'https://images.unsplash.com/photo-1600585154340-be6161a56a0c?w=1080&q=80',//'https://images.unsplash.com/photo-1505691723518-36a3f0b0f2fd?auto=format&fit=crop&w=1400&q=80',
      }}
      style={styles.backgroundImage}
      imageStyle={styles.backgroundImageStyle}
    >
      <View style={styles.overlay} />
      <ThemedView style={styles.container}>
        <View style={styles.content}>
          <View style={styles.header}>
          <Image source={require('@/assets/images/icon.png')} style={styles.logo} />
          <ThemedText style={styles.title}>Forgot Password</ThemedText>
          <ThemedText style={styles.subtitle}>Enter your account email</ThemedText>
        </View>

        <View style={styles.formCard}>
          <View style={styles.inputContainer}>
            <TextInput
              style={styles.input}
              placeholder="your.email@example.com"
              keyboardType="email-address"
              autoCapitalize="none"
              value={email}
              onChangeText={setEmail}
              editable={!loading}
            />
          </View>

          <TouchableOpacity
            style={[styles.button, loading && styles.buttonDisabled]}
            onPress={handleReset}
            disabled={loading}
          >
            {loading ? (
              <ActivityIndicator color="#fff" />
            ) : (
              <ThemedText style={styles.buttonText}>Send Reset Link</ThemedText>
            )}
          </TouchableOpacity>

          <View style={styles.footer}>
            <ThemedText style={styles.footerText}>Remembered your password? </ThemedText>
            <TouchableOpacity onPress={() => router.push('/(auth)/login' as any)}>
              <ThemedText style={styles.linkText}>Log in</ThemedText>
            </TouchableOpacity>
          </View>
        </View>
        </View>
      </ThemedView>
    </ImageBackground>
  );
}

const styles = StyleSheet.create({
  backgroundImage: {
    flex: 1,
    width: '100%',
    height: '100%',
  },
  backgroundImageStyle: {
    resizeMode: 'cover',
  },
  overlay: {
    ...StyleSheet.absoluteFillObject,
    backgroundColor: 'rgba(0, 0, 0, 0.4)',
  },
  container: { flex: 1, justifyContent: 'center', padding: 16, alignItems: 'center' },
  content: {
    width: '100%',
    maxWidth: 420,
    backgroundColor: '#fff',
    borderRadius: 12,
    paddingVertical: 8,
    marginVertical: 24,
    shadowColor: '#000',
    shadowOpacity: 0.04,
    shadowOffset: { width: 0, height: 2 },
    shadowRadius: 8,
    elevation: 6,
  },
  header: { alignItems: 'center', paddingTop: 18, paddingBottom: 8 },
  logo: { width: 64, height: 64, borderRadius: 12, marginBottom: 8 },
  title: { fontSize: 20, fontWeight: '700', color: '#222', marginBottom: 6 },
  subtitle: { fontSize: 13, color: '#666' },
  formCard: { padding: 18 },
  inputContainer: {
    flexDirection: 'row',
    alignItems: 'center',
    borderWidth: 1,
    borderColor: '#e6edf6',
    borderRadius: 8,
    paddingHorizontal: 10,
    backgroundColor: '#fff',
    height: 44,
    marginBottom: 12,
  },
  input: { flex: 1, paddingVertical: 6, fontSize: 15, color: '#222' },
  button: {
    backgroundColor: Colors.light.tint,
    paddingVertical: 12,
    borderRadius: 8,
    alignItems: 'center',
  },
  buttonDisabled: { opacity: 0.6 },
  buttonText: { color: '#fff', fontWeight: '700' },
  footer: { flexDirection: 'row', justifyContent: 'center', marginTop: 12 },
  footerText: { color: '#666' },
  linkText: { color: Colors.light.tint, fontWeight: '700' },
});
