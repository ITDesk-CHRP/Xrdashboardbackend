import { createSlice, PayloadAction } from "@reduxjs/toolkit";
import { RootState } from "../store";
import { IDesignationProps, INewDesignationProps } from "../../interface";
import { useSelector } from "react-redux";

export interface designationSliceProps {
    designation: IDesignationProps[] | null;
    designationInputs: INewDesignationProps;
    newDesignationModal: boolean;
    designationSearchInput: string;
    fileUploadModal: boolean;
    selectExcelFile: File | null;
}

export const designationInitialInputs = {
    createdBy: "",
    designationUniqId: "",
    designationName: "",
    sessionId: "",
};

const initialState: designationSliceProps = {
    designation: null,
    designationInputs: designationInitialInputs,
    newDesignationModal: false,
    designationSearchInput: "",
    fileUploadModal: false,
    selectExcelFile: null
};

const designationSlice = createSlice({
    initialState,
    name: "designation",
    reducers: {
        setDesignationSearchInput: (state, action: PayloadAction<string>) => {
            state.designationSearchInput = action.payload;
        },
        setDesignation: (
            state,
            action: PayloadAction<IDesignationProps[] | null>
        ) => {
            state.designation = action.payload;
        },
        setDesignationInput: (
            state,
            action: PayloadAction<INewDesignationProps>
        ) => {
            state.designationInputs = action.payload;
        },
        handleNewDesignationModal: (
            state,
            action: PayloadAction<boolean>
        ) => {
            state.newDesignationModal = action.payload;
        },
        handleDsgnFileUploadModal: (state, action: PayloadAction<boolean>) => {
            state.fileUploadModal = action.payload;
        },
        setDsgnExcelFile: (state, action: PayloadAction<File | null>) => {
            state.selectExcelFile = action.payload;
        },
    },
});

export const designationSliceReducer = designationSlice.reducer;
export const {
    setDesignation,
    setDesignationInput,
    handleNewDesignationModal,
    setDesignationSearchInput,
    handleDsgnFileUploadModal, setDsgnExcelFile
} = designationSlice.actions;
export const useDesignationSlice = () =>
    useSelector((state: RootState) => {
        return state.designation;
    });
