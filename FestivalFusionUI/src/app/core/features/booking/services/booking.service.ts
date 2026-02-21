// src/app/core/features/booking/services/booking.service.ts
import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../../../environments/environment';
import { Booking } from '../models/booking.model';
import { UpdateBookingRequest } from '../models/update-booking-request.model';
import { CreateBookingRequest } from '../models/create-booking-request.model';

@Injectable({
  providedIn: 'root'
})
export class BookingService {
  private apiUrl = `${environment.apiBaseUrl}/api/booking`;

  constructor(private http: HttpClient) { }

  getAllBookings(): Observable<Booking[]> {
    return this.http.get<Booking[]>(`${this.apiUrl}?addAuth=true`);
  }

  getMyBookings(): Observable<Booking[]> {
    return this.http.get<Booking[]>(`${this.apiUrl}/my-bookings?addAuth=true`);
  }

  getBookingById(id: string): Observable<Booking> {
    return this.http.get<Booking>(`${this.apiUrl}/${id}?addAuth=true`);
  }

  createBooking(request: CreateBookingRequest): Observable<Booking> {
    return this.http.post<Booking>(`${this.apiUrl}?addAuth=true`, request);
  }

  updateBooking(id: string, request: UpdateBookingRequest): Observable<Booking> {
    return this.http.put<Booking>(`${this.apiUrl}/${id}?addAuth=true`, request);
  }

  cancelBooking(id: string): Observable<any> {
    return this.http.delete(`${this.apiUrl}/${id}?addAuth=true`);
  }

  getBookingsByFestival(festivalId: number): Observable<Booking[]> {
    return this.http.get<Booking[]>(`${this.apiUrl}/festival/${festivalId}?addAuth=true`);
  }
}