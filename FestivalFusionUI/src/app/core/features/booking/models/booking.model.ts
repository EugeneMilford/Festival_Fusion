export interface Booking {
  bookingId: string;
  festivalId: number;
  festivalName: string;
  performanceId?: number;
  performanceTitle?: string;
  artistName?: string;
  userId: string;
  userEmail: string;
  numberOfTickets: number;
  ticketType: string;
  totalPrice: number;
  bookingDate: Date;
  bookingStatus: string;
  paymentStatus: string;
  festivalStartDate: Date;
  festivalEndDate: Date;
}