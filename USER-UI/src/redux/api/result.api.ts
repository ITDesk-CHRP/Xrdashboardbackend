import { createApi } from "@reduxjs/toolkit/query/react";
import { appServerRequest } from "../../utils";
import { IResultProps, IServerSuccessProps } from "../../interface";

const resultApi = createApi({
     reducerPath: "resultApi",
     baseQuery: appServerRequest,
     endpoints: ({ mutation }) => ({
          getEmployeeResult: mutation<
               IServerSuccessProps<IResultProps>,
               string
          >({
               query: () => {
                    const formData = new FormData();
                    formData.append(
                         "EmployeeUniqId",
                         "4a045cd3-3e53-4a13-994f-04dbe3a1fbea"
                    );
                    return {
                         url: "/Result/Detail",
                         method: "POST",
                         body: formData,
                    };
               },
          }),
     }),
});

export const {
     reducer: resultApiReducer,
     middleware: resultApiMiddleware,

     useGetEmployeeResultMutation,
} = resultApi;
