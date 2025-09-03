export interface ISignInProps {
    userLoginId: string;
    password: string;
    companyCode: string;
    locationCode: string;
    branchCode: string;
    nodeCode: string;
    financialYear: string;
    ipAddress: string;
    longitude: string;
    latitude: string;
    deviceInfo: string;
    locationInfo: string;
    accuracy: string;
}

export interface IDecodedTokenProps {
    CustomClaim: string;
    EmailId: string;
    employeeUniqId: string;
    LicenceId: string;
    LicenceSystemCode: string;
    SessionId: string;
    SystemUserType: string;
    TenantId: string;
    UserId: string;
    UserName: string;
    aud: string;
    exp: number;
    iat: number;
    iss: string;
    nameid: string;
    nbf: number;
    role: string;

}

export interface IUserProps {
    employeeId?: string;
    emailId: string;
    mobileNumber: string;
    employeeCode: string;
    employeeType: string;
    userLoginId: string;
    departmentUniqId: string;
    department: string;
    designation: string;
    designationUniqId: string;
    password: string;
    employeeUniqId: string;
    licenseGuid: string;
    licenseKey: string;
    systemUserType: string;
    createdBy: string;
    sessionId: string;
    state: string;
    city: string;
    preferredLanguage: string;
    aadharcard: string;
    firstName: string;
    lastName: string;
}

export interface INewUserProps {
    employeeId?: string;
    emailId: string;
    mobileNumber: string;
    firstName: string;
    lastName: string;
    employeeCode?: string;
    employeeType: string;
    userLoginId: string;
    departmentUniqId: string;
    designationUniqId: string;
    password: string;
    licenseGuid?: string;
    licenseKey?: string;
    systemUserType: string;
    createdBy: string;
    sessionId: string;
    state?: string;
    employeeUniqId?: string;
    city?: string;
    preferredLanguage: string;
    aadharcard: string;
}

export type userType = "EMPLOYEE" | "ADMIN" | "TRAINER";
