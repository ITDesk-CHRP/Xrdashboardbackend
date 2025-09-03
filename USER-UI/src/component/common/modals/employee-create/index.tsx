import { ChangeEvent, Dispatch, FC, useState } from "react";
import {
  ICityProps,
  IDepartmentProps,
  IDesignationProps,
  INewUserProps,
  IStateProps,
  userType,
} from "../../../../interface";
import { AppModal } from "../../modal";
import {
  handleNewEmployeeModal,
  setEmployeeInputs,
  useEmployeeSlice,
} from "../../../../redux/slice";
import { useAppDispatch } from "../../../../redux/store";
import { AppComboBox, AppInput, AppSelect } from "../../../UI";
import { FaEye, FaEyeSlash } from "react-icons/fa";

export interface EmployeeCreateModalProps {
  employeeInputs: INewUserProps;
  currentUserType: userType;
  handleSubmit: () => void;
  isCreateLoading: boolean;
  isEditLoading: boolean;
  errors: INewUserProps;
  editMode: boolean;
  resetMode: boolean;
  setResetMode: Dispatch<boolean>;
  departments: IDepartmentProps[];
  designations: IDesignationProps[];
  states: IStateProps[];
  cityData: ICityProps[];
  indianLanguages: string[];
  serverError?: string;
}

