import { Expense } from './expense.model';

export interface CategoryBreakdown {
  categoryName: string;
  totalAmount: number;
  percentage: number;
  color: string;
}

export interface DashboardSummary {
  totalIncome: number;
  totalExpense: number;
  netBalance: number;
  weeklyIncome: number;
  weeklyExpense: number;
  recentExpenses: Expense[];
  expenseCategoryBreakdown: CategoryBreakdown[];
  incomeCategoryBreakdown: CategoryBreakdown[];
  insights: string[];
}
