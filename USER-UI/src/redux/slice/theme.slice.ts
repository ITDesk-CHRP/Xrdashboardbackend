import { createSlice } from "@reduxjs/toolkit";
import { useSelector } from "react-redux";
import { RootState } from "../store.ts";

const getInitialTheme = () => {
    return localStorage.getItem("theme") === "dark";
};

export interface themeSliceProps {
    darkMode: boolean
}


const initialState: themeSliceProps = {
    darkMode: getInitialTheme()
}

const themeSlice = createSlice({
    name: "theme",
    initialState,
    reducers: {
        toggleTheme: (state) => {
            state.darkMode = !state.darkMode;
            localStorage.setItem("theme", state.darkMode ? "dark" : "light");
        }
    }
})
export const themeSliceReducer = themeSlice.reducer;
export const { toggleTheme } = themeSlice.actions;
export const useThemeSlice = () => useSelector((state: RootState) => {
    return state.theme
})