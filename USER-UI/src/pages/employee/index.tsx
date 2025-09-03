import { useCallback, useEffect, useMemo, useState } from "react";
import {
  AppButton,
  AppLoader,
  AppModal,
  AppTable,
  EmptyComponent,
  PageTitle,
} from "../../component";
import {
  useCreateUserMutation,
  useEditEmployeeMutation,
  useGetAllDepartmentQuery,
  useGetAllDesignationsQuery,
  useGetEmployeeResultMutation,
  useLazyGetAllCityQuery,
  useLazyGetAllStateQuery,
  useLazyGetAllUserQuery,
  useUploadUserExcelMutation,
} from "../../redux/api";
import {
  handleCertAssignModal,
  handleFileUploadModal,
  handleNewEmployeeModal,
  setAppError,
  setAppSuccess,
  setEmployee,
  setEmployeeInputs,
  setEmployeeResult,
  setEmployeeSearchValue,
  setExcelFile,
  setSearchValue,
  toggleMainLoader,
  useAppSlice,
  useEmployeeSlice,
} from "../../redux/slice";
import { useAppDispatch } from "../../redux/store";
import {
  decodeToken,
  exportJsonToExcel,
  extractServerError,
} from "../../utils";
import { ColumnDef } from "@tanstack/react-table";
import {
  ICityProps,
  IDepartmentProps,
  IDesignationProps,
  INewUserProps,
  IResultProps,
  IStateProps,
  IUserProps,
  userType,
} from "../../interface";
import { BiEdit, BiPlus } from "react-icons/bi";
import { useNavigate, useSearchParams } from "react-router-dom";
import { employeeFormValidation } from "../../validation";
import { toast } from "react-toastify";
import {
  AssignCertificateModal,
  EmployeeCreateModal,
  EmployeeExcelModal,
} from "../../component/common/modals";
import { debounce } from "lodash";
import { TbFileImport, TbTableExport } from "react-icons/tb";

