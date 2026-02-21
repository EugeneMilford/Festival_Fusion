export interface CreateBookingRequest {
  festivalId: number;
  performanceId?: number | null;
  numberOfTickets: number;
  ticketType: string;
}