import { createSlice, PayloadAction } from "@reduxjs/toolkit";
import { INewUserProps, IResultProps, IUserProps } from "../../interface";
import { RootState } from "../store";
import { useSelector } from "react-redux";

interface CertificateProps {
	employeeName: string;
	date: string;
	employeeId: string;
	moduleName: string;
	markFrom: string;
	obtained: string;
	department: string;
}

export interface employeeSliceProps {
	employee: IUserProps[] | null;
	newEmployeeModel: boolean;
	employeeInputs: INewUserProps;
	searchValue: string;
	fileUploadModal: boolean;
	selectExcelFile: File | null;
	assignModal: boolean;
	certificateAssignTo: CertificateProps | null;
	employeeResult: IResultProps | null
	mainLoader: boolean
}

export const employeeInitial: INewUserProps = {
	createdBy: "",
	departmentUniqId: "Other",
	designationUniqId: "Other",
	emailId: "",
	employeeType: "",
	licenseGuid: "",
	state: "",
	city: "",
	preferredLanguage: "",
	licenseKey: "",
	aadharcard: "",
	mobileNumber: "",
	password: "",
	sessionId: "",
	systemUserType: "",
	userLoginId: "",
	firstName: "",
	lastName: "",
	employeeId: "",

};

const initialState: employeeSliceProps = {
	employee: null,
	newEmployeeModel: false,
	employeeInputs: employeeInitial,
	searchValue: "",
	fileUploadModal: false,
	selectExcelFile: null,
	assignModal: false,
	certificateAssignTo: null,
	employeeResult: null,
	mainLoader: false
}

const employeeSlice = createSlice({
	initialState,
	name: "employee",
	reducers: {
		toggleMainLoader: (state, action: PayloadAction<boolean>) => {
			state.mainLoader = action.payload
		},
		setEmployee: (state, action: PayloadAction<IUserProps[] | null>) => {
			state.employee = action.payload;
		},
		handleNewEmployeeModal: (state, action: PayloadAction<boolean>) => {
			state.newEmployeeModel = action.payload;
		},
		setEmployeeInputs: (state, action: PayloadAction<INewUserProps>) => {
			state.employeeInputs = action.payload;
		},
		setEmployeeSearchValue: (state, action: PayloadAction<string>) => {
			state.searchValue = action.payload;
		},
		handleFileUploadModal: (state, action: PayloadAction<boolean>) => {
			state.fileUploadModal = action.payload;
		},
		setExcelFile: (state, action: PayloadAction<File | null>) => {
			state.selectExcelFile = action.payload;
		},
		handleCertAssignModal: (state, action: PayloadAction<boolean>) => {
			state.assignModal = action.payload
		},
		setAssignCertificate: (state, action: PayloadAction<CertificateProps>) => {
			state.certificateAssignTo = action.payload
		},
		setEmployeeResult: (state, action: PayloadAction<IResultProps | null>) => {
			state.employeeResult = action.payload
		}
	},
});

export const employeeSliceReducer = employeeSlice.reducer;
export const {
	setEmployee,
	handleNewEmployeeModal,
	setEmployeeInputs,
	setEmployeeSearchValue,
	handleFileUploadModal,
	setExcelFile,
	handleCertAssignModal,
	setAssignCertificate,
	setEmployeeResult,
	toggleMainLoader
} = employeeSlice.actions;
export const useEmployeeSlice = () =>
	useSelector((state: RootState) => {
		return state.employee;
	});
