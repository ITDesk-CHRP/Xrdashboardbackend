import { BaseQueryFn, FetchArgs, fetchBaseQuery, FetchBaseQueryError, } from "@reduxjs/toolkit/query";
import { IServerErrorProps } from "../interface";
import { RootState } from "../redux/store";
import { toast } from "react-toastify";
import { removeAppSession } from "../redux/slice";
import { NavigateFunction } from "react-router-dom";

const companyDomain: string = import.meta.env.VITE_COMPANY_DOMAIN;
const workMode: string = import.meta.env.VITE_WORK_MODE;

let globalNavigate: NavigateFunction;
export const setGlobalNavigate = (navigate: NavigateFunction) => {
    globalNavigate = navigate;
};

export const extractServerError = (
    error: unknown,
): IServerErrorProps | null => {
    if (error && typeof error === "object" && "data" in error) {
        return error.data as IServerErrorProps;
    }
    return null;
};

export const appServerRequest: BaseQueryFn<
    string | FetchArgs,
    unknown,
    FetchBaseQueryError
> = async (args: string | FetchArgs, api, extraOptions) => {
    const baseQuery = fetchBaseQuery({
        baseUrl: import.meta.env.VITE_SERVER_URL,
        prepareHeaders(headers, { getState }) {
            const appState = getState() as RootState;
            const token: string | null = appState.app.appSession;

            if (token) {
                headers.set("session_id", `Bearer ${token}`);
            }

            headers.set("company_domain", companyDomain);
            headers.set("work_mode", workMode);

            return headers;
        },
    });

    const isFormData = args instanceof Object && "body" in args && args.body instanceof FormData;

    if (!isFormData && args instanceof Object && "body" in args) {
        args.headers = { ...args.headers, "Content-Type": "application/json" };
    }

    console.log("%c✅ API Request:", "color: green; font-weight: bold;", args);

    const result = await baseQuery(args, api, extraOptions);

    console.log("%c✅ API Response:", "color: green; font-weight: bold;", result);

    if (result.error) {
        const { status }: { status: number } = result.error as { status: number };

        console.log("%c❌ API Error:", "color: red; font-weight: bold;", result.error);

        if (status === 401 || status === 403) {
            toast.error("Session expired. Redirecting to login...");
            api.dispatch(removeAppSession());

            if (globalNavigate) {
                globalNavigate("/auth-error");
            }
        } else if (status >= 500) {
            toast.error("Server error. Please try again later.");
        }
    }

    return result;
};