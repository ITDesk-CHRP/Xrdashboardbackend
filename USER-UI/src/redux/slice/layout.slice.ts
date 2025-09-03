import {createSlice, PayloadAction} from "@reduxjs/toolkit";
import {RootState} from "../store";
import {useSelector} from "react-redux";

interface layoutSliceProps {
    appError: string | null;
    appSuccess: string | null;
    sidebar: boolean;
    authError?: {
        errorCode: number;
        errorMessage: string;
    };
    authMode: "sign-in" | "forgot-password"
}

const initialState: layoutSliceProps = {
    appError: "",
    appSuccess: "",
    sidebar: true,
    authMode: "sign-in"
};

const layoutSlice = createSlice({
    initialState,
    name: "layout",
    reducers: {
        setAppError: (state, action: PayloadAction<string | null>) => {
            state.appError = action.payload;
        },
        removeAppError: (state) => {
            state.appError = "";
        },
        setAppSuccess: (state, action: PayloadAction<string | null>) => {
            state.appSuccess = action.payload;
        },
        removeAppSuccess: (state) => {
            state.appSuccess = "";
        },
        toggleSideBar: (state, action: PayloadAction<boolean>) => {
            state.sidebar = action.payload;
        },
        setAuthError: (
            state,
            action: PayloadAction<{
                errorCode: number;
                errorMessage: string;
            }>
        ) => {
            state.authError = action.payload;
        },
        handleAuthMode: (state, action: PayloadAction<"sign-in" | "forgot-password">) => {
            state.authMode = action.payload;
        }
    },
});

export const layoutSliceReducer = layoutSlice.reducer;
export const {
    removeAppError,
    setAppError,
    removeAppSuccess,
    setAppSuccess,
    toggleSideBar,
    setAuthError,
    handleAuthMode,
} = layoutSlice.actions;
export const useLayoutSlice = () =>
    useSelector((state: RootState) => {
        return state.layout;
    });
