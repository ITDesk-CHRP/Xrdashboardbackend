import { useEffect, useMemo, useState } from "react";
import { TbUsers, TbBuilding, TbCalendar, TbFilter } from "react-icons/tb";
import {
  EmployeePerformance,
  ModuleCompletion,
  OverviewCard,
  PageTitle,
} from "../../component";
import {
  distributionPieData,
  employeeBarChart,
  employeeLeaderboard,
  moduleCompletionData,
  modulePercentageData,
  totalCompletedModuleData,
} from "../../data/dashboard";
import { FilterModal } from "../../component/common/modals";
import { handleDashboardFilterModal } from "../../redux/slice";
import { useAppDispatch } from "../../redux/store";
import {
  useGetAllDepartmentQuery,
  useGetAllDesignationsQuery,
  useLazyGetAllCityQuery,
  useLazyGetAllStateQuery,
} from "../../redux/api";
import {
  ICityProps,
  IDepartmentProps,
  IDesignationProps,
  IStateProps,
} from "../../interface";

export const ModuleAnalysisPage = () => {
  const dispatch = useAppDispatch();
  const [GetStates, { data: states }] = useLazyGetAllStateQuery();
  const [GetCity, { data: cityData }] = useLazyGetAllCityQuery();
  const { data: department } = useGetAllDepartmentQuery({});
  const { data: designation } = useGetAllDesignationsQuery({});

  const [state, setState] = useState<string>("");

  useEffect(() => {
    (async () => {
      await GetStates();
    })();
  }, [GetStates]);

  useEffect(() => {
    if (state !== "") {
      (async () => {
        await GetCity({ StateName: state });
      })();
    }
  }, [state, GetCity]);

  const overviewCards = useMemo(
    () => [
      {
        cardColor: "purple",
        title: "Total Trained Employees",
        value: 0,
        Icon: TbUsers,
        path: "/employees?userType=EMPLOYEE",
      },
      {
        cardColor: "cyan",
        title: "Total Passed Employees",
        value: 0,
        Icon: TbBuilding,
        path: "/departments",
      },
      {
        cardColor: "yellow",
        title: "Total Trainig Hours",
        value: 0,
        Icon: TbCalendar,
        path: "/designations",
      },
      {
        cardColor: "teal",
        title: "Attained",
        value: 0,
        Icon: TbUsers,
        path: "/events",
      },
    ],
    []
  );
  return (
    <div className="space-y-5">
      <PageTitle
        title="Module Analysis"
        rightActions={[
          {
            action: () => dispatch(handleDashboardFilterModal(true)),
            buttonTitle: "Filter",
            primary: true,
            Icon: TbFilter,
          },
        ]}
      />
      <div className="grid grid-cols-4 my-5 gap-8 pb-10 border-b border-gray-900">
        {overviewCards &&
          overviewCards?.map(({ Icon, cardColor, title, value, path }, i) => (
            <div key={i} className="xl:col-span-1 col-span-4">
              <OverviewCard
                Icon={Icon}
                title={title}
                value={value}
                cardColor={
                  cardColor as unknown as
                    | "purple"
                    | "cyan"
                    | "yellow"
                    | "teal"
                    | "pink"
                    | "red"
                    | "blue"
                    | "green"
                    | "gray"
                    | "indigo"
                }
                path={path}
              />
            </div>
          ))}
      </div>
      <EmployeePerformance
        moduleName="employee-preferance"
        distributionPieData={distributionPieData}
        employeeBarData={employeeBarChart}
        employeeLeaderboard={employeeLeaderboard}
      />
      <ModuleCompletion
        moduleName="module-completion"
        modulePercentage={modulePercentageData.map((item) => ({
          name: item.moduleName,
          value: item.percentage,
        }))}
        moduleCompleted={moduleCompletionData}
        moduleCompletion={moduleCompletionData.map((item) => ({
          date: item.module,
          completed: item.completed,
          name: item.module,
          score: item.completed,
        }))}
        totalCompletedModule={totalCompletedModuleData}
      />
      <FilterModal
        hideModule
        departments={(department?.data as IDepartmentProps[]) || []}
        designations={(designation?.data as IDesignationProps[]) || []}
        city={(cityData?.data as ICityProps[]) || []}
        state={(states?.data as IStateProps[]) || []}
        stateValue={state}
        setState={setState}
      />
    </div>
  );
};
