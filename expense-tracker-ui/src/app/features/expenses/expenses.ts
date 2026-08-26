import { Component, OnInit, OnDestroy, inject, signal, computed } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, FormControl, Validators } from '@angular/forms';
import { HttpErrorResponse } from '@angular/common/http';
import { Subscription } from 'rxjs';
import { ExpenseService } from '../../core/services/expense.service';
import { CategoryService } from '../../core/services/category.service';
import { DashboardService } from '../../core/services/dashboard.service';
import { Expense } from '../../shared/models/expense.model';
import { Category, CategoryType } from '../../shared/models/category.model';
import { ApiError } from '../../shared/models/auth.model';

type ActiveTab = 'expense' | 'income';

@Component({
  selector: 'app-expenses',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './expenses.html',
  styleUrl: './expenses.scss'
})
export class ExpensesComponent implements OnInit, OnDestroy {
  private expenseService = inject(ExpenseService);
  private categoryService = inject(CategoryService);
  private dashboardService = inject(DashboardService);
  private fb = inject(FormBuilder);

  expenses = signal<Expense[]>([]);
  categories = signal<Category[]>([]);
  loading = signal(true);
  loadError = signal<string | null>(null);
  modalOpen = signal(false);
  submitting = signal(false);
  submitError = signal<string | null>(null);
  deleteConfirmId = signal<string | null>(null);
  activeTab = signal<ActiveTab>('expense');
  activeDescChip = signal<string | null>(null);
  showNewCatForm = signal(false);
  activeCatChip = signal<string | null>(null);
  selectedColor = signal('#6366f1');
  categoryCreating = signal(false);
  categoryError = signal<string | null>(null);

  readonly presetColors = [
    '#6366f1', '#ec4899', '#f59e0b', '#10b981',
    '#3b82f6', '#ef4444', '#8b5cf6', '#06b6d4',
    '#f97316', '#84cc16', '#0ea5e9', '#a855f7'
  ];

  private readonly expenseDescChips = [
    'Food', 'Fast Food', 'Restaurant', 'Palov',
    'Taxi', 'Travel', 'Shopping', 'Tech',
    'Car', 'Credit', 'Rent', 'Health',
    'Utilities', 'Education'
  ];
  private readonly incomeDescChips = [
    'Salary', 'Freelance', 'Bonus', 'Gift',
    'Investment', 'Business', 'Rental Income', 'Commission'
  ];
  private readonly expenseCatChips = [
    'Food & Dining', 'Transport', 'Shopping', 'Entertainment',
    'Health', 'Utilities', 'Rent', 'Education', 'Travel', 'Tech'
  ];
  private readonly incomeCatChips = [
    'Salary', 'Freelance', 'Investment', 'Business', 'Gift', 'Rental'
  ];

  descriptionChips = computed(() =>
    this.activeTab() === 'income' ? this.incomeDescChips : this.expenseDescChips
  );
  categoryNameChips = computed(() =>
    this.activeTab() === 'income' ? this.incomeCatChips : this.expenseCatChips
  );

  filteredExpenses = computed(() => {
    const targetType = this.activeTab() === 'income' ? CategoryType.Income : CategoryType.Expense;
    const cats = this.categories();
    return this.expenses().filter(e => {
      const cat = cats.find(c => c.id === e.categoryId);
      return cat?.type === targetType;
    });
  });

  filteredCategories = computed(() => {
    const targetType = this.activeTab() === 'income' ? CategoryType.Income : CategoryType.Expense;
    return this.categories().filter(c => c.type === targetType);
  });

  form = this.fb.group({
    amount: [null as number | null, [Validators.required, Validators.min(0.01)]],
    description: [''],
    categoryId: ['', Validators.required]
  });

  newCatName = new FormControl('', Validators.required);

  private sub = new Subscription();

  ngOnInit() {
    this.sub.add(
      this.categoryService.loadCategories().subscribe({
        next: cats => this.categories.set(cats),
        error: () => {}
      })
    );
    this.sub.add(
      this.expenseService.loadExpenses().subscribe({
        next: expenses => {
          this.expenses.set(expenses);
          this.loading.set(false);
        },
        error: () => {
          this.loadError.set('Failed to load transactions. Please refresh the page.');
          this.loading.set(false);
        }
      })
    );
  }

  setTab(tab: ActiveTab) {
    this.activeTab.set(tab);
  }

  openModal() {
    this.form.reset();
    this.newCatName.reset();
    this.submitError.set(null);
    this.categoryError.set(null);
    this.showNewCatForm.set(false);
    this.activeDescChip.set(null);
    this.activeCatChip.set(null);
    this.selectedColor.set('#6366f1');
    this.modalOpen.set(true);
    this.autoSelectCategoryIfObvious();
  }

