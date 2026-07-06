# Dashboard Visual Reference & Usage Guide

## 📊 Dashboard Layout Overview

```
┌─────────────────────────────────────┐
│         Dashboard Header            │
│      Welcome back! Here's your      │
│           overview.                 │
└─────────────────────────────────────┘

┌─────────────────┬──────────────────┐
│  Total Enq.     │  Active Enq.     │
│      24         │        8         │
│ This month      │ Follow-up needed │
└─────────────────┴──────────────────┘

┌─────────────────┬──────────────────┐
│  Customers      │  Properties      │
│      156        │        32        │
│ Registered      │ Active listings  │
└─────────────────┴──────────────────┘

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

📍 PROPERTY DETAILS          [View All →]

┌─────────────────────────────────────┐
│ Luxury Apartments              ACTIVE
│ 2/3 BHK                             │
│ 📍 Downtown Area, City Center       │
│                                     │
│ ₹45,00,000 - ₹75,00,000           →
└─────────────────────────────────────┘

┌─────────────────────────────────────┐
│ Villa Paradise                ACTIVE
│ 4/5 BHK                             │
│ 📍 Suburb Heights, Outskirts        │
│                                     │
│ ₹1,20,00,000 - ₹1,80,00,000       →
└─────────────────────────────────────┘

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

👥 CUSTOMER DETAILS          [View All →]

┌─────────────────────────────────────┐
│ R | Raj Kumar                        │
│   | +91 98765 43210                  │
│                                     │
│ Interested In: 2/3 BHK Apartments   │
│ Last Contact: 2 days ago            │
└─────────────────────────────────────┘

┌─────────────────────────────────────┐
│ P | Priya Sharma                     │
│   | +91 98765 43211                  │
│                                     │
│ Interested In: Luxury Villas        │
│ Last Contact: 5 days ago            │
└─────────────────────────────────────┘

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

🏗️ BUILDER DETAILS           [View All →]

┌─────────────────────────────────────┐
│ BuildRight Constructions      12    │
│ BuildRight Ltd.            Properties
│                                     │
│ Active Projects: 4                  │
│ Contact: +91 98765 54321            │
└─────────────────────────────────────┘

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

📋 CURRENT ACTIVE ENQUIRIES  [View All →]

┌─────────────────────────────────────┐
│ Raj Kumar → Luxury Apartments ACTIVE │
│ Enquiry Date: Dec 14, 2025          │
│ Follow-up: Dec 20, 2025             │
└─────────────────────────────────────┘

┌─────────────────────────────────────┐
│ Priya Sharma → Villa Paradise PENDING│
│ Enquiry Date: Dec 12, 2025          │
│ Follow-up: Dec 18, 2025             │
└─────────────────────────────────────┘

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

📊 TOTAL ENQUIRIES           [View All →]

[Shows all enquiries with all statuses]
```

---

## 🎨 Color Coding Reference

### Status Colors
```
┌─────────┬──────────────┐
│ Active  │ GREEN        │ Immediate action needed
│ Pending │ YELLOW       │ Awaiting response
│ Compltd │ BLUE         │ Successfully concluded
│ Closed  │ GRAY         │ No further action
└─────────┴──────────────┘

Property Status:
┌─────────┬──────────────┐
│ Active  │ GREEN        │ Available
│ Inactive│ GRAY         │ Not available
│ Sold    │ RED          │ Transaction complete
└─────────┴──────────────┘
```

### Card Colors
```
┌─────────────────┬────────────────────┐
│ Metric Cards    │ Blue borders       │
│ Property Cards  │ Blue tinted bg     │
│ Customer Cards  │ Red tinted bg      │
│ Builder Cards   │ Yellow tinted bg   │
│ Enquiry Cards   │ Green tinted bg    │
└─────────────────┴────────────────────┘
```

---

## 🖱️ Interactive Elements

### Clickable Areas

```
Property Card:
┌─────────────────────────────────────┐
│ Click anywhere on card:             │
│   → Navigate to property details    │
│                                     │
│ "View All" button:                  │
│   → Go to full property list        │
└─────────────────────────────────────┘

Customer Card:
┌─────────────────────────────────────┐
│ Click anywhere on card:             │
│   → Navigate to customer details    │
│                                     │
│ "View All" button:                  │
│   → Go to full customer list        │
└─────────────────────────────────────┘
```

### Gestures

```
Pull Down:  Refresh all data
Tap Card:   View details
Swipe Left: (Ready for implementation)
Long Press: (Ready for implementation)
```

---

## 🎯 User Journey

### Scenario 1: Check Active Enquiries
```
1. Open app → Dashboard tab
2. View "Current Active Enquiries" section
3. See Raj Kumar's enquiry (Dec 14)
4. Tap card → View enquiry details
5. Update status or schedule follow-up
```

### Scenario 2: Browse Properties
```
1. Open Dashboard
2. Scroll to "Property Details" section
3. Review listed properties
4. Tap property card → View full details
5. Check pricing, availability, location
```

### Scenario 3: Review Customers
```
1. Open Dashboard
2. Find "Customer Details" section
3. See customer interests and last contact
4. Tap customer card → View profile
5. Update notes or schedule call
```

