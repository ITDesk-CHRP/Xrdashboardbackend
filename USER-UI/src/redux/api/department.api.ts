import { createApi } from "@reduxjs/toolkit/query/react";
import { appServerRequest } from "../../utils";
import {
    IDeleteDepartmentProps,
    IDepartmentProps,
    INewDepartmentProps,
    IServerSuccessProps,
    IUpdateDepartmentProps,
} from "../../interface";

const DepartmentApi = createApi({
    reducerPath: "departmentApi",
    tagTypes: ["departmentApi", 'fileUploadApi'],
    baseQuery: appServerRequest,
    endpoints: ({ query, mutation }) => ({
        getAllDepartment: query<
            IServerSuccessProps<IDepartmentProps[]>,
            { searchValue?: string }
        >({
            query: ({ searchValue }) =>
                `/Department/GetTable?PageNumber=1&PageSize=1000&SearchValue=${searchValue}`,
            providesTags: ["departmentApi", 'fileUploadApi'],
        }),
        createDepartment: mutation<
            IServerSuccessProps<string>,
            INewDepartmentProps
        >({
            query: ({ ...payload }) => {
                return {
                    url: `/Department/Create`,
                    method: "POST",
                    body: {
                        ...payload,
                    },
                };
            },
            invalidatesTags: ["departmentApi"],
        }),

        editDepartment: mutation<
            IServerSuccessProps<string>,
            Partial<IUpdateDepartmentProps>
        >({
            query: ({ ...payload }) => {
                return {
                    url: `/Department/Update`,
                    method: "PATCH",
                    body: {
                        ...payload,
                    },
                };
            },
            invalidatesTags: ["departmentApi"],
        }),

        deleteDepartment: mutation<
            IServerSuccessProps<string>,
            Partial<IDeleteDepartmentProps>
        >({
            query: ({ ...payload }) => {
                return {
                    url: `/Department/Delete`,
                    method: "DELETE",
                    body: {
                        ...payload,
                    },
                };
            },
            invalidatesTags: ["departmentApi"],
        }),
    }),
});

export const {
    reducer: departmentApiReducer,
    middleware: departmentApiMiddleware,
    useGetAllDepartmentQuery,
    useLazyGetAllDepartmentQuery,
    useCreateDepartmentMutation,
    useEditDepartmentMutation,
    useDeleteDepartmentMutation,
} = DepartmentApi;
