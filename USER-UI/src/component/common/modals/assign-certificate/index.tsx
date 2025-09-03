import { AppModal } from "../../modal";
import {
  handleCertAssignModal,
  useEmployeeSlice,
} from "../../../../redux/slice";
import { useAppDispatch } from "../../../../redux/store.ts";
import { AppButton, AppTable } from "../../../UI";
import { ColumnDef } from "@tanstack/react-table";
import { FC, useRef } from "react";
import { useReactToPrint } from "react-to-print";
import { AppLoader } from "../../loader/index.tsx";
import { IResultProps } from "../../../../interface/result.interface.ts";
import moment from "moment";

export interface AssignCertificateModalProps {
  loading: boolean;
  result: IResultProps;
}

export const AssignCertificateModal: FC<AssignCertificateModalProps> = ({
  loading,
  result,
}) => {
  const { assignModal } = useEmployeeSlice();
  const dispatch = useAppDispatch();
  const printRef = useRef<HTMLDivElement>(null);

  console.log(result);

  // Print handler
  const handlePrint = useReactToPrint({
    contentRef: printRef,
    bodyClass: "visible",
    onPrintError: (error) => console.error("Print error:", error), // Debugging
    documentTitle: "Enter Name",
  });

  const rows: IResultProps[] = [
    {
      ...result,
    },
  ];
  const columns: ColumnDef<IResultProps>[] = [
    {
      accessorKey: "serialNo",
      header: "SL No",
      cell: (row) => {
        return <p>{row.row.index + 1}</p>;
      },
    },
    {
      accessorKey: "resultDetailLog.moduleName",
      header: "Module Name",
    },
    {
      accessorKey: "resultDetailLog.result",
      header: "Result",
      cell: ({ row }) => {
        return (
          <p className="uppercase text-sm">
            {row.original.resultDetailLog.result.replace("_", " ")}
          </p>
        );
      },
    },
    {
      accessorKey: "action",
      cell: () => {
        return (
          <div>
            <AppButton
              primary
              onClick={() => {
                handlePrint();
              }}
            >
              Print
            </AppButton>
          </div>
        );
      },
    },
  ];
  return (
    <>
      <AppModal
        btnTitle="Assign"
        modalSize="lg"
        titleCentered
        isOpen={assignModal}
        onClose={() => dispatch(handleCertAssignModal(false))}
        modalAction={() => null}
        modalTitle="Issue Certificate to employee"
      >
        {!loading && (
          <AppTable data={rows} columns={columns as ColumnDef<unknown>[]} />
        )}
        {loading && <AppLoader />}
        <div ref={printRef} className="hidden print:block relative">
          <img src="/certificate.jpeg" alt="" />
          <div className="absolute top-[57%] left-[45%]">
            <p className="text-2xl text-gray-500 capitalize">
              {result.resultDetailLog?.employeeName}
            </p>
          </div>
          <div className="absolute top-[58%] right-[5%]">
            <p className="text-lg text-gray-500">
              {result.resultDetailLog?.employeeId}
            </p>
          </div>
          <div className="absolute bottom-[29.5%] left-[19%]">
            <p className="text-2xl text-gray-500">
              {result.resultDetailLog?.orgName}
            </p>
          </div>
          <div className="absolute bottom-[21%] left-[50.5%]">
            <p className="text-2xl text-gray-500">
              {result.resultDetailLog?.totalModule}
            </p>
          </div>
          <div className="absolute bottom-[29.5%] right-[7%]">
            <p className="text-2xl text-gray-500">
              {result.resultDetailLog?.moduleName}
            </p>
          </div>
          <div className="absolute bottom-[21%] right-[37%]">
            <p className="text-2xl text-gray-500">{result.score}</p>
          </div>
          <div className="absolute bottom-[4.8%] left-[13%]">
            <p className="text-lg text-gray-500">
              {moment().format("DD-MM-YYYY")}
            </p>
          </div>
        </div>
      </AppModal>
    </>
  );
};
