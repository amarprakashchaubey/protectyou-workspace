import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';

import { Claim } from '../models/claim.model';
import { environment } from '../../environment/environment';

@Injectable({
  providedIn: 'root'
})
export class ClaimService {

  private apiUrl = `${environment.apiUrl}/claims`;

  constructor(private http: HttpClient) {}

  // Get all claims with optional filters
  getClaims(
    search?: string,
    status?: string,
    type?: string
  ): Observable<Claim[]> {

    let params = new HttpParams();

    if (search) {
      params = params.set('search', search);
    }

    if (status) {
      params = params.set('status', status);
    }

    if (type) {
      params = params.set('type', type);
    }

    return this.http.get<Claim[]>(this.apiUrl, { params });
  }

  // Get claim details
  getClaimById(id: number): Observable<Claim> {
    return this.http.get<Claim>(`${this.apiUrl}/${id}`);
  }

  // Update claim status
  updateClaimStatus(id: number, newStatus: string): Observable<any> {
    return this.http.put(`${this.apiUrl}/${id}/status`, {
      newStatus
    });
  }

  // Get claim status history
  getClaimHistory(id: number): Observable<any[]> {
    return this.http.get<any[]>(`${this.apiUrl}/${id}/history`);
  }

  // Add communication message
  addMessage(id: number, sender: string, message: string): Observable<any> {
    return this.http.post(`${this.apiUrl}/${id}/messages`, {
      sender,
      message
    });
  }

  // Upload claim document
  uploadDocument(id: number, file: File): Observable<any> {
    const formData = new FormData();
    formData.append('file', file);

    return this.http.post(
      `${this.apiUrl}/${id}/documents`,
      formData
    );
  }
}