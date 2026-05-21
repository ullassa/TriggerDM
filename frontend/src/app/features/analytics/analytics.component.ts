import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-analytics',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div class="min-h-screen bg-gradient-to-br from-slate-900 via-slate-800 to-slate-900 p-8">
      <div class="max-w-7xl mx-auto">
        <h1 class="text-4xl font-bold text-white mb-8">Analytics</h1>
        
        <div class="grid grid-cols-1 md:grid-cols-2 gap-6">
          <!-- DM Logs Card -->
          <div class="bg-slate-800 bg-opacity-50 backdrop-blur border border-slate-700 rounded-xl p-6">
            <h2 class="text-lg font-semibold text-white mb-4">Recent DM Logs</h2>
            <p class="text-slate-400">DM activity will appear here...</p>
          </div>

          <!-- Performance Card -->
          <div class="bg-slate-800 bg-opacity-50 backdrop-blur border border-slate-700 rounded-xl p-6">
            <h2 class="text-lg font-semibold text-white mb-4">Performance Metrics</h2>
            <p class="text-slate-400">Performance analytics will appear here...</p>
          </div>
        </div>
      </div>
    </div>
  `,
  styles: []
})
export class AnalyticsComponent {}
