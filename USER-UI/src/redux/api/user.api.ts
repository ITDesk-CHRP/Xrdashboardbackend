import { createApi } from "@reduxjs/toolkit/query/react";
import { appServerRequest } from "../../utils";
import { INewUserProps, IServerSuccessProps, IUserProps, userType, } from "../../interface";

const userApi = createApi({
    baseQuery: appServerRequest,
    reducerPath: "userApi",
    tagTypes: ["userApi", "fileUploadApi"],
    endpoints: ({ query, mutation }) => ({
        getAllUser: query<
            IServerSuccessProps<IUserProps[]>,
            {
                userType: userType;
                SortColumn?: string;
                SearchValue?: string;
                DepartmentId?: string;
                DesignationId?: string;
                SearchColumn?: string;
            }
        >({
            query: ({
                userType,
                SearchValue,
                DepartmentId,
                DesignationId,
            }) => {
                const searchColumn = [
                    {
                        matchColumn: "global",
                        matchMode: "all",
                        matchValue: SearchValue ?? "",
                    },
                ];
                return `/Employee/GetTable?pageSize=1000&pageNumber=1&SystemUserType=${userType}&DesignationId=${DesignationId ?? ""
                    }&DepartmentId=${DepartmentId ?? ""
                    }&SearchColumn=${JSON.stringify(searchColumn)}`;
            },
            providesTags: ["userApi", 'fileUploadApi'],
        }),
        createUser: mutation<IServerSuccessProps<string>, INewUserProps>({
            query: ({ ...payload }) => {
                return {
                    url: `/Employee/Create`,
                    method: "POST",
                    body: {
                        ...payload,
                    },
                };
            },
            invalidatesTags: ["userApi"],

        }),
        editEmployee: mutation<IServerSuccessProps<string>, Partial<IUserProps & {
            modifiedBy: string;
            sessionId: string
        }>>({
            query: ({ ...payload }) => {
                return {
                    url: `/Employee/Update`,
                    method: "PATCH",
                    body: {
                        ...payload,
                    },
                };
            },
            invalidatesTags: ["userApi"],
        }),
        getUserDetails: mutation<IServerSuccessProps<IUserProps>, string>({
            query: (EmployeeGuid) => {
                const formData = new FormData();
                formData.append("EmployeeGuid", EmployeeGuid);

                return {
                    url: "/Employee/editDetail",
                    method: "POST",
                    body: formData,
                };
            },
            invalidatesTags: ["userApi"],
        })
    }),
});

export const {
    reducer: userApiReducer,
    middleware: userApiMiddleware,

    useCreateUserMutation,
    useGetAllUserQuery,
    useLazyGetAllUserQuery,
    useEditEmployeeMutation,
    useGetUserDetailsMutation
} = userApi;
