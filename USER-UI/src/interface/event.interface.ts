export interface IEventProps {
    description: string;
    endDate: string;
    eventId: string;
    eventTitle: string;
    starteDate: string;
    totalParticipates: number;
}

export interface INewEventProps {
    eventTitle: string;
    eventDescription: string;
    eventStartDate: string;
    eventEndDate: string;
    eventLocation: string;
    designationId: string;
    departmentId: string;
    isOnlineMeeting: boolean;
    createdBy: string;
    sessionId: string;
}

export interface IEventUpdateProps {
    eventOnlineId: string;
    eventStartDate: string;
    eventEndDate: string;
    trainerId: string;
    createdBy: string;
    sessionId: string;
}
