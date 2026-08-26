export interface Expense {
  id: string;
  amount: number;
  description: string;
  categoryId: string;
  userId: string;
  createdDate: string;
  updatedDate: string;
}

export interface CreateExpenseRequest {
  amount: number;
  description: string;
  categoryId: string;
}
