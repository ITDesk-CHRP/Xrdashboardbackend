import { Formik } from "formik";
import { AppModal } from "../../modal";
import {
  handleDashboardFilterModal,
  handleDepartmentFilter,
  handleDesignationFilter,
  handleModuleFilter,
  removeModuleFilter,
  useDashboardSlice,
  Value,
} from "../../../../redux/slice";
import { useAppDispatch } from "../../../../redux/store";
import { AppComboBox, AppSelect } from "../../../UI";
import DatePicker from "react-date-picker";
import { TbX } from "react-icons/tb";
import { FC } from "react";
import {
  ICityProps,
  IDepartmentProps,
  IDesignationProps,
  IStateProps,
} from "../../../../interface";

export interface FilterModalProps {
  departments: IDepartmentProps[];
  designations: IDesignationProps[];
  hideModule?: boolean;
  city: ICityProps[];
  state: IStateProps[];
  stateValue: string;
  setState: React.Dispatch<React.SetStateAction<string>>;
}

export const FilterModal: FC<FilterModalProps> = ({
  departments,
  designations,
  hideModule,
  city,
  state,
  stateValue,
  setState,
}) => {
  const { filterModal, filterOptions } = useDashboardSlice();
  const dispatch = useAppDispatch();
  return (
    <AppModal
      isOpen={filterModal}
      onClose={() => {
        dispatch(handleDashboardFilterModal(false));
      }}
      modalAction={() => {
        return null;
      }}
      btnTitle="Submit"
      modalTitle="Dashboard Filters"
      modalSubTitle="Applied filter will be applied all over the dashboard"
      modalSize="lg"
    >
      <div className="py-5">
        <Formik
          initialValues={filterOptions}
          onSubmit={(prop) => {
            console.log(prop);
          }}
        >
          {({ handleSubmit, values, setFieldValue }) => (
            <form onSubmit={handleSubmit}>
              <div className="flex flex-col sm:flex-row gap-3 md:gap-5 items-end">
                <div className="flex flex-1 flex-col w-full">
                  <label htmlFor="startDate">Start Date</label>
                  <DatePicker
                    className="flex appearance-none rounded-lg items-center py-2 px-3 focus:outline-none"
                    value={values.dates.from}
                    maxDate={new Date()}
                    onChange={(event: Value) =>
                      setFieldValue("dates.from", event)
                    }
                  />
                </div>
                <div className="flex flex-1 flex-col w-full">
                  <label htmlFor="startDate">End Date</label>
                  <DatePicker
                    className="flex appearance-none rounded-lg items-center py-2 px-3 focus:outline-none"
                    value={values.dates.to}
                    minDate={
                      values.dates.from
                        ? new Date(values.dates.from.toString() as string)
                        : undefined
                    }
                    onChange={(event: Value) =>
                      setFieldValue("dates.to", event)
                    }
                  />
                </div>
                {!hideModule && (
                  <div className="flex-1">
                    <AppComboBox
                      multiSelect
                      selection={(module) => {
                        if (module !== "") {
                          return dispatch(handleModuleFilter(module));
                        } else {
                          return null;
                        }
                      }}
                      placeholder="Select Module"
                      label="Select Module"
                      options={[
                        {
                          id: "Safety & Compliance Training",
                          name: "Safety & Compliance Training",
                        },
                        {
                          id: "Quality Control Procedures",
                          name: "Quality Control Procedures",
                        },
                        {
                          id: "Machine Operation & Maintenance",
                          name: "Machine Operation & Maintenance",
                        },
                        {
                          id: "Lean Manufacturing & 5S",
                          name: "Lean Manufacturing & 5S",
                        },
                        {
                          id: "Workplace Ergonomics",
                          name: "Workplace Ergonomics",
                        },
                        {
                          id: "Material Handling & Logistics",
                          name: "Material Handling & Logistics",
                        },
                        {
                          id: "Electrical & Mechanical Safety",
                          name: "Electrical & Mechanical Safety",
                        },
                        {
                          id: "Production Planning & Scheduling",
                          name: "Production Planning & Scheduling",
                        },
                        {
                          id: "Inventory Management",
                          name: "Inventory Management",
                        },
                        {
                          id: "First Aid & Emergency Response",
                          name: "First Aid & Emergency Response",
                        },
                        {
                          id: "Hazardous Material Handling",
                          name: "Hazardous Material Handling",
                        },
                        {
                          id: "Process Optimization & Efficiency",
                          name: "Process Optimization & Efficiency",
                        },
                        {
                          id: "Equipment Calibration & Testing",
                          name: "Equipment Calibration & Testing",
                        },
                        {
                          id: "Energy Management & Sustainability",
                          name: "Energy Management & Sustainability",
                        },
                        {
                          id: "Problem Solving & Root Cause Analysis",
                          name: "Problem Solving & Root Cause Analysis",
                        },
                        {
                          id: "Automation & Robotics Training",
                          name: "Automation & Robotics Training",
                        },
                        {
                          id: "Supply Chain & Vendor Management",
                          name: "Supply Chain & Vendor Management",
                        },
                        {
                          id: "Product Assembly & Packaging",
                          name: "Product Assembly & Packaging",
                        },
                      ]}
                    />
                  </div>
                )}
              </div>
              <div className="mt-5">
                {filterOptions.module.length !== 0 && (
                  <div className="space-y-3">
                    {filterOptions.module.map((module, i) => (
                      <div className="flex items-center justify-between w-full">
                        <p className="text-md" key={module.name}>
                          <span className="mr-3">{i + 1}.</span>
                          {module.name}
                        </p>
                        <button
                          onClick={() =>
                            dispatch(removeModuleFilter(module.name))
                          }
                          className="p-2 bg-gray-200 rounded-md text-red-500"
                        >
                          <TbX />
                        </button>
                      </div>
                    ))}
                  </div>
                )}
              </div>
              <div className="mt-5 mb-5">
                <h6 className="text-lg font-semibold">Refined Filter</h6>
              </div>
              <div className="grid grid-cols-12 xl:grid-cols-3 lg:grid-cols-3 gap-5">
                <AppSelect
                  onChange={(props) => {
                    dispatch(
                      handleDepartmentFilter({
                        name: props.target.name,
                        id: props.target.value,
                      })
                    );
                  }}
                  defaultValue={(filterOptions?.department?.id as string) || ""}
                  value={(filterOptions?.department?.id as string) || ""}
                  label="Department"
                  options={[
                    { value: "All", title: "All", selected: true },
                    { value: "Other", title: "Other" },
                    ...(departments ?? [])
                      .flat()
                      .map((d: IDepartmentProps) => ({
                        value: d.departmentUniqId,
                        title: d.departmentName,
                        name: d.departmentName,
                      })),
                  ]}
                />
                <AppSelect
                  onChange={(props) => {
                    dispatch(
                      handleDesignationFilter({
                        name: props.target.name,
                        id: props.target.value,
                      })
                    );
                  }}
                  defaultValue={
                    (filterOptions?.designation?.id as string) || ""
                  }
                  value={(filterOptions?.designation?.id as string) || ""}
                  label="Designation"
                  options={
                    [
                      { value: "All", title: "All", selected: true },
                      { value: "Other", title: "Other" },
                      ...((designations as IDesignationProps[])?.map(
                        ({
                          designationName,
                          designationUniqId,
                        }: IDesignationProps) => ({
                          value: designationUniqId,
                          title: designationName,
                        })
                      ) ?? []),
                    ] as Array<{ value: string; title: string }>
                  }
                />
                <AppSelect
                  label="Employee"
                  options={[
                    { value: "All", title: "All" },
                    { value: "Employee 1", title: "Employee 1" },
                    { value: "Employee 2", title: "Employee 2" },
                    { value: "Employee 3", title: "Employee 3" },
                  ]}
                />
                <AppSelect
                  label="Module"
                  options={[
                    { value: "All", title: "All" },
                    { value: "Module 1", title: "Module 1" },
                    { value: "Module 2", title: "Module 2" },
                    { value: "Module 3", title: "Module 3" },
                  ]}
                />
                <AppSelect
                  label="Language"
                  options={[
                    { value: "All", title: "All" },
                    { value: "Language 1", title: "Language 1" },
                    { value: "Language 2", title: "Language 2" },
                    { value: "Language 3", title: "Language 3" },
                  ]}
                />
                <AppSelect
                  label="Preferred Language"
                  options={[
                    { value: "All", title: "All" },
                    { value: "Language 1", title: "Language 1" },
                    { value: "Language 2", title: "Language 2" },
                    { value: "Language 3", title: "Language 3" },
                  ]}
                />
                <AppSelect
                  label="Tour Type"
                  options={[
                    { value: "All", title: "All" },
                    { value: "Tour 1", title: "Tour 1" },
                    { value: "Tour 2", title: "Tour 2" },
                    { value: "Tour 3", title: "Tour 3" },
                  ]}
                />
                <AppSelect
                  label="Result"
                  options={[
                    { value: "All", title: "All" },
                    { value: "Result 1", title: "Result 1" },
                    { value: "Result 2", title: "Result 2" },
                    { value: "Result 3", title: "Result 3" },
                  ]}
                />
                <AppSelect
                  label="Retake Count"
                  options={[
                    { value: "All", title: "All" },
                    { value: "Retake 1", title: "Retake 1" },
                    { value: "Retake 2", title: "Retake 2" },
                    { value: "Retake 3", title: "Retake 3" },
                  ]}
                />
                <AppSelect
                  label="Completion Status"
                  options={[
                    { value: "All", title: "All" },
                    { value: "pass", title: "Pass" },
                    { value: "fail", title: "Fail" },
                    { value: "not_attended", title: "Not Attended" },
                  ]}
                />
                <AppSelect
                  label="State"
                  value={stateValue}
                  onChange={(prop) => setState(prop.target.value)}
                  options={[
                    { value: "All", title: "All" },
                    ...state.map((c) => ({
                      value: c.stateName,
                      title: c.stateName,
                    })),
                  ]}
                />
                <AppSelect
                  label="City"
                  options={[
                    { value: "All", title: "All" },
                    ...city.map((c) => ({
                      value: c.cityName,
                      title: c.cityName,
                    })),
                  ]}
                />
              </div>
            </form>
          )}
        </Formik>
      </div>
    </AppModal>
  );
};
