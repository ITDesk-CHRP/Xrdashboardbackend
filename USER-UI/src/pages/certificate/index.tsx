import {
  AppButton,
  AppLoader,
  AppModal,
  AppTable,
  PageTitle,
} from "../../component";
import { useSearchParams } from "react-router-dom";
import { FC, useEffect, useState } from "react";
import {
  handleAssignModal,
  handleCertificateAssignModal,
  handlePreviewModal,
  setAssignSelected,
  setCertificateId,
  useCertificateSlice,
} from "../../redux/slice";
import { useAppDispatch } from "../../redux/store.ts";
import { useLazyGetAllUserQuery } from "../../redux/api";
import { extractServerError } from "../../utils";
import { toast } from "react-toastify";
import { IUserProps } from "../../interface";

export const CertificatePage = () => {
  const [params] = useSearchParams();
  const certificateType: "event" | "module" = params
    .get("certificateType")
    ?.replace("-", " ") as "event" | "module";
  const [
    GetEmployees,
    {
      data: employees,
      isLoading: isEmployeeLoading,
      isError: isEmployeeError,
      error: employeeError,
    },
  ] = useLazyGetAllUserQuery({});
  const { certificateAssignModal } = useCertificateSlice();

  useEffect(() => {
    if (isEmployeeError && employeeError) {
      const errData = extractServerError(employeeError);
      if (errData && !errData.IsSuccess) {
        toast.error(`Sign-in failed: ${errData.ResponseCode}`);
        console.error("Sign-in Error:", errData);
      }
    }
  }, [isEmployeeError, employeeError]);

  useEffect(() => {
    if (certificateAssignModal) {
      (async () => {
        await GetEmployees({ userType: "EMPLOYEE" });
      })();
    }
  }, [certificateAssignModal, GetEmployees]);

  return (
    <div>
      <PageTitle
        title={`${
          !certificateType ? "Add Logo for" : certificateType
        } Certificate`}
      />
      {!certificateType && <CertificateLogoComponent />}
      {certificateType && (
        <CertificateTypeComponent
          listLoader={isEmployeeLoading}
          employeeList={(employees?.data as IUserProps[]) ?? []}
          certificateType={certificateType}
        />
      )}
    </div>
  );
};

const CertificateLogoComponent = () => {
  const [file, setFile] = useState<File | null>(null);
  const [preview, setPreview] = useState<string | null>(null);

  const handleFileChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    const selectedFile = e.target.files?.[0] || null;
    setFile(selectedFile);

    if (selectedFile) {
      const reader = new FileReader();
      reader.onload = (event) => setPreview(event.target?.result as string);
      reader.readAsDataURL(selectedFile);
    } else {
      setPreview(null);
    }
  };

  const handleClear = () => {
    setFile(null);
    setPreview(null);
  };

  return (
    <div className="flex items-center flex-col justify-center mx-auto w-1/2">
      <p>
        Your logo will appear on the employee's certificate and the event
        completion page.
      </p>

      {!preview && (
        <div className="rounded-lg w-full py-10 my-4 border-2 border-dashed flex items-center justify-center border-primary-500 p-4">
          <input
            onChange={handleFileChange}
            accept="image/jpeg, image/png"
            className="file:bg-primary-500 file:outline-none file:text-white file:border-none file:p-2 file:rounded-lg"
            type="file"
          />
        </div>
      )}

      {preview && (
        <div className="my-4 w-full rounded-lg border border-gray-300 overflow-hidden">
          <img
            src={preview}
            alt="Selected Logo"
            className="w-full object-contain max-h-40"
          />
        </div>
      )}

      <div className="w-full flex justify-end items-center gap-3">
        <AppButton danger onClick={handleClear} disabled={!file}>
          Clear
        </AppButton>
        <AppButton primary disabled={!file}>
          Upload
        </AppButton>
      </div>
    </div>
  );
};

interface CertificateTypeComponentProps {
  certificateType: "event" | "module";
  employeeList: IUserProps[];
  listLoader: boolean;
}

