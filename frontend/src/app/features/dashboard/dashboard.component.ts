import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { AutomationService } from 'src/app/core/services/automation.service';
import { DashboardStats } from 'src/app/core/models';
import { ChartConfiguration } from 'chart.js';
import { BaseChartDirective } from 'ng2-charts';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CommonModule, BaseChartDirective],
  template: `
    <div class="min-h-screen bg-gradient-to-br from-slate-900 via-slate-800 to-slate-900 p-8">
      <div class="max-w-7xl mx-auto">
        <!-- Header -->
        <div class="mb-8">
          <h1 class="text-4xl font-bold text-white">Dashboard</h1>
          <p class="text-slate-400 mt-2">Welcome back! Here's your automation performance.</p>
        </div>

        <!-- Stats Grid -->
        <div class="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-6 mb-8">
          <div class="bg-slate-800 bg-opacity-50 backdrop-blur border border-slate-700 rounded-xl p-6">
            <p class="text-slate-400 text-sm">Total DMs Sent</p>
            <p class="text-3xl font-bold text-white mt-2">{{ stats?.totalDmsSent || 0 }}</p>
          </div>

          <div class="bg-slate-800 bg-opacity-50 backdrop-blur border border-slate-700 rounded-xl p-6">
            <p class="text-slate-400 text-sm">Active Automations</p>
            <p class="text-3xl font-bold text-white mt-2">{{ stats?.activeAutomations || 0 }}</p>
          </div>

          <div class="bg-slate-800 bg-opacity-50 backdrop-blur border border-slate-700 rounded-xl p-6">
            <p class="text-slate-400 text-sm">Success Rate</p>
            <p class="text-3xl font-bold text-white mt-2">{{ (stats?.averageSuccessRate || 0).toFixed(1) }}%</p>
          </div>

          <div class="bg-slate-800 bg-opacity-50 backdrop-blur border border-slate-700 rounded-xl p-6">
            <p class="text-slate-400 text-sm">This Month</p>
            <p class="text-3xl font-bold text-white mt-2">{{ stats?.dmsSentThisMonth || 0 }}/{{ stats?.dmsLimitThisMonth || 0 }}</p>
          </div>
        </div>

        <!-- Charts -->
        <div class="grid grid-cols-1 lg:grid-cols-2 gap-6 mb-8">
          <div class="bg-slate-800 bg-opacity-50 backdrop-blur border border-slate-700 rounded-xl p-6">
            <h2 class="text-lg font-semibold text-white mb-4">DMs per Day (Last 7 Days)</h2>
            <canvas
              baseChart
              [data]="dmsPerDayChartData"
              [options]="chartOptions"
              type="line"
            ></canvas>
          </div>

          <div class="bg-slate-800 bg-opacity-50 backdrop-blur border border-slate-700 rounded-xl p-6">
            <h2 class="text-lg font-semibold text-white mb-4">Top Automations</h2>
            <div class="space-y-3">
              <div *ngFor="let automation of stats?.topAutomations" class="flex items-center justify-between">
                <p class="text-slate-300">{{ automation.name }}</p>
                <span class="text-green-400 font-semibold">{{ automation.successRate.toFixed(1) }}%</span>
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>
  `,
  styles: []
})
export class DashboardComponent implements OnInit {
  stats: DashboardStats | null = null;
  dmsPerDayChartData: ChartConfiguration['data'] = { labels: [], datasets: [] };
  chartOptions: ChartConfiguration['options'] = {
    responsive: true,
    maintainAspectRatio: true,
    plugins: {
      legend: {
        display: false
      }
    }
  };

  constructor(private automationService: AutomationService) {}

  ngOnInit(): void {
    this.loadDashboardStats();
  }

  private loadDashboardStats(): void {
    this.automationService.getDashboardStats().subscribe({
      next: (response) => {
        this.stats = response.data;
        this.prepareDmsPerDayChart();
      },
      error: (error) => {
        console.error('Error loading dashboard stats:', error);
      }
    });
  }

  private prepareDmsPerDayChart(): void {
    if (!this.stats?.dmsPerDay) return;

    this.dmsPerDayChartData = {
      labels: this.stats.dmsPerDay.map(d => d.label),
      datasets: [
        {
          label: 'DMs Sent',
          data: this.stats.dmsPerDay.map(d => d.value),
          borderColor: '#3b82f6',
          backgroundColor: 'rgba(59, 130, 246, 0.1)',
          tension: 0.4
        }
      ]
    };
  }
}
