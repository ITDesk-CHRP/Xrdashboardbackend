export interface IServerErrorProps {
    IsSuccess: boolean;
    ResponseCode: string;
    ResponseDetails: [
        {
            Code: string;
            Message: string;
            message: string;
        }
    ];
    responseDetails: [
        {
            Code: string;
            Message: string;
            message: string;
        }
    ];
    ResponseMessages: string | string[];
    ResponseSeverity: string;
    Status: string;
}

export interface IServerPaginationProps {
    pageNumber: number;
    pageSize: number;
    totalPages: number;
    totalRecords: number;
}

export interface IServerSuccessProps<T> {
    data: T | T[];
    isSuccess: boolean;
    pagination: IServerPaginationProps | null;
    responseCode: string;
    responseDetails: unknown | null;
    responseMessages: string;
    responseSeverity: null;
    status: string | null;
}
