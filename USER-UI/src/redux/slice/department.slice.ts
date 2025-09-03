import { createSlice, PayloadAction } from "@reduxjs/toolkit";
import { IDepartmentProps } from "../../interface";
import { RootState } from "../store";
import { useSelector } from "react-redux";

export interface departmentSliceProps {
    departments: IDepartmentProps[] | null;
    newDepartmentModal: boolean;
    input: {
        departmentUniqId?: string;
        departmentName: string;
    };
    searchValue: string;
    fileUploadModal: boolean;
    selectExcelFile: File | null;
}

const initialState: departmentSliceProps = {
    departments: null,
    newDepartmentModal: false,
    input: {
        departmentUniqId: "",
        departmentName: "",
    },
    searchValue: "",
    fileUploadModal: false,
    selectExcelFile: null
};

const departmentSlice = createSlice({
    initialState,
    name: "department",
    reducers: {
        setDepartmentSearch: (state, action: PayloadAction<string>) => {
            state.searchValue = action.payload;
        },
        setDepartment: (
            state,
            action: PayloadAction<IDepartmentProps[] | null>
        ) => {
            state.departments = action.payload;
        },
        handleNewDepartmentModal: (state, action: PayloadAction<boolean>) => {
            state.newDepartmentModal = action.payload;
        },
        setDepartmentInputs: (
            state,
            action: PayloadAction<{
                departmentName: string;
                departmentUniqId?: string;
            }>
        ) => {
            state.input = action.payload;
        },
        handleDprtFileUploadModal: (state, action: PayloadAction<boolean>) => {
            state.fileUploadModal = action.payload;
        },
        setDprtExcelFile: (state, action: PayloadAction<File | null>) => {
            state.selectExcelFile = action.payload;
        },
    },
});

export const departmentSliceReducer = departmentSlice.reducer;
export const {
    setDepartment,
    handleNewDepartmentModal,
    setDepartmentInputs,
    setDepartmentSearch,
    handleDprtFileUploadModal,
    setDprtExcelFile
} = departmentSlice.actions;
export const useDepartmentSlice = () =>
    useSelector((state: RootState) => {
        return state.department;
    });
