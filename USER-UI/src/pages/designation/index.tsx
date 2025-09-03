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
     useCreateDesignationMutation,
     useEditDesignationMutation,
     useGetAllDesignationsQuery,
     useUploadDesignationExcelMutation,
} from "../../redux/api";
import {
     decodeToken,
     exportJsonToExcel,
     extractServerError,
} from "../../utils";
import {
     designationInitialInputs,
     handleDsgnFileUploadModal,
     handleNewDesignationModal,
     setAppError,
     setAppSuccess,
     setDesignation,
     setDesignationInput,
     setDesignationSearchInput,
     setDsgnExcelFile,
     useAppSlice,
     useDesignationSlice,
} from "../../redux/slice";
import { useAppDispatch } from "../../redux/store";
import { IDesignationProps } from "../../interface";
import { ColumnDef } from "@tanstack/react-table";
import { BiEdit, BiPlus } from "react-icons/bi";
import { TbDownload, TbFileImport, TbTableExport, TbX } from "react-icons/tb";
import { toast } from "react-toastify";

export const DesignationPage = () => {
     const [exportModalOpen, setExportModalOpen] = useState<boolean>(false);
     const {
          designation,
          newDesignationModal,
          designationInputs,
          designationSearchInput,
          fileUploadModal,
          selectExcelFile,
     } = useDesignationSlice();
     const { data, isError, error, isLoading, isSuccess } =
          useGetAllDesignationsQuery({ SearchValue: designationSearchInput });
     const [
          New,
          {
               isLoading: isNewLoading,
               isError: isNewError,
               error: newError,
               isSuccess: isNewSuccess,
               data: newData,
          },
     ] = useCreateDesignationMutation();

     const [
          Edit,
          {
               isLoading: isEditLoading,
               isError: isEditError,
               error: editError,
               isSuccess: isEditSuccess,
               data: editData,
          },
     ] = useEditDesignationMutation();
     const [
          UploadExcel,
          {
               isLoading: isUploadLoading,
               isError: isUploadError,
               error: uploadError,
               data: uploadData,
               isSuccess: isUploadSuccess,
          },
     ] = useUploadDesignationExcelMutation();

     const { appSession } = useAppSlice();
     const decodedToken = decodeToken(appSession as string);
     const dispatch = useAppDispatch();

     useEffect(() => {
          if (isSuccess || designationSearchInput) {
               dispatch(setDesignation(data?.data as IDesignationProps[]));
          }
     }, [isSuccess, dispatch, data?.data, designationSearchInput]);

     useEffect(() => {
          if (isUploadSuccess) {
               dispatch(setAppSuccess(uploadData?.responseMessages));
          }
     }, [isUploadSuccess, dispatch, uploadData?.responseMessages]);

     useEffect(() => {
          if (isUploadError && uploadError) {
               const errData = extractServerError(uploadError);
               if (errData && !errData.IsSuccess) {
                    dispatch(setAppError(errData.ResponseCode));
               }
          }
     }, [isUploadError, uploadError, dispatch]);

     useEffect(() => {
          if (isError && error) {
               const errData = extractServerError(error);
               if (errData && !errData.IsSuccess) {
                    dispatch(setAppError(errData.ResponseCode));
               }
          }
     }, [isError, error, dispatch]);

     useEffect(() => {
          if (isNewError && newError) {
               const errData = extractServerError(newError);
               if (errData && !errData.IsSuccess) {
                    dispatch(setAppError(errData.ResponseCode));
               }
          }
     }, [isNewError, newError, dispatch]);

     useEffect(() => {
          if (isEditError && editError) {
               const errData = extractServerError(editError);
               if (errData) {
                    errData.ResponseDetails?.map((error) => {
                         dispatch(setAppError(error.Message));
                    });
               }
          }
     }, [isEditError, editError, dispatch]);

     useEffect(() => {
          if (isNewSuccess) {
               dispatch(setAppSuccess(newData?.responseMessages as string));
               dispatch(handleNewDesignationModal(false));
               dispatch(setDesignationInput(designationInitialInputs));
          }
     }, [isNewSuccess, newData?.responseMessages, dispatch]);

     useEffect(() => {
          if (isEditSuccess) {
               dispatch(setAppSuccess(editData?.responseMessages as string));
               dispatch(handleNewDesignationModal(false));
               dispatch(setDesignationInput(designationInitialInputs));
          }
     }, [isEditSuccess, editData?.responseMessages, dispatch]);

     const columns: ColumnDef<IDesignationProps>[] = [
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
               header: "Designation Name",
               accessorKey: "designationName",
               cell: ({ row }) => {
                    return (
                         <p className="capitalize">
                              {row.original.designationName}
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
                                        console.log(row.original);
                                        dispatch(
                                             setDesignationInput({
                                                  createdBy:
                                                       row.original.createdBy,
                                                  designationUniqId: row
                                                       .original
                                                       .designationUniqId as string,
                                                  designationName:
                                                       row.original
                                                            .designationName,
                                                  sessionId:
                                                       decodedToken?.SessionId as string,
                                             })
                                        );
                                        dispatch(
                                             handleNewDesignationModal(true)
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

     const handleSubmit = async () => {
          if (designationInputs === designationInitialInputs) {
               dispatch(setAppError("Designation name is required"));
          } else {
               console.log(designationInputs);
               if (designationInputs.designationUniqId) {
                    await Edit({
                         designationUniqId: designationInputs.designationUniqId,
                         designationName: designationInputs.designationName,
                         modifiedBy: decodedToken?.UserId as string,
                         sessionId: decodedToken?.SessionId as string,
                    });
               } else {
                    await New({
                         designationName: designationInputs.designationName,
                         createdBy: decodedToken?.UserId as string,
                         sessionId: decodedToken?.SessionId as string,
                    });
               }
          }
     };

     const handleSelectedExcelFile = (file: File) => {
          if (!file) {
               dispatch(setAppError("Please select a excel file"));
          } else dispatch(setDsgnExcelFile(file as unknown as File));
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
               <PageTitle title="Manage Designations" titleCentered />
               {isLoading && <AppLoader />}
               {!isLoading && !designation && !data?.data.length && (
                    <EmptyComponent
                         newAction={() => {
                              dispatch(handleNewDesignationModal(true));
                         }}
                         title="No designation found"
                    />
               )}
               {designation && (
                    <AppTable
                         search={{
                              searchPlaceholder: "Designations",
                              currentValue: designationSearchInput,
                              searchAction: (prop) =>
                                   dispatch(setDesignationSearchInput(prop)),
                         }}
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
                                             handleDsgnFileUploadModal(true)
                                        );
                                   },
                                   btnTitle: "Import",
                                   Icon: TbFileImport,
                              },
                              {
                                   btnAction: () =>
                                        dispatch(
                                             handleNewDesignationModal(true)
                                        ),
                                   btnTitle: "Add Designation",
                                   Icon: BiPlus,
                              },
                         ]}
                         data={designation.filter((item) =>
                              item.designationName
                                   .toLowerCase()
                                   .includes(
                                        designationSearchInput.toLowerCase()
                                   )
                         )}
                         columns={columns as ColumnDef<unknown>[]}
                    />
               )}
               <AppModal
                    saveLoader={isNewLoading || isEditLoading}
                    modalSize="sm"
                    btnTitle="Save"
                    modalTitle="Add Designation"
                    modalAction={handleSubmit}
                    isOpen={newDesignationModal}
                    onClose={() => {
                         dispatch(handleNewDesignationModal(false));
                         dispatch(
                              setDesignationInput(designationInitialInputs)
                         );
                    }}
               >
                    <div>
                         <AppInput
                              placeholder="e.g HR"
                              value={designationInputs.designationName}
                              onChange={(e) => {
                                   dispatch(
                                        setDesignationInput({
                                             ...designationInputs,
                                             designationName: e.target.value,
                                        })
                                   );
                              }}
                              label="Designation name"
                         />
                    </div>
               </AppModal>
               <AppModal
                    saveLoader={isUploadLoading}
                    isOpen={fileUploadModal}
                    onClose={() => {
                         dispatch(handleDsgnFileUploadModal(false));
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
                                             dispatch(setDsgnExcelFile(null))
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
                              href={`/sample-files/designation_sample.xlsx`}
                              download
                         >
                              <AppButton primary>
                                   <TbDownload />
                                   Download sample file
                              </AppButton>
                         </a>
                    </div>
               </AppModal>
               {designation && (
                    <AppModal
                         saveLoader={false}
                         modalSize="md"
                         btnTitle="Export"
                         isOpen={exportModalOpen}
                         onClose={() => setExportModalOpen(false)}
                         modalAction={() => {
                              exportJsonToExcel({
                                   data: designation,
                                   fileName: `${
                                        import.meta.env.VITE_COMPANY_DOMAIN
                                   }-designation`,
                              });
                         }}
                         modalTitle="Export designations to excel?"
                    >
                         <h6>
                              You are exporting all the designation to excel
                              sheet
                         </h6>
                    </AppModal>
               )}
          </div>
     );
};