export const EmployeeCreateModal: FC<EmployeeCreateModalProps> = ({
  employeeInputs,
  currentUserType,
  handleSubmit,
  isCreateLoading,
  isEditLoading,
  errors,
  editMode,
  resetMode,
  setResetMode,
  departments,
  designations,
  cityData,
  states,
  indianLanguages,
}) => {
  const { newEmployeeModel } = useEmployeeSlice();
  const dispatch = useAppDispatch();
  const [showPassword, setShowPassword] = useState<boolean>(false);
  return (
    <AppModal
      modalTitle={
        employeeInputs.employeeUniqId
          ? `Edit ${currentUserType}`
          : `Create new ${currentUserType}`
      }
      modalSize="md"
      btnTitle="Save"
      isOpen={newEmployeeModel}
      onClose={(): void => {
        dispatch(handleNewEmployeeModal(false));
        dispatch(
          setEmployeeInputs({
            employeeType: "payroll",
          } as INewUserProps)
        );
      }}
      modalAction={handleSubmit}
      saveLoader={isCreateLoading || isEditLoading}
    >
      <div className="space-y-4">
        <div className="flex-1 flex items-center gap-5 w-full">
          <AppSelect
            errors={
              (!employeeInputs.employeeType && errors.employeeType) || undefined
            }
            touched={!!errors.employeeType}
            defaultValue={employeeInputs.employeeType}
            onChange={(value) => {
              dispatch(
                setEmployeeInputs({
                  ...employeeInputs,
                  employeeType:
                    value.target.value === "payroll" ? "payroll" : "contractor",
                })
              );
            }}
            options={[
              {
                title: "Select Employee Type",
                value: "employeeType",
                selected: true,
              },
              {
                title: "Payroll",
                value: "payroll",
              },
              {
                title: "Contractor",
                value: "contractor",
              },
            ]}
          />
          <AppInput
            placeholder="Employee code"
            value={employeeInputs.employeeCode}
            onChange={(e) => {
              dispatch(
                setEmployeeInputs({
                  ...employeeInputs,
                  employeeCode: e.target.value,
                })
              );
            }}
          />
        </div>
        <div className="flex items-start gap-5">
          <AppInput
            placeholder="Enter First name"
            errors={
              (!employeeInputs.firstName && errors.firstName) || undefined
            }
            touched={!!errors.firstName}
            label="First name"
            value={employeeInputs.firstName}
            onChange={(e) => {
              dispatch(
                setEmployeeInputs({
                  ...employeeInputs,
                  firstName: e.target.value,
                })
              );
            }}
          />
          <AppInput
            placeholder="Enter last name"
            errors={(!employeeInputs.lastName && errors.lastName) || undefined}
            touched={!!errors.lastName}
            label="Last name"
            value={employeeInputs.lastName}
            onChange={(e) => {
              dispatch(
                setEmployeeInputs({
                  ...employeeInputs,
                  lastName: e.target.value,
                })
              );
            }}
          />
        </div>
        <div className="flex gap-5 items-center">
          <AppInput
            label="Email ID"
            type="text"
            touched={!!errors.emailId}
            errors={(!employeeInputs.emailId && errors.emailId) || undefined}
            placeholder="Enter email address"
            value={employeeInputs.emailId}
            onChange={(e) => {
              dispatch(
                setEmployeeInputs({
                  ...employeeInputs,
                  emailId: e.target.value,
                })
              );
            }}
          />
          <AppInput
            label="Mobile No"
            type="text"
            maxLength={10}
            minLength={10}
            touched={!!errors.mobileNumber}
            errors={
              (!employeeInputs.mobileNumber && errors.mobileNumber) || undefined
            }
            placeholder="Enter mobile number"
            value={employeeInputs.mobileNumber}
            onChange={(e) => {
              let value = e.target.value.replace(/\D/g, "");
              if (value.length > 10) value = value.slice(0, 10);
              dispatch(
                setEmployeeInputs({ ...employeeInputs, mobileNumber: value })
              );
            }}
          />
        </div>
        <div className="flex items-center gap-5">
          <AppSelect
            touched={!!errors.departmentUniqId}
            errors={
              (!employeeInputs.departmentUniqId && errors.departmentUniqId) ||
              undefined
            }
            onChange={(value: ChangeEvent<HTMLSelectElement>) =>
              dispatch(
                setEmployeeInputs({
                  ...employeeInputs,
                  departmentUniqId: value.target.value as string,
                })
              )
            }
            value={employeeInputs.departmentUniqId}
            defaultValue={employeeInputs.departmentUniqId}
            label="Department"
            options={[
              { value: "Other", title: "Other" },
              ...(departments ?? []).flat().map((d: IDepartmentProps) => ({
                value: d.departmentUniqId,
                title: d.departmentName,
              })),
            ]}
          />
          <AppSelect
            touched={!!errors.designationUniqId}
            errors={
              (!employeeInputs.designationUniqId && errors.designationUniqId) ||
              undefined
            }
            onChange={(event: ChangeEvent<HTMLSelectElement>) => {
              dispatch(
                setEmployeeInputs({
                  ...employeeInputs,
                  designationUniqId: event.target.value,
                })
              );
            }}
            value={employeeInputs.designationUniqId}
            defaultValue={employeeInputs.designationUniqId}
            label="Designation"
            options={
              [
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
        </div>
        <AppInput
          errors={
            (!employeeInputs.aadharcard && errors.aadharcard) || undefined
          }
          touched={!!errors.aadharcard}
          label="Aadhar Number"
          maxLength={14}
          placeholder="12 digit aadhar card number"
          value={employeeInputs.aadharcard}
          onChange={(e) => {
            let value = e.target.value.replace(/\D/g, "");
            value = value.slice(0, 12);
            const formattedValue = value.replace(/(.{4})/g, "$1 ").trim();

            dispatch(
              setEmployeeInputs({
                ...employeeInputs,
                aadharcard: formattedValue,
              })
            );
          }}
        />
        <div className="flex items-end gap-5">
          <div>
            <AppComboBox
              value={employeeInputs.state}
              errors={(!employeeInputs.state && errors.state) || undefined}
              touched={!!errors.state}
              multiSelect={false}
              label="Select State"
              placeholder="Search State"
              options={
                (states as IStateProps[])?.map(({ stateName }) => ({
                  id: stateName,
                  name: stateName,
                })) || []
              }
              selection={(selectedState) => {
                dispatch(
                  setEmployeeInputs({
                    ...employeeInputs,
                    state: selectedState.toLowerCase(),
                  })
                );
              }}
            />
          </div>

          <div>
            <AppComboBox
              value={employeeInputs.city}
              errors={(!employeeInputs.city && errors.city) || undefined}
              touched={!!errors.city}
              multiSelect={false}
              label="Select City"
              placeholder="Search City"
              options={
                (cityData as ICityProps[])?.map(({ cityName }) => ({
                  id: cityName,
                  name: cityName,
                })) || []
              }
              selection={(selectedCity) => {
                dispatch(
                  setEmployeeInputs({
                    ...employeeInputs,
                    city: selectedCity.toLowerCase(),
                  })
                );
              }}
            />
          </div>
          <div>
            <AppComboBox
              value={employeeInputs.preferredLanguage}
              errors={
                (!employeeInputs.preferredLanguage &&
                  errors.preferredLanguage) ||
                undefined
              }
              touched={!!errors.preferredLanguage}
              multiSelect={false}
              label="Preferred language"
              placeholder="Search language"
              options={indianLanguages.map((language) => ({
                id: language,
                name: language,
              }))}
              selection={(element) => {
                dispatch(
                  setEmployeeInputs({
                    ...employeeInputs,
                    preferredLanguage: element,
                  })
                );
              }}
            />
          </div>
        </div>

        <div className="flex items-start flex-col gap-1">
          {!editMode && currentUserType?.toLowerCase() !== "employee" && (
            <AppInput
              placeholder="Enter password"
              errors={
                (!employeeInputs.password && errors.password) || undefined
              }
              touched={!!errors.password}
              label="Password"
              type={showPassword ? "text" : "password"}
              value={employeeInputs.password}
              onChange={(e) => {
                dispatch(
                  setEmployeeInputs({
                    ...employeeInputs,
                    password: e.target.value,
                  })
                );
              }}
            />
          )}
          {!editMode &&
            !resetMode &&
            currentUserType?.toLowerCase() !== "employee" && (
              <div className="flex items-center flex-wrap justify-between w-full">
                <div className="w-full flex-1 justify-start xl:justify-start flex items-center gap-2">
                  {showPassword ? <FaEye /> : <FaEyeSlash />}
                  <p
                    onClick={() => setShowPassword(!showPassword)}
                    className="select-none text-gray-500"
                  >
                    Show Password
                  </p>
                </div>
              </div>
            )}

          {currentUserType?.toLowerCase() !== "employee" && (
            <>
              {editMode && !resetMode && (
                <button
                  onClick={() => setResetMode(true)}
                  className="capitalize text-red-500"
                >
                  Reset Password
                </button>
              )}
              {resetMode && (
                <AppInput
                  placeholder="Enter new password"
                  errors={errors.password}
                  touched={!!errors.password}
                  label="New Password"
                  type={showPassword ? "text" : "password"}
                  value={employeeInputs.password}
                  onChange={(e) => {
                    dispatch(
                      setEmployeeInputs({
                        ...employeeInputs,
                        password: e.target.value,
                      })
                    );
                  }}
                />
              )}
            </>
          )}
          {editMode && resetMode && (
            <div className="flex items-center flex-wrap justify-between w-full">
              <div className="w-full flex-1 justify-start xl:justify-start flex items-center gap-2">
                {showPassword ? <FaEye /> : <FaEyeSlash />}
                <p
                  onClick={() => setShowPassword(!showPassword)}
                  className="select-none text-gray-500"
                >
                  Show Password
                </p>
              </div>
            </div>
          )}
        </div>
      </div>
    </AppModal>
  );
};
