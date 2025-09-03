import { FC } from "react";
import {
  handleFileUploadModal,
  setExcelFile,
  useEmployeeSlice,
} from "../../../../redux/slice";
import { useAppDispatch } from "../../../../redux/store";
import { AppModal } from "../../modal";
import { TbDownload, TbX } from "react-icons/tb";
import { toast } from "react-toastify";
import { AppButton } from "../../../UI";

export interface EmployeeExcelModalProps {
  isUploadLoading: boolean;
  handleFileUpload: () => void;
  handleSelectedExcelFile: (file: File) => void;
}

export const EmployeeExcelModal: FC<EmployeeExcelModalProps> = ({
  isUploadLoading,
  handleFileUpload,
  handleSelectedExcelFile,
}) => {
  const { fileUploadModal, selectExcelFile } = useEmployeeSlice();
  const dispatch = useAppDispatch();

  return (
    <AppModal
      saveLoader={isUploadLoading}
      isOpen={fileUploadModal}
      onClose={() => {
        dispatch(handleFileUploadModal(false));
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
            <p className="text-center">{selectExcelFile.name}</p>
            <button
              onClick={() => dispatch(setExcelFile(null))}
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
              Only .xls & .xlsx files allowed (Not more than 2MB)
            </span>
            <input
              type="file"
              id="file"
              accept=".xlsx, .xls, application/vnd.openxmlformats-officedocument.spreadsheetml.sheet, application/vnd.ms-excel"
              className="hidden"
              onChange={(event) => {
                const file = event.target.files?.[0];

                if (file) {
                  const validFormats = [
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    "application/vnd.ms-excel",
                  ];

                  if (validFormats.includes(file.type)) {
                    handleSelectedExcelFile(file);
                  } else {
                    toast.warning(
                      "Only Excel files (.xls, .xlsx) are allowed!"
                    );
                    event.target.value = "";
                  }
                } else {
                  console.log("No file selected");
                }
              }}
            />
          </label>
        )}
      </div>
      <div className="flex justify-center w-full mt-5">
        <a href={`/sample-files/employee_sample.xlsx`} download>
          <AppButton primary>
            <TbDownload />
            Download sample file
          </AppButton>
        </a>
      </div>
    </AppModal>
  );
};
