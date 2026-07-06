// services/dashboard.ts
// Sample API service for dashboard data

import { PropertyDetail } from '@/components/property-details-card';
import { Customer } from '@/components/customer-card';
import { Builder } from '@/components/builder-card';
import { Enquiry } from '@/components/enquiry-card';

const API_BASE_URL = 'https://your-api.com/api';

// ==================== PROPERTY ENDPOINTS ====================

export async function fetchProperties(): Promise<PropertyDetail[]> {
  try {
    const response = await fetch(`${API_BASE_URL}/properties`, {
      method: 'GET',
      headers: {
        'Content-Type': 'application/json',
        // Add authorization header
        // 'Authorization': `Bearer ${authToken}`
      },
    });
    
    if (!response.ok) throw new Error('Failed to fetch properties');
    return response.json();
  } catch (error) {
    console.error('Error fetching properties:', error);
    throw error;
  }
}

export async function fetchPropertyById(id: string): Promise<PropertyDetail> {
  const response = await fetch(`${API_BASE_URL}/properties/${id}`);
  if (!response.ok) throw new Error('Failed to fetch property');
  return response.json();
}

// ==================== CUSTOMER ENDPOINTS ====================

export async function fetchCustomers(): Promise<Customer[]> {
  try {
    const response = await fetch(`${API_BASE_URL}/customers`, {
      method: 'GET',
      headers: {
        'Content-Type': 'application/json',
      },
    });
    
    if (!response.ok) throw new Error('Failed to fetch customers');
    return response.json();
  } catch (error) {
    console.error('Error fetching customers:', error);
    throw error;
  }
}

export async function fetchCustomerById(id: string): Promise<Customer> {
  const response = await fetch(`${API_BASE_URL}/customers/${id}`);
  if (!response.ok) throw new Error('Failed to fetch customer');
  return response.json();
}

export async function createCustomer(customer: Omit<Customer, 'id'>): Promise<Customer> {
  const response = await fetch(`${API_BASE_URL}/customers`, {
    method: 'POST',
    headers: {
      'Content-Type': 'application/json',
    },
    body: JSON.stringify(customer),
  });
  
  if (!response.ok) throw new Error('Failed to create customer');
  return response.json();
}

export async function updateCustomer(id: string, customer: Partial<Customer>): Promise<Customer> {
  const response = await fetch(`${API_BASE_URL}/customers/${id}`, {
    method: 'PUT',
    headers: {
      'Content-Type': 'application/json',
    },
    body: JSON.stringify(customer),
  });
  
  if (!response.ok) throw new Error('Failed to update customer');
  return response.json();
}

// ==================== BUILDER ENDPOINTS ====================

export async function fetchBuilders(): Promise<Builder[]> {
  try {
    const response = await fetch(`${API_BASE_URL}/builders`, {
      method: 'GET',
      headers: {
        'Content-Type': 'application/json',
      },
    });
    
    if (!response.ok) throw new Error('Failed to fetch builders');
    return response.json();
  } catch (error) {
    console.error('Error fetching builders:', error);
    throw error;
  }
}

export async function fetchBuilderById(id: string): Promise<Builder> {
  const response = await fetch(`${API_BASE_URL}/builders/${id}`);
  if (!response.ok) throw new Error('Failed to fetch builder');
  return response.json();
}

// ==================== ENQUIRY ENDPOINTS ====================

export async function fetchEnquiries(): Promise<Enquiry[]> {
  try {
    const response = await fetch(`${API_BASE_URL}/enquiries`, {
      method: 'GET',
      headers: {
        'Content-Type': 'application/json',
      },
    });
    
    if (!response.ok) throw new Error('Failed to fetch enquiries');
    return response.json();
  } catch (error) {
    console.error('Error fetching enquiries:', error);
    throw error;
  }
}

export async function fetchEnquiriesByStatus(status: Enquiry['status']): Promise<Enquiry[]> {
  try {
    const response = await fetch(
      `${API_BASE_URL}/enquiries?status=${status}`,
      {
        method: 'GET',
        headers: {
          'Content-Type': 'application/json',
        },
      }
    );
    
    if (!response.ok) throw new Error('Failed to fetch enquiries');
    return response.json();
  } catch (error) {
    console.error('Error fetching enquiries by status:', error);
    throw error;
  }
}

export async function fetchActiveEnquiries(): Promise<Enquiry[]> {
  return fetchEnquiriesByStatus('active');
}

