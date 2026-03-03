var __decorate = (this && this.__decorate) || function (decorators, target, key, desc) {
    var c = arguments.length, r = c < 3 ? target : desc === null ? desc = Object.getOwnPropertyDescriptor(target, key) : desc, d;
    if (typeof Reflect === "object" && typeof Reflect.decorate === "function") r = Reflect.decorate(decorators, target, key, desc);
    else for (var i = decorators.length - 1; i >= 0; i--) if (d = decorators[i]) r = (c < 3 ? d(r) : c > 3 ? d(target, key, r) : d(target, key)) || r;
    return c > 3 && r && Object.defineProperty(target, key, r), r;
};
import { Component, signal } from "@angular/core";
import { FormsModule, FormControl, ReactiveFormsModule } from "@angular/forms";
import { CommonModule } from '@angular/common';
import { ApiDataService } from 'src/app/services/api-data.service';
import { SnackBarComponent } from './uicomponents/snackbar.component';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MatInputModule } from '@angular/material/input';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatNativeDateModule } from '@angular/material/core';
import { MatSelectModule } from '@angular/material/select';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
let OfficeBookingComponent = class OfficeBookingComponent {
    apiDataService;
    name = "";
    snackBarModel = signal({});
    init;
    offices = signal([]);
    employees = signal([]);
    rooms = signal([]);
    reserver = signal([]);
    officeId = 0;
    roomId = 0;
    employeeId = 0;
    participantsCount = 1;
    selectedDate = null;
    dateControl = new FormControl(new Date());
    hours = Array.from({ length: 24 }, (_, i) => i.toString().padStart(2, '0'));
    minutes = ['00', '05', '10', '15', '20', '25', '30', '35', '40', '45', '50', '55'];
    timeFromHour = '09';
    timeFromMin = '00';
    timeToHour = '18';
    timeToMin = '00';
    get timeFrom() { return `${this.timeFromHour}:${this.timeFromMin}`; }
    get timeTo() { return `${this.timeToHour}:${this.timeToMin}`; }
    constructor(apiDataService) {
        this.apiDataService = apiDataService;
    }
    ngOnInit() {
        this.GetOffices();
        this.GetEmployees();
        this.dateControl.valueChanges.subscribe(date => {
            this.selectedDate = date;
            if (this.selectedDate && this.roomId) {
                this.GetReserves(this.roomId, this.selectedDate);
            }
        });
    }
    GetOffices() {
        this.executeRequest(this.apiDataService.Get(`https://localhost:7196/api/Booking/GetOffices`), (data) => this.offices.set(data));
    }
    GetEmployees() {
        this.executeRequest(this.apiDataService.Get(`https://localhost:7196/api/Booking/GetEmployees`), (data) => this.employees.set(data));
    }
    GetRooms() {
        this.executeRequest(this.apiDataService.Get(`https://localhost:7196/api/Booking/GetRooms?officeId=${this.officeId}`), (data) => this.rooms.set(data));
    }
    GetReserves(roomId, date) {
        let formatted = `${date.getFullYear()}-${(date.getMonth() + 1)
            .toString().padStart(2, '0')}-${date.getDate()
            .toString().padStart(2, '0')}`;
        this.executeRequest(this.apiDataService.Get(`https://localhost:7196/api/Booking/GetReserves?roomId=${roomId}&date=${formatted}`), (data) => this.reserver.set(data));
    }
    CancelBooking(reserveId) {
        this.executeRequest(this.apiDataService.Delete(`https://localhost:7196/api/Booking/${reserveId}`), () => {
            let dateObj = this.selectedDate ?? this.dateControl.value;
            if (dateObj && this.roomId) {
                this.GetReserves(this.roomId, dateObj);
            }
        }, 'Booking was canceled');
    }
    CreateBooking(request) {
        this.executeRequest(this.apiDataService.Post('https://localhost:7196/api/Booking/CreateBooking', request), () => {
            let dateObj = this.selectedDate ?? this.dateControl.value;
            if (dateObj && this.roomId) {
                this.GetReserves(this.roomId, dateObj);
            }
        }, 'Booking was created');
    }
    onRoomChange(roomId) {
        this.roomId = roomId;
        let dateObj = this.selectedDate ?? this.dateControl.value;
        if (dateObj && this.roomId) {
            this.GetReserves(this.roomId, dateObj);
        }
    }
    onCreateBooking() {
        let dateObj = this.selectedDate ?? this.dateControl.value;
        let date = `${dateObj.getFullYear()}-${(dateObj.getMonth() + 1)
            .toString().padStart(2, '0')}-${dateObj.getDate()
            .toString().padStart(2, '0')}`;
        const request = {
            roomId: this.roomId,
            employeeId: this.employeeId,
            startTime: `${date}T${this.timeFrom}:00`,
            endTime: `${date}T${this.timeTo}:00`,
            participantsCount: this.participantsCount
        };
        this.CreateBooking(request);
    }
    executeRequest(observable, onSuccess, successMessage) {
        observable.subscribe({
            next: (d) => this.handleApiResult(d, onSuccess, successMessage),
            error: (err) => this.handleError(err)
        });
    }
    handleApiResult(result, onSuccess, successMessage) {
        if (result.state) {
            if (successMessage) {
                this.snackBarModel.set({
                    isError: false,
                    message: successMessage
                });
            }
            if (onSuccess) {
                onSuccess(result.data);
            }
        }
        else {
            this.snackBarModel.set({
                isError: true,
                message: result.message
            });
        }
    }
    handleError(err) {
        const message = err.error?.message ??
            err.message ??
            'Unknown error';
        this.snackBarModel.set({
            isError: true,
            message
        });
    }
};
OfficeBookingComponent = __decorate([
    Component({
        selector: "office-booking-app",
        standalone: true,
        imports: [FormsModule,
            ReactiveFormsModule,
            CommonModule,
            SnackBarComponent,
            MatDatepickerModule,
            MatInputModule,
            MatFormFieldModule,
            MatNativeDateModule,
            MatSelectModule,
            MatButtonModule,
            MatCardModule],
        providers: [ApiDataService],
        templateUrl: 'app.component.html',
        styleUrls: ['./app.component.css']
    })
], OfficeBookingComponent);
export { OfficeBookingComponent };
//# sourceMappingURL=app.component.js.map