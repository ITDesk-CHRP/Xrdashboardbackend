import {createSlice, PayloadAction} from "@reduxjs/toolkit";
import {RootState} from "../store";
import {IDeviceConfigProps} from "../../interface";
import {useSelector} from "react-redux";

interface appSliceProps {
    appSession: string | null;
    deviceConfigs: IDeviceConfigProps | null;
}

const initialState: appSliceProps = {
    appSession: null,
    deviceConfigs: null,
};

const appSlice = createSlice({
    initialState,
    name: "app",
    reducers: {
        setAppSession: (
            state,
            action: PayloadAction<{
                token: string;
                deviceInfo: IDeviceConfigProps;
            }>,
        ) => {
            state.appSession = action.payload.token;
            state.deviceConfigs = action.payload.deviceInfo;
        },
        removeAppSession: (state) => {
            state.appSession = null;
            state.deviceConfigs = null;
        },
        setDeviceConfigs: (
            state,
            action: PayloadAction<IDeviceConfigProps>,
        ) => {
            state.deviceConfigs = action.payload;
        },
    },
});

export const appSliceReducer = appSlice.reducer;
export const {setAppSession, removeAppSession, setDeviceConfigs} =
    appSlice.actions;
export const useAppSlice = () =>
    useSelector((state: RootState) => {
        return state.app;
    });
