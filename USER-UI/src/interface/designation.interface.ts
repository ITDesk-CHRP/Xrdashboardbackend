export interface IDesignationProps {
    designationUniqId?: string;
    designationName: string;
    createdBy: string;
    sessionId: string;
}

export interface INewDesignationProps {
    designationUniqId: string;
    designationName: string;
    createdBy: string;
    sessionId: string;
}

export interface IUpdateDesignationProps {
    designationUniqId: string;
    designationName: string;
    masterDesignationId: string;
    modifiedBy: string;
    sessionId: string;
    isActive: 0 | 1;
}

export interface IDeleteDesignationProps {
    designationUniqId: string;
    deletedBy: string;
    sessionId: string;
}
