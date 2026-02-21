import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../../../environments/environment';
import { Account } from '../models/account.model';
import { UpdateAccountRequest } from '../models/update-account-request.model';
import { ChangePasswordRequest } from '../models/change-password-request.model';

@Injectable({
  providedIn: 'root'
})
export class AccountService {
  private apiUrl = `${environment.apiBaseUrl}/api/account`;

  constructor(private http: HttpClient) { }

  getAccountDetails(): Observable<Account> {
    return this.http.get<Account>(`${this.apiUrl}/details?addAuth=true`);
                                                       
  }

  updateAccount(request: UpdateAccountRequest): Observable<Account> {
    return this.http.put<Account>(`${this.apiUrl}/update?addAuth=true`, request);
                                                    
  }

  changePassword(request: ChangePasswordRequest): Observable<any> {
    return this.http.post(`${this.apiUrl}/change-password?addAuth=true`, request);
                                                       
  }

  deleteAccount(): Observable<any> {
    return this.http.delete(`${this.apiUrl}/delete?addAuth=true`);
                                               
  }
}
