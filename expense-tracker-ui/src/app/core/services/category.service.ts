import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { BehaviorSubject, Observable, tap } from 'rxjs';
import { Category } from '../../shared/models/category.model';

@Injectable({ providedIn: 'root' })
export class CategoryService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = 'http://localhost:5028/api/categories';

  private categoriesSubject = new BehaviorSubject<Category[]>([]);
  categories$ = this.categoriesSubject.asObservable();

  loadCategories(): Observable<Category[]> {
    return this.http.get<Category[]>(this.apiUrl).pipe(
      tap(categories => this.categoriesSubject.next(categories))
    );
  }

  addCategory(data: { name: string; type: number; color: string }): Observable<Category> {
    return this.http.post<Category>(this.apiUrl, data).pipe(
      tap(cat => this.categoriesSubject.next([...this.categoriesSubject.getValue(), cat]))
    );
  }

  getCategoryById(id: string): Category | undefined {
    return this.categoriesSubject.getValue().find(c => c.id === id);
  }
}
