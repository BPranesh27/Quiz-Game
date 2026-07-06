/**
 * Validation utilities for signup form
 */

interface ValidationErrors {
  fullName?: string;
  username?: string;
  email?: string;
  phone?: string;
  password?: string;
  confirmPassword?: string;
}

interface SignupData {
  fullName: string;
  username: string;
  email: string;
  phone: string;
  password: string;
  confirmPassword: string;
  role: string;
}

// Email validation regex
const EMAIL_REGEX =
  /^[^\s@]+@[^\s@]+\.[^\s@]+$/;

// Username validation regex - alphanumeric and underscore only
const USERNAME_REGEX = /^[a-zA-Z0-9_]{3,20}$/;

// Phone validation regex - basic international format
const PHONE_REGEX =
  /^[\+]?[(]?[0-9]{1,4}[)]?[-\s\.]?[(]?[0-9]{1,4}[)]?[-\s\.]?[0-9]{1,9}$/;

// Password validation regex
// At least 8 characters, 1 uppercase, 1 lowercase, 1 number, 1 special character
const PASSWORD_REGEX =
  /^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$/;

export const validateSignup = (data: SignupData): ValidationErrors => {
  const errors: ValidationErrors = {};

  // Full Name validation
  if (!data.fullName || data.fullName.trim() === '') {
    errors.fullName = 'Full name is required';
  } else if (data.fullName.trim().length < 2) {
    errors.fullName = 'Full name must be at least 2 characters';
  } else if (data.fullName.trim().length > 50) {
    errors.fullName = 'Full name must not exceed 50 characters';
  } else if (!/^[a-zA-Z\s'-]+$/.test(data.fullName.trim())) {
    errors.fullName = 'Full name can only contain letters, spaces, hyphens, and apostrophes';
  }

  // Username validation
  if (!data.username || data.username.trim() === '') {
    errors.username = 'Username is required';
  } else if (!USERNAME_REGEX.test(data.username.trim())) {
    errors.username =
      'Username must be 3-20 characters and contain only letters, numbers, and underscores';
  }

  // Email validation
  if (!data.email || data.email.trim() === '') {
    errors.email = 'Email is required';
  } else if (!EMAIL_REGEX.test(data.email.trim())) {
    errors.email = 'Please enter a valid email address';
  } else if (data.email.length > 100) {
    errors.email = 'Email must not exceed 100 characters';
  }

  // Phone validation
  if (!data.phone || data.phone.trim() === '') {
    errors.phone = 'Phone number is required';
  } else if (!PHONE_REGEX.test(data.phone.trim())) {
    errors.phone = 'Please enter a valid phone number';
  }

  // Password validation
  if (!data.password || data.password === '') {
    errors.password = 'Password is required';
  } else if (!PASSWORD_REGEX.test(data.password)) {
    errors.password =
      'Password must be at least 8 characters with 1 uppercase, 1 number, and 1 special character';
  } else if (data.password.length > 128) {
    errors.password = 'Password must not exceed 128 characters';
  }

  // Confirm Password validation
  if (!data.confirmPassword || data.confirmPassword === '') {
    errors.confirmPassword = 'Please confirm your password';
  } else if (data.password !== data.confirmPassword) {
    errors.confirmPassword = 'Passwords do not match';
  }

  return errors;
};

/**
 * Validate individual fields
 */
export const validateFullName = (fullName: string): string | null => {
  if (!fullName || fullName.trim() === '') {
    return 'Full name is required';
  }
  if (fullName.trim().length < 2) {
    return 'Full name must be at least 2 characters';
  }
  if (fullName.trim().length > 50) {
    return 'Full name must not exceed 50 characters';
  }
  if (!/^[a-zA-Z\s'-]+$/.test(fullName.trim())) {
    return 'Full name can only contain letters, spaces, hyphens, and apostrophes';
  }
  return null;
};

export const validateUsername = (username: string): string | null => {
  if (!username || username.trim() === '') {
    return 'Username is required';
  }
  if (!USERNAME_REGEX.test(username.trim())) {
    return 'Username must be 3-20 characters and contain only letters, numbers, and underscores';
  }
  return null;
};

export const validateEmail = (email: string): string | null => {
  if (!email || email.trim() === '') {
    return 'Email is required';
  }
  if (!EMAIL_REGEX.test(email.trim())) {
    return 'Please enter a valid email address';
  }
  if (email.length > 100) {
    return 'Email must not exceed 100 characters';
  }
  return null;
};

export const validatePhone = (phone: string): string | null => {
  if (!phone || phone.trim() === '') {
    return 'Phone number is required';
  }
  if (!PHONE_REGEX.test(phone.trim())) {
    return 'Please enter a valid phone number';
  }
  return null;
};

export const validatePassword = (password: string): string | null => {
  if (!password || password === '') {
    return 'Password is required';
  }
  if (!PASSWORD_REGEX.test(password)) {
    return 'Password must be at least 8 characters with 1 uppercase, 1 number, and 1 special character';
  }
  if (password.length > 128) {
    return 'Password must not exceed 128 characters';
  }
  return null;
};

export const validatePasswordMatch = (
  password: string,
  confirmPassword: string
): string | null => {
  if (!confirmPassword || confirmPassword === '') {
    return 'Please confirm your password';
  }
  if (password !== confirmPassword) {
    return 'Passwords do not match';
  }
  return null;
};