const CertificateTypeComponent: FC<CertificateTypeComponentProps> = ({
  certificateType,
  employeeList,
  listLoader,
}) => {
  const {
    previewModal,
    certificateAssignModal,
    selectedEmployees,
    assignModal,
  } = useCertificateSlice();
  const dispatch = useAppDispatch();

  return (
    <div className="grid grid-cols-12 gap-5 mt-5">
      <div className="group relative col-span-12 xl:col-span-6 lg:col-span-6 md:col-span-12 p-5">
        <div className="-z-10 rounded-lg">
          <img
            src="/certificate.jpeg"
            alt=""
            className="rounded-lg"
            width="100%"
          />
        </div>
        <div className="rounded-lg p-5 bg-gray-900 z-10 h-full w-full absolute top-0 left-0 group-hover:visible invisible bg-opacity-50 gap-5 flex flex-col justify-center items-center">
          <h6 className="text-white text-2xl uppercase font-Montserrat">
            {certificateType} Certificate Template
          </h6>

          <AppButton primary onClick={() => dispatch(handlePreviewModal(true))}>
            Preview certificate
          </AppButton>
        </div>
      </div>
      <AppModal
        closeBtnTitle="Close"
        modalSize="md"
        isOpen={previewModal}
        onClose={() => dispatch(handlePreviewModal(false))}
        modalAction={() => {
          dispatch(handlePreviewModal(false));
          dispatch(handleCertificateAssignModal(true));
          dispatch(setCertificateId("certificateId"));
        }}
        modalTitle={`${certificateType} Certificate Preview`}
      >
        <div className="flex justify-center items-center">
          <img src="/certificate.jpeg" alt="" className="rounded-lg w-[60%]" />
        </div>
      </AppModal>
      <AppModal
        btnTitle={
          selectedEmployees
            ? `Assign certificates to ${selectedEmployees.firstName}`
            : `Assign`
        }
        isOpen={certificateAssignModal}
        onClose={() => dispatch(handleCertificateAssignModal(false))}
        modalAction={() => {
          dispatch(handleCertificateAssignModal(false));
          dispatch(handleAssignModal(true));
        }}
        modalTitle="Assign Certificate to Employees"
      >
        <div>
          {listLoader && <AppLoader />}
          {!listLoader && (
            <AppTable
              selection
              search={{
                searchAction: () => null,
                currentValue: "",
              }}
              data={employeeList || []}
              columns={[
                {
                  accessorKey: "employeeCode",
                  header: "employee code",
                },
                {
                  accessorKey: "firstName",
                  header: "Name",
                  cell: ({ row }) => {
                    return (
                      <p>
                        {(row.original as IUserProps).firstName}{" "}
                        {(row.original as IUserProps).lastName}
                      </p>
                    );
                  },
                },
                {
                  accessorKey: "designation",
                },
                { accessorKey: "department" },
              ]}
            />
          )}
        </div>
      </AppModal>
      {selectedEmployees && (
        <AppModal
          closeBtnTitle="Close"
          modalSize="sm"
          btnTitle="Submit"
          isOpen={assignModal}
          onClose={() => {
            dispatch(setAssignSelected(null));
            dispatch(handleAssignModal(false));
          }}
          modalAction={() => {
            console.log(selectedEmployees);
            toast.success(`Certificate assigned successfully for employees`);
            dispatch(setAssignSelected(null));
            dispatch(handleAssignModal(false));
          }}
          modalTitle={`Found ${selectedEmployees} selected employees`}
        >
          <div className="space-y-5 h-[50vh] overflow-y-scroll hideScrollbar">
            <div>
              <h6 className="text-primary-500">
                {selectedEmployees?.employeeCode}
              </h6>
              <p>
                {selectedEmployees?.firstName} {selectedEmployees?.lastName}
              </p>
            </div>
          </div>
        </AppModal>
      )}
    </div>
  );
};
