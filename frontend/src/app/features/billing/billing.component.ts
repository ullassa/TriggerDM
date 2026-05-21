import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { PaymentService } from 'src/app/core/services/payment.service';
import { Subscription } from 'src/app/core/models';

@Component({
  selector: 'app-billing',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div class="min-h-screen bg-gradient-to-br from-slate-900 via-slate-800 to-slate-900 p-8">
      <div class="max-w-7xl mx-auto">
        <h1 class="text-4xl font-bold text-white mb-8">Billing & Plans</h1>

        <div class="grid grid-cols-1 md:grid-cols-3 gap-6">
          <div *ngFor="let plan of subscriptions" class="bg-slate-800 bg-opacity-50 backdrop-blur border border-slate-700 rounded-xl p-8 hover:border-blue-500 transition">
            <h3 class="text-2xl font-bold text-white mb-2">{{ plan.planName }}</h3>
            <p class="text-3xl font-bold text-blue-400 mb-6">₹{{ (plan.priceInPaise / 100).toFixed(0) }}<span class="text-lg text-slate-400">/mo</span></p>

            <ul class="space-y-3 mb-6">
              <li class="text-slate-300 flex items-center">
                <span class="w-5 h-5 bg-blue-600 rounded-full mr-3 flex items-center justify-center text-white text-xs">✓</span>
                {{ plan.maxDmsPerMonth }} DMs/month
              </li>
              <li class="text-slate-300 flex items-center">
                <span class="w-5 h-5 bg-blue-600 rounded-full mr-3 flex items-center justify-center text-white text-xs">✓</span>
                {{ plan.maxAutomations }} Automations
              </li>
              <li class="text-slate-300 flex items-center">
                <span class="w-5 h-5 bg-blue-600 rounded-full mr-3 flex items-center justify-center text-white text-xs">✓</span>
                Analytics Dashboard
              </li>
            </ul>

            <button class="w-full py-2 bg-blue-600 hover:bg-blue-700 text-white font-semibold rounded-lg transition">
              Choose Plan
            </button>
          </div>
        </div>
      </div>
    </div>
  `,
  styles: []
})
export class BillingComponent implements OnInit {
  subscriptions: Subscription[] = [];

  constructor(private paymentService: PaymentService) {}

  ngOnInit(): void {
    this.loadSubscriptions();
  }

  private loadSubscriptions(): void {
    this.paymentService.getSubscriptions().subscribe({
      next: (response) => {
        this.subscriptions = response.data;
      },
      error: (error) => {
        console.error('Error loading subscriptions:', error);
      }
    });
  }
}
