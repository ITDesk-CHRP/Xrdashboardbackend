import {createSlice} from "@reduxjs/toolkit";
import {languagesData} from "../../data/location";
import {useSelector} from "react-redux";
import {RootState} from "../store";

export interface ILangaugeSliceProps {
    languages: {
        languageName: string;
    }[];
}

const initialState: ILangaugeSliceProps = {
    languages: languagesData,
};

const LanguageSlice = createSlice({
    name: "language",
    initialState,
    reducers: {},
});

export const languagesSliceReducer = LanguageSlice.reducer;
export const useLanguageSlice = () =>
    useSelector((state: RootState) => {
        return state.languages;
    });
