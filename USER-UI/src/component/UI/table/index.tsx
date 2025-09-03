import {
  ColumnDef,
  flexRender,
  getCoreRowModel,
  getPaginationRowModel,
  getSortedRowModel,
  RowSelectionState,
  SortingState,
  useReactTable,
} from "@tanstack/react-table";
import { FC, useEffect, useState } from "react";
import { AppButton } from "../button";
import { IconType } from "react-icons";
import { BiSearch } from "react-icons/bi";
import {
  AiOutlineSortAscending,
  AiOutlineSortDescending,
} from "react-icons/ai";
import clsx from "clsx";

export interface AppTableProps<T> {
  data: T[];
  columns: ColumnDef<T>[];
  action?: {
    btnAction: () => void;
    btnTitle: string;
    Icon: IconType;
  }[];
  search?: {
    searchAction: (value: string) => void;
    currentValue: string;
    searchPlaceholder?: string;
  };
  SelectedRows?: (rows: T[]) => void;
  selection?: boolean;
  hideNumbers?: boolean;
}

export const AppTable: FC<AppTableProps<unknown>> = ({
  columns,
  data,
  action,
  search,
  SelectedRows,
  selection,
  hideNumbers,
}) => {
  const [rowSelection, setRowSelection] = useState<RowSelectionState>({});
  const [sorting, setSorting] = useState<SortingState>([]);
  const [pagination, setPagination] = useState({ pageIndex: 0, pageSize: 10 });

  const table = useReactTable({
    data,
    columns,
    getCoreRowModel: getCoreRowModel(),
    getPaginationRowModel: getPaginationRowModel(),
    getSortedRowModel: getSortedRowModel(),
    onPaginationChange: setPagination,
    onRowSelectionChange: setRowSelection,
    onSortingChange: setSorting,
    sortDescFirst: true,
    state: {
      pagination,
      rowSelection,
      sorting,
    },
  });

  useEffect(() => {
    const selectedRows = table
      .getSelectedRowModel()
      .rows.map((row) => row.original);
    SelectedRows?.(selectedRows);
  }, [table, SelectedRows, rowSelection]);

  return (
    <div className="bg-white dark:bg-gray-800 p-5 rounded-lg space-y-5 overflow-hidden">
      <div className="flex flex-wrap justify-between items-center gap-5">
        {search && (
          <div className="flex px-2 border dark:border-gray-700 dark:bg-gray-900 flex-1 items-center rounded-lg min-w-[200px]">
            <BiSearch className="size-6" />
            <input
              value={search.currentValue}
              onChange={(e) => search.searchAction(e.target.value)}
              type="search"
              className="focus:outline-none placeholder:capitalize dark:bg-gray-900 p-2 w-full"
              placeholder={`Search ${search.searchPlaceholder ?? ""}`}
            />
          </div>
        )}
        <div className="flex flex-wrap justify-end w-full items-center gap-2.5">
          {action &&
            action.map(({ Icon, btnAction, btnTitle }, i) => (
              <AppButton key={i} primary Icon={Icon} onClick={btnAction}>
                {btnTitle}
              </AppButton>
            ))}
          {!hideNumbers && (
            <select
              className="border dark:bg-gray-900 rounded-lg p-2 border-primary-500"
              value={table.getState().pagination.pageSize}
              onChange={(e) => table.setPageSize(Number(e.target.value))}
            >
              {[10, 20, 30, 40, 50].map((pageSize) => (
                <option key={pageSize} value={pageSize}>
                  {pageSize}
                </option>
              ))}
            </select>
          )}
        </div>
      </div>
      <div className="overflow-x-auto hideScrollbar">
        <table className="w-full bg-white rounded-lg dark:bg-gray-900 dark:text-white table-auto min-w-[600px]">
          <thead>
            {table.getHeaderGroups().map((headerGroup) => (
              <tr
                key={headerGroup.id}
                className="bg-slate-100 dark:bg-slate-900 rounded-lg"
              >
                {selection && (
                  <th className="border dark:border-none p-3 uppercase text-xs font-semibold text-center">
                    <p>Select all</p>
                    <input
                      type="checkbox"
                      className="h-4 w-4"
                      checked={table.getIsAllRowsSelected()}
                      onChange={table.getToggleAllRowsSelectedHandler()}
                    />
                  </th>
                )}
                {headerGroup.headers.map((header) => (
                  <th
                    key={header.id}
                    className={clsx(
                      "dark:border-gray-700 p-3 text-left uppercase text-xs font-semibold cursor-pointer",
                      header.column.columnDef.header === "Action" &&
                        "flex justify-center items-center mt-3",
                      header.column.columnDef.header === "#" &&
                        "flex justify-center items-center h-full mt-3"
                    )}
                    onClick={header.column.getToggleSortingHandler()}
                  >
                    <div className="flex items-center gap-2">
                      {header.isPlaceholder
                        ? null
                        : flexRender(
                            header.column.columnDef.header,
                            header.getContext()
                          )}
                      {header.column.getIsSorted() === "asc" && (
                        <AiOutlineSortAscending />
                      )}
                      {header.column.getIsSorted() === "desc" && (
                        <AiOutlineSortDescending />
                      )}
                    </div>
                  </th>
                ))}
              </tr>
            ))}
          </thead>
          <tbody>
            {table.getRowModel().rows.map((row) => (
              <tr
                key={row.id}
                className="hover:bg-primary-50 hover:dark:bg-gray-800 dark:border-gray-700"
              >
                {selection && (
                  <td className="border p-2 text-sm text-center">
                    <input
                      type="checkbox"
                      className="h-4 w-4"
                      checked={row.getIsSelected()}
                      onChange={row.getToggleSelectedHandler()}
                    />
                  </td>
                )}
                {row.getVisibleCells().map((cell) => (
                  <td
                    key={cell.id}
                    className={clsx(
                      "border p-2 text-sm dark:border-gray-900 dark:text-white",
                      cell.column.columnDef.header === "Action" &&
                        "text-center",
                      cell.column.columnDef.header === "#" && "text-center"
                    )}
                  >
                    {flexRender(cell.column.columnDef.cell, cell.getContext())}
                  </td>
                ))}
              </tr>
            ))}
          </tbody>
        </table>
      </div>
      <div className="flex justify-between items-center p-3">
        <button
          className="p-2 border rounded-lg dark:bg-gray-900 disabled:opacity-50"
          onClick={() => table.previousPage()}
          disabled={!table.getCanPreviousPage()}
        >
          Previous
        </button>

        <div>
          Page{" "}
          <strong>
            {table.getState().pagination.pageIndex + 1} of{" "}
            {table.getPageCount()}
          </strong>
        </div>

        <button
          className="p-2 border rounded-lg dark:bg-gray-900 disabled:opacity-50"
          onClick={() => table.nextPage()}
          disabled={!table.getCanNextPage()}
        >
          Next
        </button>
      </div>
    </div>
  );
};
