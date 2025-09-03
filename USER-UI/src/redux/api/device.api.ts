import {createApi, fetchBaseQuery} from "@reduxjs/toolkit/query/react";
import {IDeviceConfigProps} from "../../interface";

const DeviceApi = createApi({
    baseQuery: fetchBaseQuery({
        baseUrl: "https://ipinfo.io",
    }),
    reducerPath: "deviceApi",
    endpoints: ({query}) => ({
        getDeviceInfo: query<IDeviceConfigProps, void>({
            query: () => "/json",
        }),
    }),
});

export const {
    reducer: deviceApiReducer,
    middleware: deviceApiMiddleware,
    useGetDeviceInfoQuery,
    useLazyGetDeviceInfoQuery,
} = DeviceApi;
