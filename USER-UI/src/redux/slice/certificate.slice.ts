import {createSlice, PayloadAction} from "@reduxjs/toolkit";
import {RootState} from "../store.ts";
import {useSelector} from "react-redux";
import {IUserProps} from "../../interface";

export interface certificateSliceProps {
    previewModal: boolean
    certificateAssignModal: boolean
    certificateId: string | null
    selectedEmployees: IUserProps | null
    assignModal: boolean
}

const initialState: certificateSliceProps = {
    previewModal: false,
    certificateAssignModal: false,
    certificateId: null,
    selectedEmployees: null,
    assignModal: false
}

const certificateSlice = createSlice({
    initialState,
    name: "certificate",
    reducers: {
        handlePreviewModal: (state, action: PayloadAction<boolean>) => {
            state.previewModal = action.payload
        },
        handleCertificateAssignModal: (state, action: PayloadAction<boolean>) => {
            state.certificateAssignModal = action.payload
        },
        handleAssignModal: (state, action: PayloadAction<boolean>) => {
            state.assignModal = action.payload
        },
        setCertificateId: (state, action: PayloadAction<string | null>) => {
            state.certificateId = action.payload
        },
        setAssignSelected: (state, action: PayloadAction<IUserProps | null>) => {
            state.selectedEmployees = action.payload
        }
    }
})

export const certificateSliceReducer = certificateSlice.reducer;
export const useCertificateSlice = () => useSelector((state: RootState) => {
    return state.certificate
})
export const {
    handlePreviewModal,
    handleCertificateAssignModal,
    setCertificateId,
    setAssignSelected,
    handleAssignModal,
} = certificateSlice.actions;