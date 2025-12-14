import type { UserRole } from './User'

export enum BillingPeriod {
  Monthly = 'monthly',
  Yearly = 'yearly'
}

export interface PlanLimits {
  creditsPerMonth: number
  maxGroups: number
  maxStudentsPerGroup: number
  topUpMultiplier: number
}

export interface PlanPrice {
  monthly: number
  yearly: number
}

export interface TopUpOption {
  credits: number
  price: number
}

export interface SubscriptionPlan {
  tier: UserRole
  name: string
  description: string
  price: PlanPrice
  limits: PlanLimits
  features: string[]
  topUpOptions: TopUpOption[]
  popular?: boolean
}
