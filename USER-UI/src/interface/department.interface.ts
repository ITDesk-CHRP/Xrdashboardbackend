export interface IDepartmentProps {
    departmentUniqId: string;
    departmentName: string;
    isActive: string;
    masterDepartmentId: null;
    masterDepartmentName: null;
}

export interface INewDepartmentProps {
    departmentUniqId?: string;
    departmentName: string;
    createdBy: string;
    sessionId: string;
}

export interface IUpdateDepartmentProps {
    departmentUniqId: string;
    departmentName: string;
    masterDepartmentId: string;
    modifiedBy: string;
    sessionId: string;
    isActive: 0 | 1;
}

export interface IDeleteDepartmentProps {
    departmentUniqId: string;
    deletedBy: string;
    sessionId: string;
}