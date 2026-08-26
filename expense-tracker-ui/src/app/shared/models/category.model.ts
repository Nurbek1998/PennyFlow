export const CategoryType = {
  Income: 0,
  Expense: 1
} as const;
export type CategoryType = typeof CategoryType[keyof typeof CategoryType];

export interface Category {
  id: string;
  name: string;
  type: CategoryType;
  color: string;
}
