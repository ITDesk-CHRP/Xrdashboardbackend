import { createApi, fetchBaseQuery } from "@reduxjs/toolkit/query/react";
import { ICityProps, IServerSuccessProps, IStateProps } from "../../interface";


const locationApi = createApi({
    baseQuery: fetchBaseQuery({
        baseUrl: "https://vrdata.aijunction.in/api/v1"
    }),
    reducerPath: 'locationApi',
    endpoints: (({ query }) => ({
        GetAllState: query<IServerSuccessProps<IStateProps[]>, void>({
            query: () => '/State/Autocomplete'
        }),
        getAllCity: query<IServerSuccessProps<ICityProps[]>, { StateName: string }>({
            query: ({ StateName }) => `/City/Autocomplete?StateName=${StateName}`
        })
    }))

})

export const {
    reducer: locationApiReducer,
    middleware: locationApiMiddleware,
    useGetAllCityQuery, useGetAllStateQuery, useLazyGetAllCityQuery, useLazyGetAllStateQuery
} = locationApi