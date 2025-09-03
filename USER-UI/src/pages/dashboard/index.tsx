import { BiFilter, BiRefresh } from "react-icons/bi";
import {
     AppLoader,
     EmployeePerformance,
     GameTime,
     LanguagePreference,
     ModuleCompletion,
     OverviewCard,
     PageTitle,
     RetakeFrequency,
} from "../../component";
import { AiOutlineUser } from "react-icons/ai";
import { TbBuilding, TbCalendar, TbUserPlus, TbUsers } from "react-icons/tb";
import {
     averageTimeTrendData,
     distributionPieData,
     employeeBarChart,
     employeeLeaderboard,
     gameTimeDistributionData,
     languageByModuleData,
     languageDistributionPieData,
     moduleCompletionData,
     modulePercentageData,
     retakeCountData,
     retakeFrequencyData,
     totalCompletedModuleData,
} from "../../data/dashboard";
import {
     handleDashboardFilterModal,
     setOverviewCard,
     useAppSlice,
     useDashboardSlice,
} from "../../redux/slice";
import { useAppDispatch } from "../../redux/store";
import "react-date-picker/dist/DatePicker.css";
import "react-calendar/dist/Calendar.css";
import { useEffect, useMemo, useState } from "react";
import {
     useGetAllDepartmentQuery,
     useGetAllDesignationsQuery,
     useGetAllEventQuery,
     useGetAllUserQuery,
     useLazyGetAllCityQuery,
     useLazyGetAllStateQuery,
} from "../../redux/api";
import { FilterModal } from "../../component/common/modals";
import {
     ICityProps,
     IDepartmentProps,
     IDesignationProps,
     IStateProps,
} from "../../interface";
import { decodeToken } from "../../utils";

export const DashboardPage = () => {
     const { overviewCardContent } = useDashboardSlice();
     const dispatch = useAppDispatch();
     const { data: employee, isLoading: isEmployeeLoading } =
          useGetAllUserQuery({
               userType: "EMPLOYEE",
          });
     const { data: trainer, isLoading: isTrainerLoading } = useGetAllUserQuery({
          userType: "TRAINER",
     });
     const { data: department, isLoading: isDepartmentLoading } =
          useGetAllDepartmentQuery({});
     const { data: designation, isLoading: isDesignationLoading } =
          useGetAllDesignationsQuery({});
     const { data: event, isLoading: isEventLoading } = useGetAllEventQuery();
     const [GetStates, { data: states }] = useLazyGetAllStateQuery();
     const [GetCity, { data: cityData }] = useLazyGetAllCityQuery();

     const [state, setState] = useState<string>("");

     const { appSession } = useAppSlice();
     const decode: { role: string } = decodeToken(appSession as string) as {
          role: string;
     };

     const overviewCards = useMemo(
          () => [
               {
                    cardColor: "purple",
                    title: "Total Employees",
                    value: employee?.data.length ?? 0,
                    Icon: TbUsers,
                    path: "/employees?userType=EMPLOYEE",
               },
               {
                    cardColor: "cyan",
                    title: "Total Departments",
                    value: department?.data.length ?? 0,
                    Icon: TbBuilding,
                    path: "/departments",
               },
               {
                    cardColor: "yellow",
                    title: "Total designation",
                    value: designation?.data.length ?? 0,
                    Icon: TbCalendar,
                    path: "/designations",
               },
               {
                    cardColor: "teal",
                    title: "Total Events",
                    value: event?.data.length ?? 0,
                    Icon: TbUsers,
                    path: "/events",
               },
               {
                    cardColor: "teal",
                    title: "Total Trainers",
                    value: trainer?.data.length ?? 0,
                    Icon: TbUserPlus,
                    path: "/employees?userType=TRAINER",
               },
               {
                    cardColor: "pink",
                    title: "Training Hours",
                    value: 92,
                    Icon: TbBuilding,
                    path: "/",
               },
               {
                    cardColor: "purple",
                    title: "Total Trained Employees",
                    value: 92,
                    Icon: AiOutlineUser,
                    path: "/",
               },
               {
                    cardColor: "purple",
                    title: "Total Safety Modules",
                    value: 10,
                    Icon: AiOutlineUser,
                    path: "/",
               },
          ],
          [
               department?.data.length,
               designation?.data.length,
               employee?.data.length,
               trainer?.data.length,
               event?.data.length,
          ]
     );

     useEffect(() => {
          dispatch(setOverviewCard(overviewCards));
          (async () => {
               await GetStates();
          })();
     }, [dispatch, overviewCards, GetStates]);

     useEffect(() => {
          if (state !== "") {
               (async () => {
                    await GetCity({ StateName: state });
               })();
          }
     }, [state, GetCity]);

     return (
          <div>
               <PageTitle
                    title={`Welcome ${decode.role}`}
                    subTitle="Monitor employee performance, course progress, and key activities here."
                    rightActions={[
                         {
                              action: () =>
                                   dispatch(handleDashboardFilterModal(true)),
                              buttonTitle: "Filter",
                              Icon: BiFilter,
                              primary: true,
                         },
                         {
                              action: () => window.location.reload(),
                              buttonTitle: "Refresh",
                              Icon: BiRefresh,
                              primary: true,
                         },
                    ]}
               />

               {isEmployeeLoading ||
               isDepartmentLoading ||
               isDesignationLoading ||
               isTrainerLoading ||
               isEventLoading ? (
                    <AppLoader />
               ) : (
                    <div className="grid grid-cols-4 my-0 gap-8 mt-10">
                         {overviewCardContent &&
                              overviewCardContent?.map(
                                   ({ Icon, title, value, path }, i) => (
                                        <div
                                             key={i}
                                             className="xl:col-span-1 col-span-4"
                                        >
                                             <OverviewCard
                                                  Icon={Icon}
                                                  title={title}
                                                  value={value}
                                                  cardColor={"primary"}
                                                  path={path}
                                             />
                                        </div>
                                   )
                              )}
                    </div>
               )}

               <div className="space-y-10">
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
                    <RetakeFrequency
                         moduleName="retake-frequency"
                         retakeCount={retakeCountData.map((item) => ({
                              module: item.module,
                              retakeCount: item.retakeCount,
                         }))}
                         retakeFrequency={retakeFrequencyData.map((item) => ({
                              module: item.bin,
                              retakeCount: item.frequency,
                         }))}
                    />
                    <LanguagePreference
                         moduleName="language-frequency"
                         languagePreference={languageDistributionPieData.map(
                              ({ name, value }) => ({
                                   language: name as string,
                                   modules: value as number,
                              })
                         )}
                         languagePreferencePerModule={languageByModuleData}
                    />
                    <GameTime
                         moduleName="game-time"
                         averageTimeTrendData={averageTimeTrendData}
                         gameTimeDistributionData={gameTimeDistributionData}
                    />
               </div>
               {department && designation && event && (
                    <FilterModal
                         stateValue={state}
                         setState={setState}
                         departments={department?.data as IDepartmentProps[]}
                         designations={designation?.data as IDesignationProps[]}
                         city={(cityData?.data as ICityProps[]) || []}
                         state={(states?.data as IStateProps[]) || []}
                    />
               )}
          </div>
     );
};
