import {
  AppInput,
  AppLoader,
  AppModal,
  AppTable,
  PageTitle,
} from "../../../component";
import { ColumnDef } from "@tanstack/react-table";
import {
  handleStateModal,
  setAppError,
  setCity,
  setSearchValue,
  setState,
  useLocationSlice,
} from "../../../redux/slice";
import { useAppDispatch } from "../../../redux/store";
import {
  useGetAllStateQuery,
  useLazyGetAllCityQuery,
} from "../../../redux/api";
import { useEffect } from "react";
import { ICityProps, IStateProps } from "../../../interface";
import { extractServerError } from "../../../utils";

export const StatePage = () => {
  const { state, newStateModal, searchState, selectedState, cities } =
    useLocationSlice();
  const dispatch = useAppDispatch();
  const { data, isSuccess, isError, error, isLoading } = useGetAllStateQuery();
  const [
    GetCity,
    {
      isError: isCityError,
      error: cityError,
      data: cityData,
      isLoading: isCityLoading,
      isSuccess: isCitySuccess,
    },
  ] = useLazyGetAllCityQuery();

  useEffect(() => {
    if (selectedState) {
      (async () => {
        await GetCity({ StateName: selectedState.toUpperCase() });
      })();
    }
  }, [selectedState, GetCity]);

  console.log(cities);

  useEffect(() => {
    if (isCitySuccess) {
      dispatch(setCity(cityData?.data as ICityProps[]));
    }
  }, [isCitySuccess, dispatch, cityData]);

  useEffect(() => {
    if (isSuccess && data?.data) {
      dispatch(setState(data?.data as IStateProps[]));
    }
  }, [isSuccess, data, dispatch]);

  useEffect(() => {
    if (isError && error) {
      const errData = extractServerError(error);
      if (errData && !errData.IsSuccess) {
        dispatch(setAppError(errData.ResponseCode));
      }
    }
  }, [isError, error, dispatch]);

  useEffect(() => {
    if (isCityError && cityError) {
      const errData = extractServerError(cityError);
      if (errData && !errData.IsSuccess) {
        dispatch(setAppError(errData.ResponseCode));
      }
    }
  }, [isCityError, cityError, dispatch]);

  const columns: ColumnDef<IStateProps>[] = [
    {
      accessorKey: "stateName",
      header: "State",
      meta: { className: "font-semibold" },
    },
  ];

  return (
    <div>
      <PageTitle title="State" titleCentered />
      {!isLoading && isSuccess && (
        <div className="my-5">
          <AppTable
            search={{
              currentValue: searchState,
              searchAction: (searchValue) =>
                dispatch(setSearchValue(searchValue)),
            }}
            columns={columns as ColumnDef<unknown>[]}
            data={state || []}
          />
        </div>
      )}
      {isLoading && <AppLoader />}
      <AppModal
        isOpen={newStateModal}
        modalAction={() => null}
        modalSize="sm"
        btnTitle="Save"
        modalTitle="New State"
        onClose={() => dispatch(handleStateModal(false))}
      >
        <div>
          <AppInput placeholder="Enter State Name" label="State Name" />
        </div>
      </AppModal>
      {!isCityLoading ? (
        selectedState ? (
          cities && (
            <div>
              <AppTable
                columns={[
                  {
                    accessorKey: "cityName",
                  },
                ]}
                data={cities}
              />
            </div>
          )
        ) : (
          <div>
            <p>Select state to view cities</p>
          </div>
        )
      ) : (
        <AppLoader />
      )}
    </div>
  );
};
