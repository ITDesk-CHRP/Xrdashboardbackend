import { FC } from "react";
import { PageTitle } from "../../../common";
import { GraphContainer } from "../container";
import { CompleteStatusGraph } from "../complete-status-stack";
import { ModulePercentageGraph } from "../module-percentage-donut";
import { ModuleCompletedScoreGraph } from "../module-completed-score";
import { ModuleOvertimeGraph } from "../module-overtime-line";

export interface IModuleCompletionProps {
     moduleCompleted: {
          module: string;
          completed: number;
          notCompleted: number;
     }[];
     modulePercentage: {
          name: string;
          value: number;
     }[];
     moduleCompletion: {
          name: string;
          score: number;
          completed: number;
     }[];
     totalCompletedModule: {
          date: string;
          completed: number;
     }[];
     moduleName: string;
}

export const ModuleCompletion: FC<IModuleCompletionProps> = ({
     moduleCompletion,
     modulePercentage,
     moduleCompleted,
     totalCompletedModule,
}) => {
     return (
          <div className="my-0">
               <PageTitle title="Module Insights" />
               <div className="grid mt-5 grid-cols-12 md:grid-cols-12 gap-5 xl:grid-cols-12">
                    <div className="col-span-12 md:col-span-6 xl:col-span-6 lg:col-span-6">
                         <GraphContainer title="Completion Status By Module">
                              <CompleteStatusGraph
                                   graphData={moduleCompleted.map(
                                        ({
                                             completed,
                                             module,
                                             notCompleted,
                                        }) => {
                                             return {
                                                  completed,
                                                  notCompleted,
                                                  name: module,
                                             };
                                        }
                                   )}
                                   barDataKeys={[
                                        {
                                             dataKey: "completed",
                                             graphColor: "primary",
                                             stackId: "a",
                                        },
                                        {
                                             dataKey: "notCompleted",
                                             graphColor: "primaryLight",
                                             stackId: "a",
                                        },
                                   ]}
                              />
                         </GraphContainer>
                    </div>
                    <div className="col-span-12 md:col-span-6 xl:col-span-6 lg:col-span-6">
                         <GraphContainer title="Completion Rate">
                              <ModulePercentageGraph
                                   dataKey="value"
                                   graphData={modulePercentage}
                              />
                         </GraphContainer>
                    </div>
                    <div className="col-span-12 md:col-span-6 xl:col-span-6 lg:col-span-6">
                         <GraphContainer title="Module Score & Percentage">
                              <ModuleCompletedScoreGraph
                                   graphData={moduleCompletion.map(
                                        ({ name, score, completed }) => ({
                                             completed,
                                             name,
                                             score,
                                        })
                                   )}
                                   barDataKeys={[
                                        {
                                             dataKey: "completed",
                                             stackId: "a",
                                        },
                                   ]}
                              />
                         </GraphContainer>
                    </div>
                    <div className="col-span-12 md:col-span-6 xl:col-span-6 lg:col-span-6">
                         <GraphContainer title="Module Completion Trend">
                              <ModuleOvertimeGraph
                                   xDataKey="name"
                                   lineDataKeys={[
                                        {
                                             dataKey: "value",
                                             graphColor: "cyan",
                                        },
                                   ]}
                                   graphData={totalCompletedModule.map(
                                        ({ date, completed }) => ({
                                             name: date,
                                             value: completed,
                                        })
                                   )}
                              />
                         </GraphContainer>
                    </div>
               </div>
          </div>
     );
};
