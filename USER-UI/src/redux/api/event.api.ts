import {createApi} from "@reduxjs/toolkit/query/react";
import {appServerRequest} from "../../utils";
import {IEventProps, IEventUpdateProps, INewEventProps, IServerSuccessProps,} from "../../interface";

const EventApi = createApi({
    baseQuery: appServerRequest,
    reducerPath: "eventApi",
    tagTypes: ["eventApi"],
    endpoints: (build) => ({
        CreateNewEvent: build.mutation<
            IServerSuccessProps<{ eventId: string }>,
            INewEventProps
        >({
            query: ({...payload}) => {
                return {
                    url: "/Event/Create",
                    method: "POST",
                    body: {
                        ...payload,
                    },
                };
            },
            invalidatesTags: ["eventApi"],
        }),
        getAllEvent: build.query<IServerSuccessProps<IEventProps[]>, void>({
            query: () => "/Event/Calander",
            providesTags: ["eventApi"],
        }),
        inviteEmployeeToEvent: build.mutation<
            IServerSuccessProps<{ eventTitle: string }>,
            {
                eventInvite: {
                    eventOnlineId: string;
                    employeeOnlineId: string;
                }[];
            }
        >({
            query: ({eventInvite}) => {
                return {
                    url: `/Event/Invite`,
                    method: "POST",
                    body: {
                        eventInvite,
                    },
                };
            },
            invalidatesTags: ["eventApi"],
        }),
        eventStartEnd: build.mutation<
            IServerSuccessProps<{ eventTitle: string }>,
            IEventUpdateProps
        >({
            query: ({
                        eventOnlineId,
                        eventStartDate,
                        eventEndDate,
                        trainerId,
                        createdBy,
                        sessionId,
                    }) => ({
                url: `/Event/StartEnd`,
                method: "POST",
                body: {
                    eventOnlineId,
                    eventStartDate,
                    eventEndDate,
                    trainerId,
                    createdBy,
                    sessionId,
                },
            }),
            invalidatesTags: ["eventApi"],
        }),
    }),
});
export const {
    reducer: eventApiReducer,
    middleware: eventApiMiddleware,
    useCreateNewEventMutation,
    useGetAllEventQuery,
    useLazyGetAllEventQuery,
    useInviteEmployeeToEventMutation,
    useEventStartEndMutation,
} = EventApi;
