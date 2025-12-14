import type { SubscriptionPlan } from '~/types/Subscription'
import { UserRole } from '~/types/User'

export const SUBSCRIPTION_PLANS: SubscriptionPlan[] = [
  {
    tier: UserRole.Student,
    name: 'Student',
    description: 'For students who want to answer quizzes and be part of a group',
    price: {
      monthly: 0,
      yearly: 0
    },
    limits: {
      creditsPerMonth: 0,
      maxGroups: -1,
      maxStudentsPerGroup: 0,
      topUpMultiplier: 0
    },
    features: [
      'Answer unlimited quizzes',
      'Join multiple groups',
      'Track your progress',
      'Receive instant feedback'
    ],
    topUpOptions: []
  },
  {
    tier: UserRole.Basic,
    name: 'Basic',
    description: 'Perfect for individual teachers getting started',
    price: {
      monthly: 12.99,
      yearly: 124.99
    },
    limits: {
      creditsPerMonth: 400,
      maxGroups: 5,
      maxStudentsPerGroup: 30,
      topUpMultiplier: 1
    },
    features: [
      'AI-powered quiz generation',
      '400 credits/month',
      '5 groups',
      '30 students per group'
    ],
    topUpOptions: [
      { credits: 100, price: 2.49 },
      { credits: 500, price: 9.99 },
      { credits: 2000, price: 34.99 }
    ]
  },
  {
    tier: UserRole.Premium,
    name: 'Premium',
    description: 'For professional teachers with larger classes',
    price: {
      monthly: 29.99,
      yearly: 287.99
    },
    limits: {
      creditsPerMonth: 2000,
      maxGroups: 25,
      maxStudentsPerGroup: 200,
      topUpMultiplier: 2
    },
    features: [
      'AI-powered quiz generation',
      '2,000 credits/month',
      '25 groups',
      '200 students per group',
      '2× top-up credits bonus',
      'Priority support'
    ],
    topUpOptions: [
      { credits: 200, price: 2.49 },
      { credits: 1000, price: 9.99 },
      { credits: 4000, price: 34.99 }
    ],
    popular: true
  }
]
