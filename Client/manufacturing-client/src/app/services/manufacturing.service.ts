import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root',
})
export class ManufacturingService {
  private http = inject(HttpClient);
  private baseUrl = 'https://localhost:7210/api';

  currentUser = 'Admin_Floor';

  private get headers() {
    return {
      headers: new HttpHeaders({
        'X-User': this.currentUser.trim() || 'Operator_Default',
      }),
    };
  }

  getCustomers(): Observable<any[]> {
    return this.http.get<any[]>(`${this.baseUrl}/Customer`);
  }
  saveCustomer(data: any): Observable<any> {
    return data.id
      ? this.http.put(`${this.baseUrl}/Customer/${data.id}`, data, this.headers)
      : this.http.post(`${this.baseUrl}/Customer`, data, this.headers);
  }
  deleteCustomer(id: number): Observable<any> {
    return this.http.delete(`${this.baseUrl}/Customer/${id}`, this.headers);
  }

  getMaterials(): Observable<any[]> {
    return this.http.get<any[]>(`${this.baseUrl}/RawMaterial`);
  }
  saveMaterial(data: any): Observable<any> {
    return data.id
      ? this.http.put(
          `${this.baseUrl}/RawMaterial/${data.id}`,
          data,
          this.headers
        )
      : this.http.post(`${this.baseUrl}/RawMaterial`, data, this.headers);
  }
  deleteMaterial(id: number): Observable<any> {
    return this.http.delete(`${this.baseUrl}/RawMaterial/${id}`, this.headers);
  }

  getWips(): Observable<any[]> {
    return this.http.get<any[]>(`${this.baseUrl}/Wip`);
  }
  saveWip(data: any): Observable<any> {
    return data.id
      ? this.http.put(`${this.baseUrl}/Wip/${data.id}`, data, this.headers)
      : this.http.post(`${this.baseUrl}/Wip`, data, this.headers);
  }
  deleteWip(id: number): Observable<any> {
    return this.http.delete(`${this.baseUrl}/Wip/${id}`, this.headers);
  }

  assignMaterial(
    wipId: number,
    rawMaterialId: number,
    quantityUsed: number
  ): Observable<any> {
    return this.http.post(
      `${this.baseUrl}/Wip/${wipId}/materials`,
      { rawMaterialId, quantityUsed },
      this.headers
    );
  }
  removeMaterial(assignmentId: number): Observable<any> {
    return this.http.delete(
      `${this.baseUrl}/Wip/materials/${assignmentId}`,
      this.headers
    );
  }
}
