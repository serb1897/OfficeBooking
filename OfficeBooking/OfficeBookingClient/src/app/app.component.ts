import { Component, signal } from "@angular/core";
import { FormsModule, FormControl, ReactiveFormsModule } from "@angular/forms";
import { CommonModule } from '@angular/common';
import { ApiDataService, IApiResultObject } from 'src/app/services/api-data.service';
import { ISnackBarModel, SnackBarComponent } from './uicomponents/snackbar.component';
import { IOffice, IEmployee, IRoom, IReserve, ICreatingRequest } from './dto/offices-models';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MatInputModule } from '@angular/material/input';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatNativeDateModule } from '@angular/material/core';
import { MatSelectModule } from '@angular/material/select';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { Observable } from 'rxjs';

@Component({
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
export class OfficeBookingComponent {
    name = "";
    snackBarModel = signal<ISnackBarModel>({} as ISnackBarModel);
    private init!: IApiResultObject;
    offices = signal<IOffice[]>([]);
    employees = signal<IEmployee[]>([]);
    rooms = signal<IRoom[]>([]);
    reserver = signal<IReserve[]>([]);
    officeId: number = 0;
    roomId: number = 0;
    employeeId: number = 0;
    participantsCount: number = 1;
    selectedDate: Date | null = null;
    dateControl = new FormControl<Date>(new Date());
    
    hours: string[] = Array.from({ length: 24 }, (_, i) => i.toString().padStart(2, '0'));
    minutes: string[] = ['00', '05', '10', '15', '20', '25', '30', '35', '40', '45', '50', '55'];

    timeFromHour: string = '09';
    timeFromMin: string = '00';
    timeToHour: string = '18';
    timeToMin: string = '00';

    get timeFrom(): string { return `${this.timeFromHour}:${this.timeFromMin}`; }
    get timeTo(): string { return `${this.timeToHour}:${this.timeToMin}`; }


    constructor(private apiDataService: ApiDataService) { }

    ngOnInit(): void {
        this.GetOffices();
        this.GetEmployees();

        this.dateControl.valueChanges.subscribe(date => {
            this.selectedDate = date;
            if (this.selectedDate && this.roomId) {
                this.GetReserves(this.roomId, this.selectedDate);
            }
        });
    }

    GetOffices(): void {
        this.executeRequest<any[]>(
            this.apiDataService.Get(`https://localhost:7196/api/Booking/GetOffices`),
            (data) => this.offices.set(data)
        );
    }

    GetEmployees(): void {
        this.executeRequest<any[]>(
            this.apiDataService.Get(`https://localhost:7196/api/Booking/GetEmployees`),
            (data) => this.employees.set(data)
        );
    }

    GetRooms(): void {
        this.executeRequest<any[]>(
            this.apiDataService.Get(`https://localhost:7196/api/Booking/GetRooms?officeId=${this.officeId}`),
            (data) => this.rooms.set(data)
        );
    }

    GetReserves(roomId: number, date: Date): void {
        let formatted = `${date.getFullYear()}-${(date.getMonth() + 1)
            .toString().padStart(2, '0')}-${date.getDate()
                .toString().padStart(2, '0')}`;

        this.executeRequest<any[]>(
            this.apiDataService.Get(`https://localhost:7196/api/Booking/GetReserves?roomId=${roomId}&date=${formatted}`),
            (data) => this.reserver.set(data)
        );
    }

    CancelBooking(reserveId: number): void {
        this.executeRequest<void>(
            this.apiDataService.Delete(`https://localhost:7196/api/Booking/${reserveId}`),
            () => {
                let dateObj = this.selectedDate ?? this.dateControl.value!;
                if (dateObj && this.roomId) {
                    this.GetReserves(this.roomId, dateObj);
                }
            },
            'Booking was canceled'
        );
    }

    CreateBooking(request: ICreatingRequest): void {
        this.executeRequest<void>(
            this.apiDataService.Post('https://localhost:7196/api/Booking/CreateBooking', request),
            () => {
                let dateObj = this.selectedDate ?? this.dateControl.value!;
                if (dateObj && this.roomId) {
                    this.GetReserves(this.roomId, dateObj);
                }
            },
            'Booking was created'
        );
    }

    onRoomChange(roomId: number): void {
        this.roomId = roomId;
        let dateObj = this.selectedDate ?? this.dateControl.value!;
        if (dateObj && this.roomId) {
            this.GetReserves(this.roomId, dateObj);
        }
    }

    onCreateBooking(): void {
        let dateObj = this.selectedDate ?? this.dateControl.value!;
        let date = `${dateObj.getFullYear()}-${(dateObj.getMonth() + 1)
            .toString().padStart(2, '0')}-${dateObj.getDate()
                .toString().padStart(2, '0')}`;


        const request: ICreatingRequest = {
            roomId: this.roomId,
            employeeId: this.employeeId,
            startTime: `${date}T${this.timeFrom}:00`,
            endTime: `${date}T${this.timeTo}:00`,
            participantsCount: this.participantsCount
        };

        this.CreateBooking(request);
    }

    private executeRequest<T>(observable: Observable<any>, onSuccess?: (data: T) => void, successMessage?: string) {
        observable.subscribe({
            next: (d) => this.handleApiResult<T>(d, onSuccess, successMessage),
            error: (err) => this.handleError(err)
        });
    }

    private handleApiResult<T> (result: IApiResultObject, onSuccess?: (data: T) => void, successMessage?: string): void {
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

        } else {
            this.snackBarModel.set({
                isError: true,
                message: result.message
            });
        }
    }

    private handleError(err: any): void {

        const message =
            err.error?.message ??
            err.message ??
            'Unknown error';

        this.snackBarModel.set({
            isError: true,
            message
        });
    }
}