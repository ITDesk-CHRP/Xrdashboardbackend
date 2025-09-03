import {createSlice, PayloadAction} from "@reduxjs/toolkit";
import {useSelector} from "react-redux";
import {RootState} from "../store";
import {IconType} from "react-icons";
import {toast} from "react-toastify";

type ValuePiece = Date | null;

export type Value = ValuePiece | [ValuePiece, ValuePiece];

export interface dashboardSliceProps {
	filterModal: boolean;
	filterOptions: {
		dates: {
			from: Value;
			to: Value;
		};
		module: { name: string }[];
		designation?: { name: string, id: string };
		department?: { name: string, id: string };
		
	};
	overviewCardContent: {
		cardColor: string;
		title: string;
		value: number;
		Icon: IconType;
		path: string;
	}[];
}

const initialState: dashboardSliceProps = {
	filterModal: false,
	filterOptions: {
		dates: {
			from: new Date(Date.now() - 30 * 24 * 60 * 60 * 1000),
			to: new Date(),
		},
		module: [],
		designation: {
			id: "all",
			name: "all"
		},
		department: {
			id: "all",
			name: "all"
		},
	},
	overviewCardContent: [],
};

const dashboardSlice = createSlice({
	name: "dashboard",
	initialState,
	reducers: {
		setOverviewCard: (
			state,
			action: PayloadAction<
				{
					cardColor: string;
					title: string;
					value: number;
					Icon: IconType;
					path: string;
				}[]
			>,
		) => {
			state.overviewCardContent = action.payload;
		},
		handleDashboardFilterModal: (
			state,
			action: PayloadAction<boolean>,
		) => {
			state.filterModal = action.payload;
		},
		handleDepartmentFilter: (state, action: PayloadAction<{ name: string; id: string }>) => {
			state.filterOptions.department = action.payload;
		},
		handleDesignationFilter: (state, action: PayloadAction<{ name: string; id: string }>) => {
			state.filterOptions.designation = action.payload;
		},
		handleDateFilter: (
			state,
			action: PayloadAction<{
				from: Value;
				to: Value;
			}>,
		) => {
			state.filterOptions.dates = {
				from: action.payload.from
					? new Date(action.payload.from.toString())
					: null,
				to: action.payload.to
					? new Date(action.payload.to.toString())
					: null,
			};
		},
		handleModuleFilter: (state, action: PayloadAction<string>) => {
			if (!Array.isArray(state.filterOptions.module)) {
				state.filterOptions.module = [];
			}
			
			const moduleName = action.payload;
			
			if (!state.filterOptions.module.some((m) => m.name === moduleName)) {
				state.filterOptions.module.push({name: moduleName});
			} else {
				toast.error("Module already selected");
			}
		},
		removeModuleFilter: (state, action: PayloadAction<string>) => {
			state.filterOptions.module = state.filterOptions.module.filter(
				(module) => module.name !== action.payload
			);
		},
		
		normalizeContent: (state) => {
			state.filterModal = false;
			state.filterOptions = {
				dates: {
					from: new Date(),
					to: new Date(),
				},
				module: [],
			};
			state.overviewCardContent = [];
		},
	},
});

export const dashboardSliceReducer = dashboardSlice.reducer;
export const {
	handleDashboardFilterModal,
	handleDateFilter,
	handleModuleFilter,
	setOverviewCard,
	normalizeContent,
	removeModuleFilter,
	handleDesignationFilter,
	handleDepartmentFilter,
} = dashboardSlice.actions;

export const useDashboardSlice = () =>
	useSelector((state: RootState) => state.dashboard);
