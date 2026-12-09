import { NgModule } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';
import { FormsModule } from '@angular/forms';

import { AppRoutingModule } from './app-routing.module';
import { AppComponent } from './app.component';

// Standalone components are imported, not declared
import { LoginComponent } from './components/login.component';
import { LeaveRequestComponent } from './components/leave-request.component';
import { PendingLeavesComponent } from './components/pending-leaves.component';

@NgModule({
  declarations: [
    AppComponent // Only AppComponent is declared here
  ],
  imports: [
    BrowserModule,
    AppRoutingModule,
    FormsModule,
    LoginComponent,          // <-- import standalone components
    LeaveRequestComponent,   // <-- import standalone components
    PendingLeavesComponent   // <-- import standalone components
  ],
  providers: [],
  bootstrap: [AppComponent]
})
export class AppModule { }
