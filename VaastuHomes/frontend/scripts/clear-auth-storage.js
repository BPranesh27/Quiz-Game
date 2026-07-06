/**
 * Temporary script to clear authentication storage
 * Run this in browser console to clear cached auth data
 * 
 * Usage: Copy and paste this in browser console (F12)
 */

// Clear Local Storage (Web)
if (typeof localStorage !== 'undefined') {
  localStorage.removeItem('user');
  localStorage.removeItem('authToken');
  console.log('✅ Cleared localStorage auth data');
  console.log('Refresh the page to see login screen');
}

// For React Native (if using AsyncStorage directly)
// You would need to use AsyncStorage.clear() or removeItem()

