import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { BehaviorSubject, Observable, tap } from 'rxjs';
import { DashboardSummary } from '../../shared/models/dashboard.model';

@Injectable({ providedIn: 'root' })
export class DashboardService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = 'http://localhost:5028/api/dashboard/summary';

  private summarySubject = new BehaviorSubject<DashboardSummary | null>(null);
  summary$ = this.summarySubject.asObservable();

  loadSummary(): Observable<DashboardSummary> {
    return this.http.get<DashboardSummary>(this.apiUrl).pipe(
      tap(summary => this.summarySubject.next(summary))
    );
  }

  refresh(): void {
    this.loadSummary().subscribe();
  }
}
