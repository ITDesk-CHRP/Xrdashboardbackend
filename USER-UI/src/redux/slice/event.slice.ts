import {createSlice, PayloadAction} from "@reduxjs/toolkit";
import {useSelector} from "react-redux";
import {RootState} from "../store";
import {IEventProps, INewEventProps, IUserProps,} from "../../interface";
import moment from "moment";
import {toast} from "react-toastify";

export type viewMode = "calendar" | "list"
export type eventTypes = "all" | "ongoing" | "upcoming" | "cancelled" | "completed"
export type listType = "month" | "week" | "today"

export const ViewModeOptions: viewMode[] = ['calendar', 'list']
export const eventType: eventTypes[] = ["all", 'ongoing', 'upcoming', 'cancelled', 'completed',]
export const listType: listType[] = ['month', 'week', 'today']

export interface eventSliceProps {
	events: IEventProps[] | null;
	filteredEvents: IEventProps[] | null;
	detailsModel: boolean;
	activeTab: number;
	newEventModal: boolean;
	eventInputs: INewEventProps;
	eventDetails: IEventProps | null;
	viewMode: viewMode
	filter: filterOptions
	selectedModule: {
		name: string
	}[]
	invitation: {
		employeeData: IUserProps[];
		selectedEmployees: IUserProps[];
	};
}

interface filterOptions {
	selectedType: eventTypes,
	listType: listType
	selectedDate: Date
}

const initialState: eventSliceProps = {
	events: null,
	filteredEvents: [],
	detailsModel: false,
	activeTab: 0,
	newEventModal: false,
	eventInputs: {} as INewEventProps,
	eventDetails: null,
	viewMode: "calendar",
	filter: {
		selectedType: "all",
		listType: "month",
		selectedDate: new Date(),
	},
	selectedModule: [],
	invitation: {
		employeeData: [],
		selectedEmployees: [],
	},
};

const filterEventsByDate = (events: IEventProps[], selectedType: eventTypes, listType: listType, selectedDate: Date) => {
	const currentDate = moment(selectedDate);
	
	return events.filter((event) => {
		const startDate = moment(event.starteDate);
		const endDate = moment(event.endDate);
		
		const typeFilter = (() => {
			switch (selectedType) {
				case "ongoing":
					return currentDate.isBetween(startDate, endDate, "day", "[]");
				case "upcoming":
					return startDate.isAfter(currentDate);
				case "completed":
					return endDate.isBefore(currentDate);
				case "cancelled":
					return event.eventTitle.toLowerCase().includes("cancel");
				default:
					return true;
			}
		})();
		
		const listFilter = (() => {
			switch (listType) {
				case "month":
					return startDate.isAfter(currentDate.clone().subtract(30, 'days')) &&
						startDate.isSameOrBefore(currentDate);
				case "week":
					return startDate.isAfter(currentDate.clone().subtract(7, 'days')) &&
						startDate.isSameOrBefore(currentDate);
				case "today":
					return startDate.isSame(currentDate, 'day');
				default:
					return true;
			}
		})();
		
		const dateFilter = startDate.isSame(currentDate, 'day');
		
		return typeFilter && listFilter && dateFilter;
	});
};

const EventSlice = createSlice({
	initialState,
	name: "event",
	reducers: {
		handleNewEventModal: (state, action: PayloadAction<boolean>) => {
			state.newEventModal = action.payload;
		},
		setEvents: (state, action: PayloadAction<IEventProps[] | null>) => {
			state.events = action.payload;
			state.filteredEvents = action.payload;
		},
		handleDetailsModal: (state, action: PayloadAction<boolean>) => {
			state.detailsModel = action.payload;
		},
		setCurrentTab: (state, action: PayloadAction<number>) => {
			state.activeTab = action.payload;
		},
		setEventInput: (state, action: PayloadAction<INewEventProps>) => {
			state.eventInputs = action.payload;
		},
		setEventDetails: (
			state,
			action: PayloadAction<IEventProps | null>
		) => {
			state.eventDetails = action.payload;
		},
		handleViewMode: (state, action: PayloadAction<viewMode>) => {
			state.viewMode = action.payload;
		},
		handleEventFilter: (state, action: PayloadAction<filterOptions>) => {
			state.filter = action.payload;
			if (state.events) {
				state.filteredEvents = filterEventsByDate(
					state.events,
					state.filter.selectedType,
					state.filter.listType,
					state.filter.selectedDate
				);
			} else {
				state.filteredEvents = state.events;
			}
		},
		handleSelectedModule: (state, action: PayloadAction<{ name: string }>) => {
			const isAlreadySelected = state.selectedModule.some(
				(module) => module.name === action.payload.name
			);
			
			if (isAlreadySelected) {
				toast.error("Module already selected");
			} else {
				state.selectedModule.push(action.payload);
			}
		},
		RemoveSelectedModule: (state, action: PayloadAction<{ name: string }>) => {
			state.selectedModule = state.selectedModule.filter(
				(module) => module.name !== action.payload.name
			);
		},
		setInvitedEmployees: (state, action: PayloadAction<IUserProps[]>) => {
			state.invitation.employeeData = action.payload;
		},
		setSelectedEmployees: (
			state,
			action: PayloadAction<IUserProps[]>
		) => {
			const newSelected = action.payload;

// Only update if there's a change
			if (
				JSON.stringify(state.invitation.selectedEmployees) !==
				JSON.stringify(newSelected)
			) {
				state.invitation.selectedEmployees = newSelected;
			}
		},
	},
});

export const eventSliceReducer = EventSlice.reducer;
export const {
	setEvents,
	handleDetailsModal,
	setCurrentTab,
	handleNewEventModal,
	setEventInput,
	setEventDetails,
	handleViewMode,
	handleEventFilter,
	handleSelectedModule,
	RemoveSelectedModule,
	setSelectedEmployees,
	setInvitedEmployees
} = EventSlice.actions;
export const useEventSlice = () =>
	useSelector((state: RootState) => {
		return state.event;
	});