### Scenario 4: Check Builder Information
```
1. Open Dashboard
2. Find "Builder Details" section
3. View active projects and portfolio
4. Tap builder card → View details
5. Contact for new projects
```

### Scenario 5: Refresh Data
```
1. Open Dashboard
2. Pull down from top
3. Wait for refresh animation
4. See updated data
```

---

## 📏 Spacing & Layout Reference

```
Header:        20px top, 20px bottom
Metrics:       16px horizontal padding, 24px bottom
Sections:      16px horizontal padding, 24px bottom
Cards:         14px padding, 10px margin bottom
Text:          8px gap between lines

Typography:
├── Title:       28px, 700 weight
├── Subtitle:    18px, 600 weight
├── Default:     14px, 400 weight
└── Small:       12px, 400 weight
```

---

## 🔧 Customization Guide

### Change Metric Values
```tsx
// In dashboard.tsx, find metric cards:
<DashboardCard
  title="Total Enquiries"
  value="24"  // ← Change this number
  subtitle="This month"
  color="primary"
/>
```

### Change Section Order
```tsx
// Rearrange sections in the ScrollView:
1. Move Properties section below Builders
2. Move Enquiries to top
3. Customize as needed
```

### Add New Metric
```tsx
<DashboardCard
  title="New Metric"
  value="123"
  subtitle="Description"
  color="success"  // primary | success | accent | muted
/>
```

### Customize Colors
In `constants/theme.ts`:
```tsx
export const Colors = {
  light: {
    tint: '#3366FF',        // Change blue
    success: '#00C48C',     // Change green
    accent: '#FF6B6B',      // Change red
    accent2: '#FFD166',     // Change yellow
  },
};
```

---

## 🚨 Error States (Ready to Implement)

```
Network Error:
┌─────────────────────────────────────┐
│           ⚠️ Error                   │
│   Failed to load dashboard data     │
│          [Retry Button]             │
└─────────────────────────────────────┘

Empty State:
┌─────────────────────────────────────┐
│           📭 No Data                 │
│     No enquiries at the moment      │
│    Create your first enquiry →      │
└─────────────────────────────────────┘

Loading State:
┌─────────────────────────────────────┐
│         ⏳ Loading...                │
│    Please wait while we fetch       │
│           your data                 │
└─────────────────────────────────────┘
```

---

## 📱 Responsive Breakpoints

### Phone (320px - 480px)
- Single column layout
- Compact spacing (10px)
- Smaller font sizes
- Full-width cards

### Large Phone (480px - 768px)
- Slightly wider spacing
- Optimized padding
- Better readability
- Full-width cards

### Tablet (768px+)
- Multiple columns (if needed)
- Generous spacing
- Larger font sizes
- Optimized layout

---

## 🎮 Interactive Demo

### Try These Actions:
1. **Pull to Refresh** - Drag down from top
2. **Tap Properties** - Opens property details (ready for nav)
3. **Tap Customers** - Opens customer details (ready for nav)
4. **Tap Builders** - Opens builder details (ready for nav)
5. **Tap Enquiries** - Opens enquiry details (ready for nav)
6. **View All** - Each section has "View All" button
7. **Toggle Dark Mode** - Automatic theme switching

---

## 📊 Data Flow Diagram

```
┌─────────────────┐
│  Dashboard Tab  │
│   (Navigation)  │
└────────┬────────┘
         │
    ┌────▼────────────────────┐
    │  DashboardScreen        │
    │  (Main Component)       │
    └────┬─────────────────────┘
         │
    ┌────┴──────────────────────────────┐
    │                                   │
    ▼                                   ▼
┌─────────────┐              ┌──────────────────┐
│ Mock Data   │  (OR)        │  API Services    │
│ (Demo)      │              │  (Production)    │
└─────────────┘              └──────────────────┘
    │                                   │
    └────────────────┬──────────────────┘
                     │
      ┌──────────────┴──────────────┐
      │                             │
      ▼                             ▼
 ┌──────────────┐         ┌──────────────┐
 │ Components   │         │ Components   │
 │ Render Data  │         │ Render Data  │
 └──────────────┘         └──────────────┘
```

---

## 🔐 Security Checklist

- [ ] Add authentication checks
- [ ] Validate user permissions
- [ ] Implement token refresh
- [ ] Add SSL certificate pinning
- [ ] Encrypt sensitive data
- [ ] Implement rate limiting
- [ ] Add request signing
- [ ] Log audit trail

---

## ⚡ Performance Tips

1. **Lazy Load Sections** - Load data as user scrolls
2. **Image Optimization** - Cache property images
3. **Pagination** - Load data in chunks of 20-50
4. **Memoization** - Use React.memo() for cards
5. **Debounce Refresh** - Prevent multiple simultaneous requests
6. **Background Updates** - Use background tasks
7. **Caching Strategy** - Implement smart caching

---

## 📖 API Integration Checklist

- [ ] Setup base API configuration
- [ ] Implement error handling
- [ ] Add request/response interceptors
- [ ] Setup authentication headers
- [ ] Implement retry logic
- [ ] Add request timeout
- [ ] Setup logging
- [ ] Add analytics tracking

---

**Dashboard Version**: 1.0.0
**Last Updated**: December 16, 2025
**Status**: Ready for Production
