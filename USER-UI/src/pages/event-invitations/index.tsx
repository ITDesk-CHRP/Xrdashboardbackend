import { useEffect, useMemo, useState } from "react";
import { useNavigate, useSearchParams } from "react-router-dom";
import {
  IDepartmentProps,
  IDesignationProps,
  IUserProps,
  userType,
} from "../../interface";
import { AiOutlineClose } from "react-icons/ai";
import { ColumnDef } from "@tanstack/react-table";
import { employeesData } from "../../data/participants.tsx";
import {
  useGetAllDepartmentQuery,
  useGetAllDesignationsQuery,
  useInviteEmployeeToEventMutation,
  useLazyGetAllUserQuery,
} from "../../redux/api";
import { useAppDispatch } from "../../redux/store.ts";
import {
  setInvitedEmployees,
  setSelectedEmployees,
  useAppSlice,
  useEventSlice,
} from "../../redux/slice";
import { decodeToken, extractServerError } from "../../utils";
import { toast } from "react-toastify";
import {
  AppButton,
  AppComboBox,
  AppInput,
  AppTable,
  EmptyComponent,
  PageTitle,
} from "../../component";
import { TbSearch } from "react-icons/tb";

export const EventInvitationsPage = () => {
  const [searchInput, setSearchInput] = useState<string>("");
  const [selection, setSelection] = useState<{
    designation: string;
    department: string;
  }>({
    department: "",
    designation: "",
  });
  const [params] = useSearchParams();
  const eventId = params.get("eventId");
  const navigate = useNavigate();
  const { data: designations } = useGetAllDesignationsQuery({});
  const { data: departments } = useGetAllDepartmentQuery({});
  const dispatch = useAppDispatch();
  const { appSession } = useAppSlice();
  const decodedToken = decodeToken(appSession as string);
  const {
    invitation: { employeeData, selectedEmployees },
  } = useEventSlice();
  const [Employees, { data, isSuccess }] = useLazyGetAllUserQuery();
  const [
    InviteEmployee,
    {
      isError: isInviteError,
      error: inviteError,
      data: inviteData,
      isSuccess: isInviteSuccess,
      isLoading: isInviteLoading,
    },
  ] = useInviteEmployeeToEventMutation();

  const userSearchParams: {
    searchValue?: string;
    userType: userType;
    SortColumn?: string;
    SearchValue?: string;
    DepartmentId?: string;
    DesignationId?: string;
  } = useMemo(() => {
    return {
      userType: "EMPLOYEE" as userType,
      searchValue: searchInput,
      DepartmentId: selection.department,
      DesignationId: selection.designation,
    };
  }, [searchInput, selection.department, selection.designation]);

  useEffect(() => {
    if (isInviteError && inviteError) {
      const errData = extractServerError(inviteError);
      if (errData && !errData.IsSuccess) {
        toast.error(`Invite failed: ${errData.ResponseCode}`);
      }
    }
  }, [isInviteError, inviteError]);

  useEffect(() => {
    if (isInviteSuccess) {
      toast.success((inviteData.data as { eventTitle: string }).eventTitle);
      navigate(`/event-details?eventId=${eventId}`, { replace: true });
    }
  }, [isInviteSuccess, inviteData, navigate, eventId]);

  useEffect(() => {
    if (
      isSuccess ||
      selection.designation ||
      selection.designation ||
      searchInput
    ) {
      dispatch(setInvitedEmployees(data?.data as IUserProps[]));
    } else {
      (async () => {
        await Employees({
          userType: "EMPLOYEE",
          DepartmentId: userSearchParams.DepartmentId,
          DesignationId: userSearchParams.DesignationId,
          SearchValue: userSearchParams.searchValue,
          SortColumn: "All",
          SearchColumn: "All",
        });
      })();
    }
  }, [
    data?.data,
    dispatch,
    isSuccess,
    selection,
    Employees,
    userSearchParams,
    searchInput,
  ]);

  useEffect(() => {
    (async () => {
      await Employees({
        userType: "EMPLOYEE",
        DepartmentId: userSearchParams.DepartmentId,
        DesignationId: userSearchParams.DesignationId,
        SearchValue: userSearchParams.searchValue,
        SortColumn: "All",
        SearchColumn: "All",
      });
    })();
  }, [Employees, searchInput, selection, userSearchParams]);

  useEffect(() => {
    if (!eventId) {
      navigate("/events", { replace: true });
    }
  }, [eventId, navigate]);

  const employeeDataColumns: ColumnDef<IUserProps>[] = [
    {
      accessorKey: "userLoginId",
      header: "employee id",
      meta: {
        className: "text-gray-500 w-[5%]",
      },
    },
    {
      accessorKey: "firstName",
      meta: {
        className: "w-[40%] font-semibold",
      },
      cell: ({ row }) => {
        return (
          <p>
            {row.original.firstName} {row.original.lastName}
          </p>
        );
      },
    },
    {
      accessorKey: "designation",
      meta: {},
    },
    {
      accessorKey: "department",
      meta: {},
    },
  ];

  const handleSubmit = async () => {
    if (!selectedEmployees.length || eventId === "") return;

    const eventInvite = selectedEmployees
      .filter(() => eventId !== null) // Ensure eventId is not null
      .map((e: IUserProps) => ({
        eventOnlineId: eventId as string,
        employeeOnlineId: e.userLoginId,
        inviteStatus: "yes",
        inviteMode: "mobile",
        inviteDate: new Date().toISOString(),
        createdBy: decodedToken?.UserId,
        createdOn: new Date().toISOString(),
        sessionId: decodedToken?.SessionId,
      }));

    await InviteEmployee({
      eventInvite: eventInvite,
    });
  };

  return (
    <div>
      <div className="container space-y-5 mx-auto p-5 bg-white rounded-lg border-slate-200">
        <PageTitle title={`Invite Participants`} />
        <div className="space-y-5">
          <div className="flex items-center gap-5">
            <AppComboBox
              value={selection.department}
              selection={(value) =>
                setSelection({
                  ...selection,
                  department: value,
                })
              }
              placeholder="Search Department"
              label="Department"
              options={(departments?.data ?? [])
                .flat()
                .map((d: IDepartmentProps) => ({
                  id: d.departmentUniqId,
                  name: d.departmentName,
                }))}
            />
            <AppComboBox
              value={selection.designation}
              placeholder="Search Designation"
              selection={(value) =>
                setSelection({
                  ...selection,
                  designation: value,
                })
              }
              label="Department"
              options={[
                {
                  name: "All",
                  id: "all",
                },
                ...(designations?.data ?? [])
                  .flat()
                  .map((d: IDesignationProps) => ({
                    id: d.designationUniqId as string,
                    name: d.designationName,
                  })),
              ]}
            />
          </div>

          <div className="space-y-0">
            <AppInput
              value={searchInput}
              onChange={(event) => setSearchInput(event.target.value)}
              Right={{
                Icon: TbSearch,
                onClick: () => null,
              }}
              type="search"
              placeholder="Search your employees"
            />
            <p className="text-xs text-right text-gray-500">
              You can search by employee name, aadhar card, employee id, or
              email
            </p>
          </div>
          {data?.data && (
            <div>
              <p className="text-right text-gray-500 text-sm">
                {selectedEmployees.length} Employee Selected
              </p>
              <AppTable
                selection
                SelectedRows={(selectedEmployees) => {
                  console.log("Selected Employees:", selectedEmployees); // Debugging

                  dispatch(
                    setSelectedEmployees(
                      selectedEmployees as unknown as IUserProps[]
                    )
                  );
                }}
                action={[
                  {
                    btnAction: () => {
                      setSearchInput("");
                      setSelection({
                        department: "",
                        designation: "",
                      });
                    },
                    btnTitle: "Clear All Filter",
                    Icon: AiOutlineClose,
                  },
                ]}
                columns={employeeDataColumns as ColumnDef<unknown>[]}
                data={employeeData}
              />
            </div>
          )}
          {!employeesData && <EmptyComponent />}
        </div>
        <div className="flex gap-5 justify-end">
          <AppButton onClick={() => navigate(-1)} muted>
            Invite Later
          </AppButton>
          <AppButton loading={isInviteLoading} onClick={handleSubmit} primary>
            Submit
          </AppButton>
        </div>
      </div>
    </div>
  );
};
