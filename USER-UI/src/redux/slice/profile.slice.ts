import { createSlice, PayloadAction } from "@reduxjs/toolkit";
import { useSelector } from "react-redux";
import { RootState } from "../store";

export interface ProfileSliceProps {
    editMode: boolean
    resetMode: boolean
}

const initialState: ProfileSliceProps = {
    editMode: false,
    resetMode: false
}

const ProfileSlice = createSlice({
    initialState,
    name: "profile",
    reducers: {
        handleEditMode: (state, action: PayloadAction<boolean>) => {
            state.editMode = action.payload
        }, handleResetMode: (state, action: PayloadAction<boolean>) => {
            state.resetMode = action.payload
        }
    }
})

export const { handleEditMode, handleResetMode } = ProfileSlice.actions
export const ProfileReducer = ProfileSlice.reducer

export const useProfileSlice = () => useSelector((state: RootState) => {
    return state.profile
})