export const EmployeePage = () => {
  const [exportModalOpen, setExportModalOpen] = useState<boolean>(false);

  const [param] = useSearchParams();
  const dispatch = useAppDispatch();
  const currentUserType: userType = param
    .get("userType")
    ?.toLowerCase() as userType;
  const {
    employee,
    newEmployeeModel,
    employeeInputs,
    searchValue,
    selectExcelFile,
    employeeResult,
    mainLoader,
  } = useEmployeeSlice();

  useEffect(() => {
    const handler = debounce(() => {
      dispatch(setSearchValue(searchValue.length > 5 ? searchValue : ""));
    }, 300); // Adjust debounce delay as needed

    handler();
    return () => handler.cancel();
  }, [searchValue, dispatch]);

  const params = useMemo(
    () => ({
      userType: currentUserType.toUpperCase() as userType,
      SearchValue: searchValue.length > 5 ? searchValue : "",
      SearchColumn: "all",
      SortColumn: "all",
    }),
    [currentUserType, searchValue]
  );

  const [GetUsers, { data, isSuccess, isError, error, isLoading }] =
    useLazyGetAllUserQuery();

  const { data: designations } = useGetAllDesignationsQuery({});
  const { data: departments } = useGetAllDepartmentQuery({});
  const [
    CreateEmployee,
    {
      isLoading: isCreateLoading,
      isError: isCreateError,
      error: createError,
      isSuccess: isCreateSuccess,
    },
  ] = useCreateUserMutation();
  const [
    EditEmployee,
    {
      isError: isEditError,
      error: editError,
      data: editData,
      isLoading: isEditLoading,
      isSuccess: isEditSuccess,
    },
  ] = useEditEmployeeMutation();
  const [
    UploadExcel,
    {
      isLoading: isUploadLoading,
      isError: isUploadError,
      error: uploadError,
      data: uploadData,
      isSuccess: isUploadSuccess,
    },
  ] = useUploadUserExcelMutation();
  const [
    GetResult,
    {
      isLoading: isResultLoading,
      isSuccess: isResultSuccess,
      isError: isResultError,
      error: resultError,
      data: resultData,
    },
  ] = useGetEmployeeResultMutation();

  const [GetStates, { data: states }] = useLazyGetAllStateQuery();
  const [GetCity, { data: cityData }] = useLazyGetAllCityQuery();

  const [resetMode, setResetMode] = useState<boolean>(false);
  const [editMode, setEditMode] = useState<boolean>(false);
  const { appSession } = useAppSlice();
  const decodedToken = decodeToken(appSession as string);
  const [errors, setErrors] = useState<INewUserProps>({} as INewUserProps);
  const navigate = useNavigate();

  const getUsers = useCallback(async () => {
    await GetUsers({ ...params });
  }, [GetUsers, params]);

  useEffect(() => {
    getUsers();
  }, [getUsers]);

  useEffect(() => {
    if (isResultSuccess) {
      dispatch(setEmployeeResult(resultData.data as IResultProps));
    }
  }, [isResultSuccess, resultData, dispatch]);

  useEffect(() => {
    const fetchLocationData = async () => {
      if (newEmployeeModel) await GetStates();
      if (employeeInputs.state) {
        await GetCity({
          StateName: employeeInputs.state?.toUpperCase() as string,
        });
      }
    };
    fetchLocationData();
  }, [newEmployeeModel, employeeInputs.state, GetStates, GetCity]);

  useEffect(() => {
    if (designations?.data?.length && departments?.data?.length) {
      const newDepartmentId =
        employeeInputs.departmentUniqId ??
        (departments.data[0] as IDepartmentProps).departmentUniqId;
      const newDesignationId =
        employeeInputs.designationUniqId ??
        (designations.data[0] as IDesignationProps).designationUniqId;

      if (
        employeeInputs.departmentUniqId !== newDepartmentId ||
        employeeInputs.designationUniqId !== newDesignationId
      ) {
        dispatch(
          setEmployeeInputs({
            ...employeeInputs,
            departmentUniqId: newDepartmentId,
            designationUniqId: newDesignationId,
          })
        );
      }
    }
  }, [designations, departments, dispatch, employeeInputs]);

  const handleErrors = useCallback(
    (err: string | unknown, isError: boolean) => {
      if (isError && err) {
        const errData = extractServerError(err);
        if (errData && !errData.IsSuccess) {
          const errorMessages = errData.responseDetails
            ? errData.responseDetails.map((error) => error.message)
            : [errData.ResponseCode];

          errorMessages.forEach((message) => dispatch(setAppError(message)));
        }
      }
    },
    [dispatch]
  ); // Dependencies: dispatch (ensures it's stable)

  useEffect(() => {
    handleErrors(error, isError);
    return () => {
      dispatch(setAppError(null));
    };
  }, [error, isError, handleErrors, dispatch]);

  useEffect(() => {
    handleErrors(editError, isEditError);
    return () => {
      dispatch(setAppError(null));
    };
  }, [editError, isEditError, handleErrors, dispatch]);

  useEffect(() => {
    handleErrors(createError, isCreateError);
    return () => {
      dispatch(setAppError(null));
    };
  }, [createError, isCreateError, handleErrors, dispatch]);

  useEffect(() => {
    handleErrors(uploadError, isUploadError);
    return () => {
      dispatch(setAppError(null));
    };
  }, [uploadError, isUploadError, handleErrors, dispatch]);

  useEffect(() => {
    handleErrors(resultError, isResultError);
    return () => {
      dispatch(setAppError(null));
    };
  }, [resultError, isResultError, handleErrors, dispatch]);

  useEffect(() => {
    if (isSuccess || isEditSuccess) {
      dispatch(dispatch(toggleMainLoader(true)));
      dispatch(setEmployee(data?.data as IUserProps[]));
      dispatch(dispatch(toggleMainLoader(false)));
    }

    if (isCreateSuccess) {
      dispatch(setAppSuccess(`${currentUserType} created successfully`));
      dispatch(handleNewEmployeeModal(false));
      dispatch(setEmployeeInputs({} as INewUserProps));
    }

    if (isEditSuccess) {
      dispatch(setAppSuccess(editData?.responseMessages as string));
      dispatch(handleNewEmployeeModal(false));
      dispatch(setEmployeeInputs({} as INewUserProps));
    }

    if (isUploadSuccess) {
      dispatch(setExcelFile(null));
      dispatch(handleFileUploadModal(false));
      dispatch(setAppSuccess(uploadData?.status as string));
      dispatch(setEmployee(data?.data as IUserProps[]));
    }
  }, [
    isSuccess,
    isEditSuccess,
    data,
    dispatch,
    isCreateSuccess,
    currentUserType,
    isUploadSuccess,
    uploadData,
    editData,
  ]);

  const handleGetResult = async (employeeId: string) => {
    return await GetResult(employeeId);
  };

  const formatText = (text?: string) =>
    text?.replace("-", " ") || <span className="text-gray-500">N/A</span>;

  const columns: ColumnDef<IUserProps>[] = [
    {
      accessorKey: "ID",
      header: "#",
      meta: { className: "w-[70px] text-center" },
      cell: ({ row }) => <p>{row.index + 1}</p>,
    },
    {
      accessorKey: "userLoginId",
      header: "Login ID",
      meta: { className: "text-gray-500" },
      cell: ({ row }) => (
        <p className="text-gray-950 dark:text-white uppercase">
          {formatText(row.original.userLoginId)}
        </p>
      ),
    },
    {
      accessorKey: "employeeType",
      header: "Type",
      meta: { className: "text-gray-500" },
      cell: ({ row }) => (
        <p className="text-gray-950 dark:text-gray-300 capitalize">
          {formatText(row.original.employeeType)}
        </p>
      ),
    },
    {
      accessorKey: "designation",
      meta: { className: "text-gray-500" },
      cell: ({ row }) => (
        <p className="text-gray-950 dark:text-gray-300 capitalize">
          {formatText(row.original.designation)}
        </p>
      ),
    },
    {
      accessorKey: "department",
      meta: { className: "text-gray-500" },
      cell: ({ row }) => (
        <p className="text-gray-950 dark:text-gray-300 capitalize">
          {formatText(row.original.department)}
        </p>
      ),
    },
    {
      accessorKey: "firstName",
      header: "First Name",
      meta: { className: "text-gray-950 capitalize" },
      cell: ({ row }) => (
        <p className="text-gray-950 dark:text-gray-300 capitalize">
          {formatText(row.original.firstName)}
        </p>
      ),
    },
    {
      accessorKey: "lastName",
      header: "Last Name",
      meta: { className: "text-gray-950 capitalize" },
      cell: ({ row }) => (
        <p className="text-gray-950 dark:text-gray-300 capitalize">
          {formatText(row.original.lastName)}
        </p>
      ),
    },
    {
      accessorKey: "state",
      header: "State",
      meta: { className: "capitalize" },
      cell: ({ row }) => (
        <p className="text-gray-950 dark:text-gray-300 capitalize">
          {formatText(row.original.state)}
        </p>
      ),
    },
    {
      accessorKey: "city",
      meta: { className: "capitalize" },
      cell: ({ row }) => (
        <p className="text-gray-950 dark:text-gray-300 capitalize">
          {formatText(row.original.city)}
        </p>
      ),
    },
    {
      accessorKey: "preferredLanguage",
      header: "Preferred Language",
      meta: { className: "text-gray-500 capitalize w-[8%] text-center" },
      cell: ({ row }) => (
        <p className="text-gray-950 dark:text-gray-300 text-center capitalize">
          {formatText(row.original.preferredLanguage)}
        </p>
      ),
    },
    {
      accessorKey: "status",
      header: "Status",
      cell: ({ row }) => {
        return (
          <AppButton
            onClick={() =>
              navigate(
                `/employee-report?employeeId=${
                  row.original.userLoginId
                }&employeeName=${`${row.original.firstName} ${row.original.lastName}`}`
              )
            }
            primary
          >
            Report
          </AppButton>
        );
      },
    },
    ...(param.get("userType") === "EMPLOYEE"
      ? [
          {
            header: "Certificate",
            accessorKey: "certificate",
            cell: ({ row }: { row: { original: IUserProps } }) => (
              <AppButton
                onClick={() => {
                  dispatch(handleCertAssignModal(true));
                  handleGetResult(row.original.employeeUniqId);
                }}
                primary
              >
                Issue
              </AppButton>
            ),
          },
        ]
      : []),

    {
      accessorKey: "action",
      header: "Action",
      meta: { className: "w-[5rem]" },
      cell: ({ row }) => (
        <div className="flex justify-center gap-3">
          <button
            onClick={() => {
              const employeeParams: INewUserProps = {
                ...(row.original as INewUserProps),
                employeeUniqId: row.original.employeeUniqId as string,
                employeeType: row.original.employeeType as string,
                designationUniqId: row.original.designationUniqId || "",
                departmentUniqId: row.original.departmentUniqId || "",
                aadharcard: row.original.aadharcard || "",
                state: row.original.state.toUpperCase() as string,
                city: row.original.city.toUpperCase() as string,
                preferredLanguage: row.original.preferredLanguage || "",
              };
              console.log(employeeParams);
              dispatch(handleNewEmployeeModal(true));
              dispatch(setEmployeeInputs(employeeParams));
              setEditMode(true);
            }}
            className="p-2 bg-gray-300 dark:bg-gray-800 rounded-lg"
          >
            <BiEdit className="size-6" />
          </button>
        </div>
      ),
    },
  ];

  const handleSubmit = async () => {
    if (!employeeFormValidation(employeeInputs, setErrors)) return;

    const params: INewUserProps = {
      employeeCode: employeeInputs.employeeCode,
      emailId: employeeInputs.emailId,
      mobileNumber: employeeInputs.mobileNumber,
      firstName: employeeInputs.firstName,
      lastName: employeeInputs.lastName,
      employeeType: employeeInputs.employeeType,
      departmentUniqId: employeeInputs.departmentUniqId,
      designationUniqId: employeeInputs.designationUniqId,
      userLoginId: employeeInputs.userLoginId,
      password: employeeInputs.password,
      licenseGuid: employeeInputs.licenseGuid as string,
      licenseKey: employeeInputs.licenseKey,
      systemUserType: currentUserType.toUpperCase() as string,
      createdBy: decodedToken?.UserId as string,
      sessionId: decodedToken?.SessionId as string,
      aadharcard: employeeInputs.aadharcard as string,
      state: employeeInputs.state,
      city: employeeInputs.city,
      preferredLanguage: employeeInputs.preferredLanguage,
    };
    if (employeeInputs?.employeeUniqId) {
      if (employeeInputs.employeeUniqId) {
        await EditEmployee({
          ...params,
          modifiedBy: decodedToken?.UserId,
          sessionId: decodedToken?.SessionId,
          employeeUniqId: employeeInputs.employeeUniqId,
        });
      } else {
        toast.error("Something went wrong");
      }
    } else {
      await CreateEmployee({
        ...params,
      });
    }
  };

  const handleSelectedExcelFile = (file: File) => {
    if (!file) {
      dispatch(setAppError("Please select a excel file"));
    } else dispatch(setExcelFile(file as unknown as File));
  };

  const handleFileUpload = async () => {
    if (selectExcelFile === null) {
      toast.error("Please select a excel file");
    } else {
      try {
        await UploadExcel(selectExcelFile);
      } catch (error) {
        console.error(error);
        toast.error("Error uploading excel file");
      }
    }
  };

  const indianLanguages = [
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
    "English",
  ];

  return (
    <div className="space-y-5">
      <PageTitle title={`Manage ${currentUserType.toLocaleLowerCase()}`} />
      {(isLoading || mainLoader) && <AppLoader />}
      {!isLoading && !employee && !mainLoader && !data?.data.length && (
        <EmptyComponent
          newAction={(): void => {
            dispatch(handleNewEmployeeModal(true));
            setResetMode(false);
          }}
          title="No employee found"
        />
      )}
      {!mainLoader && employee && (
        <AppTable
          selection
          search={{
            searchPlaceholder: `${currentUserType}s`,
            currentValue: searchValue,
            searchAction: (value: string) =>
              dispatch(setEmployeeSearchValue(value)),
          }}
          action={
            decodedToken?.SystemUserType === "ADMIN"
              ? [
                  {
                    btnAction: () => {
                      setExportModalOpen(true);
                    },
                    btnTitle: "Export",
                    Icon: TbTableExport,
                  },
                  {
                    btnAction: () => dispatch(handleFileUploadModal(true)),
                    btnTitle: "Import",
                    Icon: TbFileImport,
                  },
                  {
                    btnAction: () => dispatch(handleNewEmployeeModal(true)),
                    btnTitle: `New ${currentUserType}`,
                    Icon: BiPlus,
                  },
                ]
              : []
          }
          columns={columns as ColumnDef<unknown>[]}
          data={employee}
        />
      )}
      <EmployeeCreateModal
        resetMode={resetMode}
        setResetMode={setResetMode}
        cityData={(cityData?.data as ICityProps[]) ?? []}
        currentUserType={currentUserType}
        departments={(departments?.data as IDepartmentProps[]) ?? []}
        designations={(designations?.data as IDesignationProps[]) ?? []}
        indianLanguages={indianLanguages}
        employeeInputs={employeeInputs}
        errors={errors}
        handleSubmit={handleSubmit}
        isCreateLoading={isCreateLoading}
        isEditLoading={isEditLoading}
        states={(states?.data as IStateProps[]) ?? []}
        editMode={editMode}
      />

      <EmployeeExcelModal
        handleFileUpload={handleFileUpload}
        handleSelectedExcelFile={handleSelectedExcelFile}
        isUploadLoading={isUploadLoading}
      />

      {employeeResult && (
        <AssignCertificateModal
          result={employeeResult}
          loading={isResultLoading}
        />
      )}
      {employee && (
        <AppModal
          saveLoader={false}
          modalSize="md"
          btnTitle="Export"
          isOpen={exportModalOpen}
          onClose={() => setExportModalOpen(false)}
          modalAction={() => {
            exportJsonToExcel({
              data: employee,
              fileName: `${
                import.meta.env.VITE_COMPANY_DOMAIN
              }-${currentUserType}`,
            });
          }}
          modalTitle="Export Employee to excel?"
        >
          <h6>You are exporting all the departments to excel sheet</h6>
        </AppModal>
      )}
    </div>
  );
};
