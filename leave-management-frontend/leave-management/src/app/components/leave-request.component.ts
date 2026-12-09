import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { HttpClient, HttpClientModule } from '@angular/common/http';
import { catchError } from 'rxjs/operators';
import { of } from 'rxjs';

@Component({
  selector: 'app-leave-request',
  standalone: true,
  imports: [CommonModule, FormsModule, HttpClientModule],
  templateUrl: './leave-request.component.html',
  styleUrls: ['./leave-request.component.css']
})
export class LeaveRequestComponent {
  leaveType: string = '';
  startDate: string = '';
  endDate: string = '';
  reason: string = '';

  constructor(private http: HttpClient) {}

  submitLeave() {
    if (!this.leaveType || !this.startDate || !this.endDate) {
      alert('Please fill all required fields.');
      return;
    }

    const newLeave = {
      employeeEmail: 'user@example.com', // Replace with logged-in user email
      leaveType: this.leaveType,
      startDate: this.startDate,
      endDate: this.endDate,
      reason: this.reason,
      status: 'Pending'
    };

    this.http.post('http://localhost:5000/api/leave', newLeave)
      .pipe(
        catchError(err => { console.error(err); alert('Failed to submit leave'); return of(null); })
      )
      .subscribe(res => {
        if (res) {
          alert('Leave request submitted successfully!');
          // Reset form
          this.leaveType = '';
          this.startDate = '';
          this.endDate = '';
          this.reason = '';
        }
      });
  }
}
