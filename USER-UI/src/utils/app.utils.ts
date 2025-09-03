import {jwtDecode} from "jwt-decode";
import {IDecodedTokenProps} from "../interface";

export const getFinancialYear = () => {
    const now = new Date();
    const year = now.getFullYear();
    return now.getMonth() >= 3 ? `${year}-${year + 1}` : `${year - 1}-${year}`;
};

export const getDeviceInfo = () => {
    return `${navigator.platform} - ${navigator.userAgent}`;
};

export const decodeToken = (token: string): IDecodedTokenProps | null => {
    if (token) {

        return jwtDecode(token);
    } else {
        return null;
    }
};
