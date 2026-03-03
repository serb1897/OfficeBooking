export interface IOffice {
    id: number,
    name: string,
    address: string
}

export interface IEmployee {
    id: number,
    name: string,
    position: string
}

export interface IRoom {
    id: number,
    name: string,
    capacity: number,
    officeId: number
}

export interface IReserve {
    id: number,
    roomId: number,
    roomName: string,
    employeeId: number,
    employeeName: string,
    startTime: Date,
    endTime: Date,
}

export interface ICreatingRequest {
    roomId: number,
    employeeId: number,
    startTime: string;
    endTime: string;
    participantsCount: number
}