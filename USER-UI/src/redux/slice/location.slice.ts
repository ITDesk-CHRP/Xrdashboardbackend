import { createSlice, PayloadAction } from "@reduxjs/toolkit";
import { useSelector } from "react-redux";
import { RootState } from "../store";
import { ICityProps, IStateProps } from "../../interface";

export interface ILocationSliceProps {
    state: IStateProps[] | null,
    originalState: IStateProps[] | null;
    newStateModal: boolean;
    newCityModal: boolean;
    searchState: string;
    selectedState: string | null;
    cities: ICityProps[] | null
}

const initialState: ILocationSliceProps = {
    state: null,
    newCityModal: false,
    newStateModal: false,
    searchState: "",
    originalState: null,
    selectedState: null,
    cities: null
};

const LocationSlice = createSlice({
    initialState,
    name: "location",
    reducers: {
        handleStateModal: (state, action: PayloadAction<boolean>) => {
            state.newStateModal = action.payload;
        },
        handleCityModal: (state, action: PayloadAction<boolean>) => {
            state.newCityModal = action.payload;
        },
        setState: (state, action: PayloadAction<IStateProps[]>) => {
            state.state = action.payload;
            state.originalState = action.payload;
        },
        setSearchValue: (state, action: PayloadAction<string>) => {
            state.searchState = action.payload;
            if (state.originalState) {
                state.state = state.originalState.filter((prop: IStateProps) =>
                    prop.stateName.toLowerCase().includes(state.searchState.toLowerCase())
                );
            }
        },
        setSelectedState: (state, action: PayloadAction<string>) => {
            state.selectedState = action.payload
        },
        setCity: (state, action: PayloadAction<ICityProps[]>) => {
            state.cities = action.payload
        }
    },
});

export const locationSliceReducer = LocationSlice.reducer;
export const { handleCityModal, handleStateModal, setState, setSearchValue, setSelectedState, setCity } = LocationSlice.actions;
export const useLocationSlice = () =>
    useSelector((state: RootState) => {
        return state.location;
    });
