import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Subscription } from '../models';
import { environment } from 'src/environments/environment';

@Injectable({
  providedIn: 'root'
})
export class PaymentService {
  private apiUrl = `${environment.apiUrl}/billing`;

  constructor(private http: HttpClient) { }

  getSubscriptions(): Observable<any> {
    return this.http.get(`${this.apiUrl}/subscriptions`);
  }

  initiatePayment(subscriptionId: string): Observable<any> {
    return this.http.post(`${this.apiUrl}/initiate`, { subscriptionId });
  }

  verifyPayment(razorpayOrderId: string, razorpayPaymentId: string, razorpaySignature: string): Observable<any> {
    return this.http.post(`${this.apiUrl}/verify`, {
      razorpayOrderId,
      razorpayPaymentId,
      razorpaySignature
    });
  }
}
