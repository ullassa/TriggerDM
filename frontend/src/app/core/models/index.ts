export interface User {
  id: string;
  email: string;
  firstName: string;
  lastName: string;
  profileImageUrl?: string;
}

export interface AuthResponse {
  success: boolean;
  message: string;
  accessToken: string;
  refreshToken: string;
  user: User;
}

export interface Automation {
  id: string;
  name: string;
  description: string;
  autoReplyMessage: string;
  optionalLink?: string;
  isActive: boolean;
  triggerCount: number;
  successCount: number;
  failureCount: number;
  successRate: number;
  keywords: string[];
  createdAt: string;
  updatedAt?: string;
}

export interface DmLog {
  id: string;
  instaUsernameFrom: string;
  messageSent: string;
  isSuccess: boolean;
  errorMessage?: string;
  automationName: string;
  sentAt: string;
}

export interface InstagramAccount {
  id: string;
  username: string;
  displayName: string;
  profilePictureUrl?: string;
  followersCount: number;
  isActive: boolean;
  isVerified: boolean;
  connectedAt: string;
}

export interface DashboardStats {
  totalDmsSent: number;
  activeAutomations: number;
  connectedAccounts: number;
  averageSuccessRate: number;
  dmsSentThisMonth: number;
  dmsLimitThisMonth: number;
  dmsPerDay: ChartDataPoint[];
  topAutomations: AutomationPerformance[];
}

export interface ChartDataPoint {
  label: string;
  value: number;
}

export interface AutomationPerformance {
  name: string;
  successCount: number;
  failureCount: number;
  successRate: number;
}

export interface Subscription {
  id: string;
  planName: string;
  maxDmsPerMonth: number;
  maxAutomations: number;
  priceInPaise: number;
}
