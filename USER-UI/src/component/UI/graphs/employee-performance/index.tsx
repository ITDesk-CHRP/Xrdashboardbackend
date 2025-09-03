import { FC } from "react";
import { PageTitle } from "../../../common";
import { GraphContainer } from "../container";
import { EmployeeBarGraph } from "../employee-bar";
import { DistributionPieGraph } from "../distribution-pie";
import { EmployeeLeaderboard } from "../employee-leaderboard";

export interface IEmployeePerformanceProps {
     employeeBarData: {
          employeeName: string;
          score: number;
     }[];
     distributionPieData: {
          name: string;
          value: number;
     }[];
     employeeLeaderboard: {
          name: string;
          employeeId: string;
          rank: number;
          points: number;
     }[];
     moduleName: string;
}

export const EmployeePerformance: FC<IEmployeePerformanceProps> = ({
     employeeBarData,
     distributionPieData,
     employeeLeaderboard,
}) => {
     return (
          <div className="mt-5">
               <div className="grid mt-0 grid-cols-12 md:grid-cols-12 gap-5 xl:grid-cols-12">
                    <div className="col-span-12 md:col-span-12 xl:col-span-12 lg:col-span-12">
                         <EmployeeLeaderboard data={employeeLeaderboard} />
                    </div>
                    <div className="col-span-12 md:col-span-12 xl:col-span-12 lg:col-span-12 mt-5">
                         <PageTitle title="Performance Insights" />
                    </div>
                    <div className="col-span-12 md:col-span-8 xl:col-span-8 lg:col-span-8">
                         <GraphContainer title="Employee Score Summary">
                              <EmployeeBarGraph
                                   barDataKey={[
                                        {
                                             dataKey: "score",
                                             graphColor: "gray",
                                        },
                                   ]}
                                   data={employeeBarData}
                                   xDataKey="employeeName"
                                   yDataKey="score"
                              />
                         </GraphContainer>
                    </div>
                    <div className="col-span-12 md:col-span-4 xl:col-span-4 lg:col-span-4">
                         <GraphContainer title="Result Distribution">
                              <DistributionPieGraph
                                   dataKey="value"
                                   data={distributionPieData}
                              />
                         </GraphContainer>
                    </div>
               </div>
          </div>
     );
};
