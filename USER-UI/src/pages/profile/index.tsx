import { useEffect } from "react";
import {
  AppButton,
  AppComboBox,
  AppInput,
  AppLoader,
  AppSelect,
} from "../../component";
import {
  useGetAllDepartmentQuery,
  useGetAllDesignationsQuery,
  useGetUserDetailsMutation,
  useLazyGetAllStateQuery,
} from "../../redux/api";
import {
  IDepartmentProps,
  IDesignationProps,
  IStateProps,
  IUserProps,
} from "../../interface";
import {
  handleEditMode,
  handleResetMode,
  useAppSlice,
  useProfileSlice,
} from "../../redux/slice";
import { useAppDispatch } from "../../redux/store";
import { useNavigate } from "react-router-dom";
import { extractServerError } from "../../utils";
import { toast } from "react-toastify";
import { jwtDecode } from "jwt-decode";

export const ProfilePage = () => {
  const { editMode, resetMode } = useProfileSlice();
  const dispatch = useAppDispatch();
  const navigate = useNavigate();
  const [GetProfile, { data, isError, error, isLoading }] =
    useGetUserDetailsMutation();
  const { appSession } = useAppSlice();
  const decoded: { UserId: string; SystemUserType: string } = jwtDecode(
    appSession as string
  );
  const userGUId = decoded.UserId;

  // const [_, setImage] = useState(
  //   "https://flowbite.com/docs/images/people/profile-picture-5.jpg"
  // );
  const { data: designations } = useGetAllDesignationsQuery({});
  const { data: departments } = useGetAllDepartmentQuery({});
  const [GetStates, { data: states }] = useLazyGetAllStateQuery();

  useEffect(() => {
    if (!data) {
      (async () => {
        await GetProfile("94057513-ae78-4c54-8d8c-bcd2de7114dd");
      })();
    }
  }, [userGUId, data, GetProfile]);

  useEffect(() => {
    (async () => {
      await GetStates();
    })();
  }, [GetStates]);

  useEffect(() => {
    if (isError && error) {
      const errData = extractServerError(error);
      if (errData && !errData.IsSuccess) {
        toast.error(errData.ResponseCode);
        console.error("Sign-in Error:", errData);
      }
    }
  }, [isError, error]);

  // const handleImageChange = (event: React.ChangeEvent<HTMLInputElement>) => {
  //   const files = event.target?.files;
  //   if (files && files.length > 0) {
  //     const imageUrl = URL.createObjectURL(files[0]);
  //     setImage(imageUrl);
  //   }
  // };
  const indianLanguages: string[] = [
    "Assamese",
    "Bengali",
    "Bodo",
    "Dogri",
    "Gujarati",
    "Hindi",
    "Kannada",
    "Kashmiri",
    "Konkani",
    "Maithili",
    "Malayalam",
    "Manipuri",
    "Marathi",
    "Nepali",
    "Odia",
    "Punjabi",
    "Sanskrit",
    "Santali",
    "Sindhi",
    "Tamil",
    "Telugu",
    "Urdu",
  ];

  console.log(decoded);

  return (
    <div>
      {isLoading && <AppLoader />}
      {!isLoading && (
        <div className="px-20 py-10 bg-white dark:bg-gray-900 border-2 rounded-lg space-y-5">
          <div className="flex flex-col justify-center items-center mb-10">
            <div className="relative w-28 h-28">
              {/* <div className="absolute right-0 shadow-lg bottom-0 flex items-center justify-center p-2 size-8 bg-white dark:bg-gray-900 rounded-full">
                <TbEdit className="size-10" />
              </div> */}
              <div className="w-full h-full rounded-full text-5xl bg-primary-500 flex items-center justify-center text-white">
                {decoded.SystemUserType.charAt(0).toUpperCase() ?? "U"}
              </div>
            </div>
            <div className="mt-10">
              <AppInput
                value={(data?.data as IUserProps)?.userLoginId}
                label="Login ID"
                placeholder="Login ID"
                disabled={true}
              />
            </div>
          </div>
          <div className="flex items-center gap-5">
            <AppInput
              disabled={!editMode}
              value={(data?.data as IUserProps)?.firstName}
              placeholder="First Name"
              label="First Name"
            />
            <AppInput
              disabled={!editMode}
              value={(data?.data as IUserProps)?.lastName}
              placeholder="Last Name"
              label="Last Name"
            />
          </div>
          <div className="flex items-center gap-5">
            <AppInput
              value={(data?.data as IUserProps)?.emailId}
              disabled={!editMode}
              placeholder="Email ID"
              label="Email ID"
            />
            <AppInput
              disabled={!editMode}
              value={(data?.data as IUserProps)?.mobileNumber}
              placeholder="Mobile Number"
              label="Mobile Number"
            />
          </div>
          <div className="flex items-center gap-5">
            <AppSelect
              defaultValue={(data?.data as IUserProps)?.departmentUniqId}
              disabled={!editMode}
              label="Department"
              options={[
                { value: "Other", title: "Other" },
                ...(departments?.data ?? [])
                  .flat()
                  .map((d: IDepartmentProps) => ({
                    value: d.departmentUniqId,
                    title: d.departmentName,
                  })),
              ]}
            />
            <AppSelect
              defaultValue={(data?.data as IUserProps)?.designationUniqId}
              disabled={!editMode}
              value={"Other"}
              label="Designation"
              options={
                [
                  { value: "Other", title: "Other" },
                  ...((designations?.data as IDesignationProps[])?.map(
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
            value={(data?.data as IUserProps)?.aadharcard}
            disabled={!editMode}
            label="Aadhar Number"
            maxLength={14}
            placeholder="12 digit aadhar card number"
            onChange={(e) => {
              let value = e.target.value.replace(/\D/g, "");
              value = value.slice(0, 12);
              const formattedValue = value.replace(/(.{4})/g, "$1 ").trim();
              console.log(formattedValue);
            }}
          />
          <div className="flex items-end gap-5 w-full">
            <div className="flex-1">
              <AppComboBox
                value={(data?.data as IUserProps)?.state
                  .replace("-", " ")
                  .toUpperCase()}
                disabled={!editMode}
                label="Select State"
                placeholder="Search State"
                options={
                  (states?.data as IStateProps[])?.map(({ stateName }) => ({
                    id: stateName,
                    name: stateName,
                  })) || []
                }
                selection={(selectedState) => {
                  console.log(selectedState);
                }}
              />
            </div>
            <div className="flex-1">
              <AppComboBox
                value={(data?.data as IUserProps)?.city}
                disabled={!editMode}
                label="Select City"
                placeholder="Search City"
                options={[]}
                selection={(selectedCity) => {
                  console.log(selectedCity);
                }}
              />
            </div>
            <div className="flex-1">
              <AppComboBox
                value={(data?.data as IUserProps)?.preferredLanguage}
                disabled={!editMode}
                label="Preferred language"
                placeholder="Search language"
                options={indianLanguages.map((language) => ({
                  id: language,
                  name: language,
                }))}
                selection={(element) => {
                  console.log(element);
                }}
              />
            </div>
          </div>
          {editMode && !resetMode && (
            <button
              onClick={() => dispatch(handleResetMode(true))}
              className="capitalize text-red-500"
            >
              Reset Password
            </button>
          )}
          {resetMode && (
            <AppInput
              disabled={!editMode}
              placeholder="Enter new password"
              label="New Password"
              type="password"
            />
          )}
          <div className="flex justify-end itens-center gap-5">
            <AppButton onClick={() => dispatch(handleEditMode(true))} primary>
              {editMode ? "Save Changes" : "Edit"}
            </AppButton>
            <AppButton onClick={() => navigate("/", { replace: true })} danger>
              Cancel
            </AppButton>
          </div>
        </div>
      )}
    </div>
  );
};
