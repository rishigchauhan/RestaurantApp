import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { environment } from '../../../../environments/environment';

@Injectable({ providedIn: 'root' })
export class RestaurantService {
  private base = `${environment.apiBase}/restaurants`;
  constructor(private http: HttpClient) {}

  getAll(search?: string) {
    let params = new HttpParams();
    if (search?.trim()) params = params.set('search', search.trim());
    return this.http.get<any[]>(this.base, { params });
  }

  getById(id: number) { return this.http.get<any>(`${this.base}/${id}`); }
  create(dto: any) { return this.http.post<{id:number}>(this.base, dto); }
  update(id: number, dto: any) { return this.http.put<void>(`${this.base}/${id}`, dto); }
  delete(id: number) { return this.http.delete<void>(`${this.base}/${id}`); }
}
