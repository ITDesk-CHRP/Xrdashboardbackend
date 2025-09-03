export interface IResultProps {
    employeeUniqId: string
    moduleUniqId: string
    passFailStatus: "Pass" | "Fail" | "NOT_ATTENDED"
    resultDetailLog: ResultData
    score: number
}

interface ResultActivity {
    type: string;
    interactionType: string;
    assetUsed: string;
    date: string;
}

interface ResultDetailLog {
    orgName: string;
    totalModule: number;
    employeeName: string;
    employeeId: string;
    resultActivity: ResultActivity[];
}

interface ResultData {
    complete: boolean;
    employeeId: string;
    employeeName: string;
    guided: string;
    lang: string;
    moduleName: string;
    orgName: string;
    result: string;
    resultActivity: ResultActivity[];
    retake: number;
    totalModule: number;
    score: number;
    resultDetailLog: ResultDetailLog;
}