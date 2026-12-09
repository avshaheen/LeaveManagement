import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { LoginComponent } from './components/login.component';
import { LeaveRequestComponent } from './components/leave-request.component';
import { PendingLeavesComponent } from './components/pending-leaves.component';

const routes: Routes = [
  { path: '', redirectTo: 'login', pathMatch: 'full' },
  { path: 'login', component: LoginComponent },
  { path: 'leave-request', component: LeaveRequestComponent },
  { path: 'pending-leaves', component: PendingLeavesComponent }
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule { }
