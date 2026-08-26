import {
  Component, OnInit, OnDestroy, inject,
  ViewChild, ElementRef, signal, computed
} from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { Chart, ArcElement, Tooltip, DoughnutController } from 'chart.js';
import { Subscription } from 'rxjs';
import { DashboardService } from '../../core/services/dashboard.service';
import { CategoryService } from '../../core/services/category.service';
import { DashboardSummary, CategoryBreakdown } from '../../shared/models/dashboard.model';
import { Category, CategoryType } from '../../shared/models/category.model';

Chart.register(ArcElement, Tooltip, DoughnutController);

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './dashboard.html',
  styleUrl: './dashboard.scss'
})
export class DashboardComponent implements OnInit, OnDestroy {
  private dashboardService = inject(DashboardService);
  private categoryService = inject(CategoryService);

  @ViewChild('donutChart') donutChartRef!: ElementRef<HTMLCanvasElement>;

  summary = signal<DashboardSummary | null>(null);
  categories = signal<Category[]>([]);
  loading = signal(true);
  activeChartTab = signal<'expenses' | 'incomes'>('expenses');

  activeChartData = computed<CategoryBreakdown[]>(() => {
    const s = this.summary();
    if (!s) return [];
    return this.activeChartTab() === 'expenses'
      ? (s.expenseCategoryBreakdown ?? [])
      : (s.incomeCategoryBreakdown ?? []);
  });

  private readonly distinctColors = [
    '#6B82E8', '#9B7FCC', '#3AAF82', '#5499D8', '#C89A38',
    '#CC7A9E', '#28B0AA', '#CC8040', '#5ABF78', '#A85FC8'
  ];

  chartColors = computed<string[]>(() =>
    this.activeChartData().map((item, i) =>
      item.color || this.distinctColors[i % this.distinctColors.length]
    )
  );

  private chart: Chart | null = null;
  private tooltipEl: HTMLElement | null = null;
  private sub = new Subscription();

  ngOnInit() {
    this.sub.add(
      this.categoryService.loadCategories().subscribe(cats => this.categories.set(cats))
    );
    this.sub.add(
      this.dashboardService.loadSummary().subscribe({
        next: s => {
          this.summary.set(s);
          this.loading.set(false);
          setTimeout(() => this.renderChart(s), 0);
        },
        error: () => this.loading.set(false)
      })
    );
  }

  switchTab(tab: 'expenses' | 'incomes') {
    this.activeChartTab.set(tab);
    const s = this.summary();
    if (s) setTimeout(() => this.renderChart(s), 0);
  }

  getChartTotal(): number {
    return this.activeChartData().reduce((sum, item) => sum + item.totalAmount, 0);
  }

  private getOrCreateTooltip(): HTMLElement {
    if (!this.tooltipEl) {
      const el = document.createElement('div');
      // Attach to body so it can appear anywhere without overflow constraints
      Object.assign(el.style, {
        position: 'fixed',
        pointerEvents: 'none',
        opacity: '0',
        zIndex: '9999',
        left: '-9999px',
        top: '-9999px',
        transition: 'opacity 0.15s ease',
      });
      document.body.appendChild(el);
      this.tooltipEl = el;
    }
    return this.tooltipEl;
  }

