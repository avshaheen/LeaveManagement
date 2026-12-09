import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { HttpClient, HttpClientModule } from '@angular/common/http';
import { FormsModule } from '@angular/forms';
import { catchError } from 'rxjs/operators';
import { of } from 'rxjs';

interface LeaveRequest {
  id: number;
  employeeEmail: string;
  leaveType: string;
  startDate: string;
  endDate: string;
  reason: string;
  status: string; // "Pending", "Approved", "Rejected"
}

@Component({
  selector: 'app-pending-leaves',
  standalone: true,
  imports: [CommonModule, FormsModule, HttpClientModule],
  templateUrl: './pending-leaves.component.html',
  styleUrls: ['./pending-leaves.component.css']
})
export class PendingLeavesComponent implements OnInit {
  leaves: LeaveRequest[] = [];
  searchEmail: string = '';
  filterType: string = '';
  page: number = 1;
  pageSize: number = 5;

  constructor(private http: HttpClient) {}

  ngOnInit() {
    this.fetchPendingLeaves();
  }

  fetchPendingLeaves() {
    this.http.get<LeaveRequest[]>('http://localhost:5000/api/leave/pending')
      .pipe(catchError(err => { console.error(err); return of([]); }))
      .subscribe(data => this.leaves = data);
  }

  approve(leave: LeaveRequest) {
    this.http.put(`http://localhost:5000/api/leave/${leave.id}/approve`, {})
      .pipe(catchError(err => { console.error(err); alert('Failed to approve'); return of(null); }))
      .subscribe(() => {
        leave.status = 'Approved';
        alert('Leave approved!');
      });
  }

  reject(leave: LeaveRequest) {
    this.http.put(`http://localhost:5000/api/leave/${leave.id}/reject`, {})
      .pipe(catchError(err => { console.error(err); alert('Failed to reject'); return of(null); }))
      .subscribe(() => {
        leave.status = 'Rejected';
        alert('Leave rejected!');
      });
  }

  filteredLeaves() {
    return this.leaves
      .filter(l => !this.filterType || l.leaveType === this.filterType)
      .filter(l => !this.searchEmail || l.employeeEmail.includes(this.searchEmail));
  }
}
