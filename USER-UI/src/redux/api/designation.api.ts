import { createApi } from "@reduxjs/toolkit/query/react";
import { appServerRequest } from "../../utils";
import {
    IDeleteDesignationProps,
    IDesignationProps,
    IServerSuccessProps,
    IUpdateDesignationProps,
} from "../../interface";

const designationApi = createApi({
    baseQuery: appServerRequest,
    reducerPath: "designationApi",
    tagTypes: ["designationApi", 'fileUploadApi'],
    endpoints: ({ query, mutation }) => ({
        getAllDesignations: query<
            IServerSuccessProps<IDesignationProps[]>,
            { SearchValue?: string }
        >({
            query: ({ SearchValue }) =>
                `/Designation/GetTable?PageNumber=1&PageSize=1000&SearchValue=${SearchValue}`,
            providesTags: ["designationApi", 'fileUploadApi'],
        }),
        createDesignation: mutation<
            IServerSuccessProps<string>,
            IDesignationProps
        >({
            query: ({ ...payload }) => ({
                url: `/Designation/Create`,
                method: "POST",
                body: {
                    ...payload,
                },
            }),
            invalidatesTags: ["designationApi"],
        }),
        editDesignation: mutation<
            IServerSuccessProps<string>,
            Partial<IUpdateDesignationProps>
        >({
            query: ({ ...payload }) => {
                return {
                    url: `/Designation/Update`,
                    method: "PATCH",
                    body: {
                        ...payload,
                    },
                };
            },
            invalidatesTags: ["designationApi"],
        }),
        deleteDesignation: mutation<
            IServerSuccessProps<string>,
            IDeleteDesignationProps
        >({
            query: ({ ...payload }) => {
                return {
                    url: `/Designation/Delete`,
                    method: "DELETE",
                    body: {
                        ...payload,
                    },
                };
            },
            invalidatesTags: ["designationApi"],
        }),
    }),
});

export const {
    reducer: designationApiReducer,
    middleware: designationApiMiddleware,
    useGetAllDesignationsQuery,
    useLazyGetAllDesignationsQuery,
    useCreateDesignationMutation,
    useEditDesignationMutation,
    useDeleteDesignationMutation,
} = designationApi;
