import { combineReducers, configureStore } from "@reduxjs/toolkit";
import { setupListeners } from "@reduxjs/toolkit/query";
import { useDispatch } from "react-redux";
import { persistReducer, persistStore } from "redux-persist";
import storage from "redux-persist/lib/storage";

import {
    appSliceReducer,
    certificateSliceReducer,
    dashboardSliceReducer,
    departmentSliceReducer,
    designationSliceReducer,
    employeeSliceReducer,
    eventSliceReducer,
    languagesSliceReducer,
    layoutSliceReducer,
    locationSliceReducer,
    ProfileReducer,
    themeSliceReducer,
} from "./slice";
import {
    authApiMiddleware,
    authApiReducer,
    departmentApiMiddleware,
    departmentApiReducer,
    designationApiMiddleware,
    designationApiReducer,
    deviceApiMiddleware,
    deviceApiReducer,
    eventApiMiddleware,
    eventApiReducer,
    fileUploadApiMiddleware,
    fileUploadApiReducer,
    locationApiMiddleware,
    locationApiReducer,
    resultApiMiddleware,
    resultApiReducer,
    userApiMiddleware,
    userApiReducer,
} from "./api";

const companyDomain: string = import.meta.env.VITE_COMPANY_DOMAIN;

const appPersistConfig = {
    key: "applicationMemory",
    storage,
    keyPrefix: `${companyDomain}-`,
};
const dashboardPersistConfig = {
    key: "appData",
    storage,
    keyPrefix: `${companyDomain}-`,
};

const appReducer = persistReducer(appPersistConfig, appSliceReducer);
const dashboardReducer = persistReducer(
    dashboardPersistConfig,
    dashboardSliceReducer,
);

export const store = configureStore({
    reducer: combineReducers({
        theme: themeSliceReducer,
        app: appReducer,
        layout: layoutSliceReducer,
        department: departmentSliceReducer,
        designation: designationSliceReducer,
        employee: employeeSliceReducer,
        dashboard: dashboardReducer,
        event: eventSliceReducer,
        location: locationSliceReducer,
        languages: languagesSliceReducer,
        certificate: certificateSliceReducer,
        profile: ProfileReducer,

        authApi: authApiReducer,
        deviceApi: deviceApiReducer,
        departmentApi: departmentApiReducer,
        designationApi: designationApiReducer,
        userApi: userApiReducer,
        eventApi: eventApiReducer,
        fileUploadApi: fileUploadApiReducer,
        locationApi: locationApiReducer,
        resultApi: resultApiReducer
    }),
    middleware: (getDefaultMiddleware) =>
        getDefaultMiddleware({ serializableCheck: false }).concat([
            deviceApiMiddleware,
            authApiMiddleware,
            departmentApiMiddleware,
            designationApiMiddleware,
            userApiMiddleware,
            eventApiMiddleware,
            fileUploadApiMiddleware,
            locationApiMiddleware,
            resultApiMiddleware
        ]),
});

export type RootState = ReturnType<typeof store.getState>;
export type AppDispatch = typeof store.dispatch;
export const useAppDispatch = useDispatch.withTypes<AppDispatch>();
export const persistor = persistStore(store);

setupListeners(store.dispatch);
