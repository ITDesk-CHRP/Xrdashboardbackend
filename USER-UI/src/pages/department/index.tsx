import { useEffect, useState } from "react";
import {
     AppButton,
     AppInput,
     AppLoader,
     AppModal,
     AppTable,
     EmptyComponent,
     PageTitle,
} from "../../component";
import {
     useCreateDepartmentMutation,
     useEditDepartmentMutation,
     useGetAllDepartmentQuery,
     useUploadDepartmentExcelMutation,
} from "../../redux/api";
import { useAppDispatch } from "../../redux/store";
import {
     handleDprtFileUploadModal,
     handleNewDepartmentModal,
     setAppError,
     setAppSuccess,
     setDepartment,
     setDepartmentInputs,
     setDepartmentSearch,
     setDprtExcelFile,
     useAppSlice,
     useDepartmentSlice,
} from "../../redux/slice";
import {
     decodeToken,
     exportJsonToExcel,
     extractServerError,
} from "../../utils";
import { IDepartmentProps } from "../../interface";
import { ColumnDef } from "@tanstack/react-table";
import { BiEdit, BiPlus } from "react-icons/bi";
import { toast } from "react-toastify";
import { TbDownload, TbFileImport, TbTableExport, TbX } from "react-icons/tb";

export const DepartmentPage = () => {
     const [exportModalOpen, setExportModalOpen] = useState<boolean>(false);
     const {
          departments,
          newDepartmentModal,
          input,
          searchValue,
          fileUploadModal,
          selectExcelFile,
     } = useDepartmentSlice();

     const { data, isError, error, isLoading, isSuccess } =
          useGetAllDepartmentQuery({ searchValue: searchValue });
     const [
          NewDepartment,
          {
               isError: isNewError,
               error: newError,
               data: newData,
               isLoading: isNewLoading,
               isSuccess: isNewSuccess,
          },
     ] = useCreateDepartmentMutation();

     const [
          UpdateDepartment,
          {
               isError: isUpdateError,
               error: updateError,
               data: updateData,
               isLoading: isUpdateLoading,
               isSuccess: isUpdateSuccess,
          },
     ] = useEditDepartmentMutation();
     const [
          UploadExcel,
          {
               isLoading: isUploadLoading,
               isError: isUploadError,
               error: uploadError,
               data: uploadData,
               isSuccess: isUploadSuccess,
          },
     ] = useUploadDepartmentExcelMutation();

     const { appSession } = useAppSlice();
     const dispatch = useAppDispatch();
     const decodedToken = decodeToken(appSession as string);

     useEffect(() => {
          if (isNewSuccess) {
               dispatch(setAppSuccess(newData.responseMessages));
               dispatch(handleNewDepartmentModal(false));
          }
     }, [isNewSuccess, dispatch, newData?.responseMessages]);

     useEffect(() => {
          if (isUpdateSuccess) {
               dispatch(setAppSuccess(updateData.responseMessages));
          }
     }, [isUpdateSuccess, dispatch, updateData?.responseMessages]);

     useEffect(() => {
          if (isUploadSuccess) {
               dispatch(setAppSuccess(uploadData?.responseMessages));
          }
     }, [isUploadSuccess, dispatch, uploadData?.responseMessages]);

     useEffect(() => {
          if (isSuccess) {
               dispatch(setDepartment(data?.data as IDepartmentProps[]));
          }
     }, [isSuccess, dispatch, data?.data, searchValue]);

     useEffect(() => {
          if (isError && error) {
               const errData = extractServerError(error);
               if (errData && !errData.IsSuccess) {
                    dispatch(setAppError(errData.ResponseCode));
               }
          }
     }, [isError, error, dispatch]);

     useEffect(() => {
          if (isUploadError && uploadError) {
               const errData = extractServerError(uploadError);
               if (errData && !errData.IsSuccess) {
                    dispatch(setAppError(errData.ResponseCode));
               }
          }
     }, [isUploadError, uploadError, dispatch]);

     useEffect(() => {
          if (isNewError && newError) {
               const errData = extractServerError(newError);
               if (errData && !errData.IsSuccess) {
                    const errorMessages = [
                         ...(errData.ResponseDetails ?? []),
                         ...(errData.responseDetails ?? []),
                    ].filter(Boolean);

                    if (errorMessages.length > 0) {
                         errorMessages.forEach((error) => {
                              if (error?.message)
                                   dispatch(setAppError(error.message));
                         });
                    } else if (errData.ResponseMessages) {
                         dispatch(
                              setAppError(errData.ResponseMessages as string)
                         );
                    }
               }
          }
     }, [isNewError, newError, dispatch]);

     useEffect(() => {
          if (isUpdateError && updateError) {
               const errData = extractServerError(updateError);

               if (errData) {
                    const errorMessages = [
                         ...(errData.ResponseDetails ?? []),
                         ...(errData.responseDetails ?? []),
                    ].filter(Boolean);

                    if (errorMessages.length > 0) {
                         errorMessages.forEach((error) => {
                              if (error?.message)
                                   dispatch(setAppError(error.message));
                         });
                    } else if (errData.ResponseCode) {
                         dispatch(setAppError(errData.ResponseCode));
                    }
               }
          }
     }, [isUpdateError, updateError, dispatch]);

     const columns: ColumnDef<IDepartmentProps>[] = [
          {
               accessorKey: "departmentId",
               header: "#",
               meta: {
                    className: "text-center w-[5rem]",
               },
               cell: ({ row }) => {
                    return <p>{row.index + 1}</p>;
               },
          },
          {
               accessorKey: "departmentName",
               header: "Department Name",
               cell: ({ row }) => {
                    return (
                         <p className="capitalize">
                              {row.original.departmentName}
                         </p>
                    );
               },
          },
          {
               accessorKey: "action",
               header: "Action",
               meta: {
                    className: "w-[5rem]",
               },
               cell: ({ row }) => {
                    return (
                         <div className="flex justify-center gap-3">
                              <button
                                   onClick={() => {
                                        dispatch(
                                             setDepartmentInputs({
                                                  departmentName:
                                                       row.original
                                                            .departmentName,
                                                  departmentUniqId:
                                                       row.original
                                                            .departmentUniqId,
                                             })
                                        );
                                        dispatch(
                                             handleNewDepartmentModal(true)
                                        );
                                   }}
                                   className="p-2 bg-gray-300 dark:bg-gray-900 rounded-lg"
                              >
                                   <BiEdit className="size-6" />
                              </button>
                         </div>
                    );
               },
          },
     ];

     const handleFormSubmit = async () => {
          if (input.departmentName === "")
               return toast.error("Please enter department name");
          if (input.departmentUniqId) {
               await UpdateDepartment({
                    departmentName: input.departmentName,
                    departmentUniqId: input.departmentUniqId,
                    modifiedBy: (decodedToken &&
                         (decodedToken.UserId as string)) as string,
                    isActive: 1,
                    sessionId: decodedToken?.SessionId as string,
               });
          } else {
               await NewDepartment({
                    departmentName: input.departmentName,
                    createdBy: decodedToken?.UserId as string,
                    sessionId: decodedToken?.SessionId as string,
                    departmentUniqId: input.departmentUniqId,
               });
          }
     };

     const handleSelectedExcelFile = (file: File) => {
          if (!file) {
               dispatch(setAppError("Please select a excel file"));
          } else dispatch(setDprtExcelFile(file as unknown as File));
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

     return (
          <div className="space-y-5">
               <PageTitle rightActions={[]} title="Manage Departments" />
               {isLoading && <AppLoader />}
               {!isLoading && !departments && !data?.data.length && (
                    <EmptyComponent
                         newAction={() => {
                              dispatch(handleNewDepartmentModal(true));
                         }}
                         title="No department found"
                    />
               )}
               {departments && (
                    <AppTable
                         search={{
                              searchPlaceholder: "Departments",
                              currentValue: searchValue,
                              searchAction: (value) => {
                                   dispatch(setDepartmentSearch(value));
                              },
                         }}
                         data={departments.filter((item) =>
                              item.departmentName
                                   .toLowerCase()
                                   .includes(searchValue.toLowerCase())
                         )}
                         columns={columns as ColumnDef<unknown>[]}
                         action={[
                              {
                                   btnAction: () => {
                                        setExportModalOpen(true);
                                   },
                                   btnTitle: "Export",
                                   Icon: TbTableExport,
                              },
                              {
                                   btnAction: () => {
                                        dispatch(
                                             handleDprtFileUploadModal(true)
                                        );
                                   },
                                   btnTitle: "Import",
                                   Icon: TbFileImport,
                              },
                              {
                                   btnAction: () =>
                                        dispatch(
                                             handleNewDepartmentModal(true)
                                        ),
                                   btnTitle: "New Department",
                                   Icon: BiPlus,
                              },
                         ]}
                    />
               )}
               <AppModal
                    saveLoader={isNewLoading || isUpdateLoading}
                    modalSize="sm"
                    isOpen={newDepartmentModal}
                    onClose={() => {
                         dispatch(handleNewDepartmentModal(false));
                         dispatch(
                              setDepartmentInputs({
                                   departmentName: "",
                                   departmentUniqId: "",
                              })
                         );
                    }}
                    btnTitle="Save"
                    modalAction={handleFormSubmit}
                    modalTitle="Create new department"
               >
                    <div>
                         <AppInput
                              label="Department Name"
                              placeholder="e.g - IT"
                              value={input.departmentName}
                              onChange={(e) => {
                                   const textOnlyValue: string =
                                        e.target.value.replace(
                                             /[^A-Za-z\s]/g,
                                             ""
                                        );
                                   dispatch(
                                        setDepartmentInputs({
                                             ...input,
                                             departmentName: textOnlyValue,
                                        })
                                   );
                              }}
                         />
                    </div>
               </AppModal>
               <AppModal
                    saveLoader={isUploadLoading}
                    isOpen={fileUploadModal}
                    onClose={() => {
                         dispatch(handleDprtFileUploadModal(false));
                    }}
                    modalAction={handleFileUpload}
                    modalTitle="Upload file from your device"
                    modalSize="md"
                    titleCentered
                    btnTitle="Upload"
               >
                    <div className="flex flex-col justify-center items-center w-full h-full border-2 border-primary-500 rounded-lg py-2 border-dashed">
                         {/* <p className="text-center">Select, Drag & Drop Excel Sheet</p> */}
                         {selectExcelFile ? (
                              <div className="flex flex-col items-center justify-center gap-2">
                                   <p className="text-center">
                                        {selectExcelFile.name}
                                   </p>
                                   <button
                                        onClick={() =>
                                             dispatch(setDprtExcelFile(null))
                                        }
                                        className="p-2 bg-gray-300 dark:bg-gray-900 rounded-lg"
                                   >
                                        <TbX />
                                   </button>
                              </div>
                         ) : (
                              <label
                                   htmlFor="file"
                                   className="cursor-pointer flex flex-col items-center justify-center gap-2 rounded-lg p-5 text-center w-full"
                              >
                                   <span className="text-gray-500 text-sm">
                                        Click to upload or drag & drop
                                   </span>
                                   <span className="text-gray-400 text-sm">
                                        Only .xls & .xlsx files allowed (Not
                                        more than 2MB)
                                   </span>
                                   <input
                                        type="file"
                                        id="file"
                                        accept=".xlsx, .xls, application/vnd.openxmlformats-officedocument.spreadsheetml.sheet, application/vnd.ms-excel"
                                        className="hidden"
                                        onChange={(event) => {
                                             const file =
                                                  event.target.files?.[0];

                                             if (file) {
                                                  const validFormats = [
                                                       "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                                                       "application/vnd.ms-excel",
                                                  ];

                                                  if (
                                                       validFormats.includes(
                                                            file.type
                                                       )
                                                  ) {
                                                       handleSelectedExcelFile(
                                                            file
                                                       );
                                                  } else {
                                                       toast.warning(
                                                            "Only Excel files (.xls, .xlsx) are allowed!"
                                                       );
                                                       event.target.value = "";
                                                  }
                                             } else {
                                                  console.log(
                                                       "No file selected"
                                                  );
                                             }
                                        }}
                                   />
                              </label>
                         )}
                    </div>
                    <div className="flex justify-center w-full mt-5">
                         <a
                              href={`/sample-files/department_sample.xlsx`}
                              download
                         >
                              <AppButton primary>
                                   <TbDownload />
                                   Download sample file
                              </AppButton>
                         </a>
                    </div>
               </AppModal>

               {departments && (
                    <AppModal
                         saveLoader={false}
                         modalSize="md"
                         btnTitle="Export"
                         isOpen={exportModalOpen}
                         onClose={() => setExportModalOpen(false)}
                         modalAction={() => {
                              exportJsonToExcel({
                                   data: departments,
                                   fileName: `${
                                        import.meta.env.VITE_COMPANY_DOMAIN
                                   }-departments`,
                              });
                         }}
                         modalTitle="Export Departments to excel?"
                    >
                         <h6>
                              You are exporting all the departments to excel
                              sheet
                         </h6>
                    </AppModal>
               )}
          </div>
     );
};
