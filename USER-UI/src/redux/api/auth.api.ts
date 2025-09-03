import { createApi } from "@reduxjs/toolkit/query/react";
import { IServerSuccessProps, ISignInProps, } from "../../interface";
import { appServerRequest } from "../../utils";

const AuthApi = createApi({
    baseQuery: appServerRequest,
    reducerPath: "authApi",
    tagTypes: ["authApi"],

    endpoints: ({ mutation, }) => ({
        SignIn: mutation<IServerSuccessProps<string>, ISignInProps>({
            query: (data) => ({
                url: "/Identity/User/Login",
                method: "POST",
                body: data,
            }),
            invalidatesTags: ["authApi"],
        }),

    }),
});

export const {
    reducer: authApiReducer,
    middleware: authApiMiddleware,
    useSignInMutation,
} = AuthApi;