export async function fetchEnquiryById(id: string): Promise<Enquiry> {
  const response = await fetch(`${API_BASE_URL}/enquiries/${id}`);
  if (!response.ok) throw new Error('Failed to fetch enquiry');
  return response.json();
}

export async function createEnquiry(enquiry: Omit<Enquiry, 'id'>): Promise<Enquiry> {
  const response = await fetch(`${API_BASE_URL}/enquiries`, {
    method: 'POST',
    headers: {
      'Content-Type': 'application/json',
    },
    body: JSON.stringify(enquiry),
  });
  
  if (!response.ok) throw new Error('Failed to create enquiry');
  return response.json();
}

export async function updateEnquiry(id: string, enquiry: Partial<Enquiry>): Promise<Enquiry> {
  const response = await fetch(`${API_BASE_URL}/enquiries/${id}`, {
    method: 'PUT',
    headers: {
      'Content-Type': 'application/json',
    },
    body: JSON.stringify(enquiry),
  });
  
  if (!response.ok) throw new Error('Failed to update enquiry');
  return response.json();
}

// ==================== DASHBOARD STATISTICS ====================

export interface DashboardStats {
  totalEnquiries: number;
  activeEnquiries: number;
  totalCustomers: number;
  propertiesListed: number;
}

export async function fetchDashboardStats(): Promise<DashboardStats> {
  try {
    const response = await fetch(`${API_BASE_URL}/dashboard/stats`, {
      method: 'GET',
      headers: {
        'Content-Type': 'application/json',
      },
    });
    
    if (!response.ok) throw new Error('Failed to fetch dashboard stats');
    return response.json();
  } catch (error) {
    console.error('Error fetching dashboard stats:', error);
    throw error;
  }
}

// ==================== ERROR HANDLING ====================

export class APIError extends Error {
  constructor(
    public statusCode: number,
    message: string,
  ) {
    super(message);
    this.name = 'APIError';
  }
}

// ==================== REQUEST INTERCEPTOR ====================

export async function apiRequest<T>(
  endpoint: string,
  options: RequestInit = {},
): Promise<T> {
  const url = `${API_BASE_URL}${endpoint}`;
  
  try {
    const response = await fetch(url, {
      headers: {
        'Content-Type': 'application/json',
        ...options.headers,
      },
      ...options,
    });

    if (!response.ok) {
      throw new APIError(response.status, `API Error: ${response.statusText}`);
    }

    return response.json();
  } catch (error) {
    console.error(`API Request Failed: ${endpoint}`, error);
    throw error;
  }
}

// ==================== USAGE EXAMPLE ====================
/*
// In your dashboard component:

import { 
  fetchProperties, 
  fetchCustomers, 
  fetchBuilders, 
  fetchEnquiries,
  fetchDashboardStats,
  APIError
} from '@/services/dashboard';

export default function DashboardScreen() {
  const [properties, setProperties] = useState<PropertyDetail[]>([]);
  const [customers, setCustomers] = useState<Customer[]>([]);
  const [builders, setBuilders] = useState<Builder[]>([]);
  const [enquiries, setEnquiries] = useState<Enquiry[]>([]);
  const [stats, setStats] = useState<DashboardStats | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    loadDashboardData();
  }, []);

  const loadDashboardData = async () => {
    setLoading(true);
    setError(null);
    
    try {
      const [propsData, custData, bldrsData, enqData, statsData] = await Promise.all([
        fetchProperties(),
        fetchCustomers(),
        fetchBuilders(),
        fetchEnquiries(),
        fetchDashboardStats(),
      ]);

      setProperties(propsData);
      setCustomers(custData);
      setBuilders(bldrsData);
      setEnquiries(enqData);
      setStats(statsData);
    } catch (err) {
      const errorMessage = err instanceof APIError 
        ? `Error ${err.statusCode}: ${err.message}`
        : 'Failed to load dashboard data';
      setError(errorMessage);
    } finally {
      setLoading(false);
    }
  };

  const handleRefresh = () => {
    loadDashboardData();
  };

  if (error) {
    return <ErrorScreen message={error} onRetry={handleRefresh} />;
  }

  return (
    <ScrollView
      refreshControl={
        <RefreshControl refreshing={loading} onRefresh={handleRefresh} />
      }
    >
      {/* Dashboard content using fetched data */}
    </ScrollView>
  );
}
*/