  private externalTooltip(context: { chart: any; tooltip: any }) {
    const { chart, tooltip } = context;
    const el = this.getOrCreateTooltip();

    if (tooltip.opacity === 0) {
      el.style.opacity = '0';
      return;
    }

    const dataPoints = tooltip.dataPoints;
    if (!dataPoints?.length) return;
    const idx = dataPoints[0].dataIndex;
    const data = this.activeChartData();
    const item = data[idx];
    if (!item) return;

    const colors = this.chartColors();
    const segColor = colors[idx] ?? '#6366f1';

    const isDark = document.documentElement.classList.contains('dark');
    const bg = isDark ? '#1e293b' : '#ffffff';
    const borderCol = isDark ? '#334155' : '#e2e8f0';
    const titleCol = isDark ? '#f1f5f9' : '#0f172a';
    const subCol = isDark ? '#94a3b8' : '#64748b';

    const amount = new Intl.NumberFormat('en-US', { style: 'currency', currency: 'USD' }).format(item.totalAmount);
    const pct = item.percentage.toFixed(1);

    el.innerHTML = `
      <div style="display:flex;align-items:center;gap:8px;margin-bottom:8px;">
        <div style="width:10px;height:10px;border-radius:3px;background:${segColor};flex-shrink:0;"></div>
        <span style="font-weight:600;font-size:13px;color:${titleCol};font-family:'Inter',sans-serif;letter-spacing:-0.01em;">${item.categoryName}</span>
      </div>
      <div style="font-size:1.25rem;font-weight:700;color:${titleCol};font-family:'Plus Jakarta Sans','Inter',sans-serif;letter-spacing:-0.03em;font-variant-numeric:tabular-nums;line-height:1;margin-bottom:4px;">${amount}</div>
      <div style="font-size:12px;color:${subCol};font-family:'Inter',sans-serif;font-weight:500;">${pct}% of total</div>
    `;

    Object.assign(el.style, {
      background: bg,
      border: `1px solid ${borderCol}`,
      borderRadius: '12px',
      padding: '12px 16px',
      boxShadow: isDark
        ? '0 8px 24px rgba(0,0,0,0.4),0 2px 8px rgba(0,0,0,0.3)'
        : '0 8px 24px rgba(0,0,0,0.1),0 2px 8px rgba(0,0,0,0.06)',
      opacity: '1',
      minWidth: '160px',
    });

    // Position tooltip using fixed coordinates (viewport-relative) so it can
    // appear outside the chart container without any overflow clipping
    const rect = chart.canvas.getBoundingClientRect();
    const canvasW = rect.width;
    const canvasH = rect.height;
    const centerX = rect.left + canvasW / 2;
    const centerY = rect.top + canvasH / 2;

    const tipW = el.offsetWidth || 140;
    const tipH = el.offsetHeight || 72;

    // Absolute position in viewport
    const absX = rect.left + tooltip.caretX;
    const absY = rect.top + tooltip.caretY;

    // Push tooltip outward from chart center so it never overlaps center text
    let x: number;
    let y: number;

    if (absX >= centerX) {
      x = absX + 14;
    } else {
      x = absX - tipW - 14;
    }

    if (absY >= centerY) {
      y = absY + 14;
    } else {
      y = absY - tipH - 14;
    }

    // Keep within viewport
    x = Math.max(8, Math.min(x, window.innerWidth - tipW - 8));
    y = Math.max(8, Math.min(y, window.innerHeight - tipH - 8));

    el.style.left = `${x}px`;
    el.style.top = `${y}px`;
  }

  private renderChart(summary: DashboardSummary) {
    // Hide tooltip during re-render
    if (this.tooltipEl) {
      this.tooltipEl.style.opacity = '0';
    }

    const tab = this.activeChartTab();
    const data = tab === 'expenses'
      ? (summary.expenseCategoryBreakdown ?? [])
      : (summary.incomeCategoryBreakdown ?? []);

    if (!this.donutChartRef?.nativeElement || !data.length) {
      if (this.chart) { this.chart.destroy(); this.chart = null; }
      return;
    }

    if (this.chart) this.chart.destroy();

    const isDark = document.documentElement.classList.contains('dark');
    const sliceBorder = isDark ? '#1e293b' : '#ffffff';
    const colors = this.chartColors();

    this.chart = new Chart(this.donutChartRef.nativeElement, {
      type: 'doughnut',
      data: {
        labels: data.map(c => c.categoryName),
        datasets: [{
          data: data.map(c => c.totalAmount),
          backgroundColor: colors,
          borderWidth: 2,
          borderColor: sliceBorder,
          hoverOffset: 10,
        }]
      },
      options: {
        responsive: true,
        maintainAspectRatio: false,
        cutout: 0,
        animation: { duration: 600, easing: 'easeInOutQuart' },
        plugins: {
          legend: { display: false },
          tooltip: {
            enabled: false,
            external: (ctx) => this.externalTooltip(ctx)
          }
        }
      }
    });
  }

  getCategoryName(categoryId: string): string {
    return this.categories().find(c => c.id === categoryId)?.name ?? 'Unknown';
  }

  getCategoryColor(categoryId: string): string {
    return this.categories().find(c => c.id === categoryId)?.color ?? '#6366f1';
  }

  getInsightIcon(insight: string): string {
    const lower = insight.toLowerCase();
    if (lower.includes('warn') || lower.includes('high') || lower.includes('exceed')) return '⚠️';
    if (lower.includes('great') || lower.includes('good') || lower.includes('saving')) return '✅';
    return 'ℹ️';
  }

  formatCurrency(value: number): string {
    return new Intl.NumberFormat('en-US', { style: 'currency', currency: 'USD' }).format(value);
  }

  isIncomeTransaction(categoryId: string): boolean {
    return this.categories().find(c => c.id === categoryId)?.type === CategoryType.Income;
  }

  getWeeklyBarWidth(amount: number, total: number): string {
    if (total === 0) return '0%';
    return Math.min(Math.round((amount / total) * 100), 100) + '%';
  }

  formatDate(dateStr: string): string {
    return new Date(dateStr).toLocaleDateString('en-US', {
      month: 'short', day: 'numeric', year: 'numeric'
    });
  }

  ngOnDestroy() {
    this.sub.unsubscribe();
    this.chart?.destroy();
    if (this.tooltipEl) {
      this.tooltipEl.remove();
      this.tooltipEl = null;
    }
  }
}
