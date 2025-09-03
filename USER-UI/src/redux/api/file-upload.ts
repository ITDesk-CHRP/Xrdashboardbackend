import { createApi, fetchBaseQuery } from "@reduxjs/toolkit/query/react";
import { IServerSuccessProps } from "../../interface";
import { RootState } from "../store.ts";

const companyDomain: string = import.meta.env.VITE_COMPANY_DOMAIN;
const workMode: string = import.meta.env.VITE_WORK_MODE;

const fileUploadApi = createApi({
    reducerPath: "fileUploadApi",
    tagTypes: ["fileUploadApi"],
    baseQuery: fetchBaseQuery({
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
    }),
    endpoints: ({ mutation }) => ({
        uploadUserExcel: mutation<IServerSuccessProps<string>, File>({
            query: (file: File) => {
                const formData = new FormData();
                formData.append("file", file);

                return {
                    url: `/Employee/Upload`,
                    method: "POST",
                    body: formData,
                };
            },
        }),
        uploadDepartmentExcel: mutation<IServerSuccessProps<string>, File>({
            query: (file: File) => {
                const formData = new FormData();
                formData.append("file", file);

                return {
                    url: `/Department/Upload`,
                    method: "POST",
                    body: formData,
                };
            },
        }),
        uploadDesignationExcel: mutation<IServerSuccessProps<string>, File>({
            query: (file: File) => {
                const formData = new FormData();
                formData.append("file", file);

                return {
                    url: `/Designation/Upload`,
                    method: "POST",
                    body: formData,
                };
            },
        }),
    }),
});

export const {
    reducer: fileUploadApiReducer,
    middleware: fileUploadApiMiddleware,
    useUploadUserExcelMutation,
    useUploadDepartmentExcelMutation,
    useUploadDesignationExcelMutation
} = fileUploadApi;
