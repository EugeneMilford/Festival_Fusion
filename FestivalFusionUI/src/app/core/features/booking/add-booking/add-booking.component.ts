// src/app/core/features/booking/add-booking/add-booking.component.ts
import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, ActivatedRoute, RouterModule } from '@angular/router';
import { BookingService } from '../services/booking.service';
import { FestivalService } from '../../festival/services/festival.service';
import { Festival } from '../../festival/models/festival.model';
import { CreateBookingRequest } from '../models/create-booking-request.model';

@Component({
  selector: 'app-add-booking',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterModule],
  templateUrl: './add-booking.component.html',
  styleUrl: './add-booking.component.css'
})
export class AddBookingComponent implements OnInit {
  model: CreateBookingRequest = {
    festivalId: 0,
    performanceId: 0,
    numberOfTickets: 1,
    ticketType: 'Standard'
  };

  festival?: Festival;
  ticketTypes = [
    { name: 'Standard', price: 50 },
    { name: 'VIP', price: 150 },
    { name: 'Premium', price: 250 },
    { name: 'Early Bird', price: 40 }
  ];

  constructor(
    private bookingService: BookingService,
    private festivalService: FestivalService,
    private router: Router,
    private route: ActivatedRoute
  ) { }

  ngOnInit(): void {
    this.route.paramMap.subscribe({
      next: (params) => {
        const festivalId = params.get('festivalId');
        if (festivalId) {
          this.model.festivalId = +festivalId;
          this.loadFestival(+festivalId);
        }
      }
    });
  }

  loadFestival(id: number): void {
    this.festivalService.getFestivalById(id).subscribe({
      next: (response) => {
        this.festival = response;
      },
      error: (error) => {
        console.error('Error loading festival:', error);
        alert('Failed to load festival details.');
      }
    });
  }

  calculateTotal(): number {
    const ticketType = this.ticketTypes.find(t => t.name === this.model.ticketType);
    return ticketType ? ticketType.price * this.model.numberOfTickets : 0;
  }

  onFormSubmit(): void {
    this.bookingService.createBooking(this.model).subscribe({
      next: () => {
        alert('Booking created successfully!');
        this.router.navigateByUrl('/admin/booking');
      },
      error: (error) => {
        console.error('Error creating booking:', error);
        alert('Failed to create booking. Please try again.');
      }
    });
  }
}