  private autoSelectCategoryIfObvious(preferName?: string) {
    const cats = this.filteredCategories();
    if (!cats.length) return;

    if (preferName) {
      const lower = preferName.toLowerCase();
      const match = cats.find(c =>
        c.name.toLowerCase().includes(lower) || lower.includes(c.name.toLowerCase())
      );
      if (match) { this.form.patchValue({ categoryId: match.id }); return; }
    }

    if (cats.length === 1) {
      this.form.patchValue({ categoryId: cats[0].id });
    }
  }

  closeModal() {
    this.modalOpen.set(false);
    this.submitError.set(null);
    this.form.reset();
    this.newCatName.reset();
    this.showNewCatForm.set(false);
    this.activeDescChip.set(null);
    this.activeCatChip.set(null);
    this.categoryError.set(null);
  }

  selectDescChip(chip: string) {
    if (this.activeDescChip() === chip) {
      this.activeDescChip.set(null);
      this.form.patchValue({ description: '' });
    } else {
      this.activeDescChip.set(chip);
      this.form.patchValue({ description: chip });
      this.autoSelectCategoryIfObvious(chip);
    }
  }

  onDescriptionInput() {
    this.activeDescChip.set(null);
  }

  toggleNewCatForm() {
    this.showNewCatForm.update(v => !v);
    if (!this.showNewCatForm()) {
      this.newCatName.reset();
      this.activeCatChip.set(null);
      this.categoryError.set(null);
    }
  }

  selectCategoryChip(chip: string) {
    if (this.activeCatChip() === chip) {
      this.activeCatChip.set(null);
      this.newCatName.setValue('');
    } else {
      this.activeCatChip.set(chip);
      this.newCatName.setValue(chip);
    }
  }

  onCategoryNameInput() {
    this.activeCatChip.set(null);
  }

  submitNewCategory() {
    if (this.newCatName.invalid) {
      this.newCatName.markAsTouched();
      return;
    }

    this.categoryCreating.set(true);
    this.categoryError.set(null);
    const type = this.activeTab() === 'income' ? CategoryType.Income : CategoryType.Expense;

    this.categoryService.addCategory({
      name: this.newCatName.value!,
      type,
      color: this.selectedColor()
    }).subscribe({
      next: newCat => {
        this.categories.update(cats => [...cats, newCat]);
        this.form.patchValue({ categoryId: newCat.id });
        this.showNewCatForm.set(false);
        this.newCatName.reset();
        this.activeCatChip.set(null);
        this.categoryCreating.set(false);
      },
      error: () => {
        this.categoryError.set('Failed to create category. Try again.');
        this.categoryCreating.set(false);
      }
    });
  }

  submitExpense() {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.submitting.set(true);
    this.submitError.set(null);
    const { amount, description, categoryId } = this.form.value;

    this.expenseService
      .addExpense({ amount: amount!, description: description ?? '', categoryId: categoryId! })
      .subscribe({
        next: newExpense => {
          this.expenses.update(list => [newExpense, ...list]);
          this.dashboardService.refresh();
          this.closeModal();
          this.submitting.set(false);
        },
        error: (err: HttpErrorResponse) => {
          this.submitting.set(false);
          const body = err.error as ApiError;

          if (body?.errors) {
            const allMessages = Object.values(body.errors).flat();
            this.submitError.set(allMessages[0] ?? body.errorMessage);
          } else if (body?.errorMessage) {
            this.submitError.set(body.errorMessage);
          } else {
            this.submitError.set('Failed to save. Please try again.');
          }
        }
      });
  }

  confirmDelete(id: string) {
    this.deleteConfirmId.set(id);
  }

  cancelDelete() {
    this.deleteConfirmId.set(null);
  }

  deleteExpense(id: string) {
    this.expenseService.deleteExpense(id).subscribe({
      next: () => {
        this.expenses.update(list => list.filter(e => e.id !== id));
        this.dashboardService.refresh();
        this.deleteConfirmId.set(null);
      },
      error: () => {}
    });
  }

  getCategoryById(id: string): Category | undefined {
    return this.categories().find(c => c.id === id);
  }

  isIncome(categoryId: string): boolean {
    return this.categories().find(c => c.id === categoryId)?.type === CategoryType.Income;
  }

  formatCurrency(value: number): string {
    return new Intl.NumberFormat('en-US', { style: 'currency', currency: 'USD' }).format(value);
  }

  formatDate(dateStr: string): string {
    return new Date(dateStr).toLocaleDateString('en-US', { month: 'short', day: 'numeric', year: 'numeric' });
  }

  ngOnDestroy() {
    this.sub.unsubscribe();
  }
}
