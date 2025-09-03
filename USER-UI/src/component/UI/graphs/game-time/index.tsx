import { FC } from "react";
import { PageTitle } from "../../../common";
import { GraphContainer } from "../container";
import { GameTimeDateBarGraph } from "../game-time-distribution-box-plot";
import { GameTimeDateLineGraph } from "../game-time-date-line-chart";

export interface GameTimeProps {
     gameTimeDistributionData: {
          name: string;
          min: number;
          q1: number;
          median: number;
          q3: number;
          max: number;
     }[];
     averageTimeTrendData: {
          date: string;
          avgTime: number;
     }[];
     moduleName: string;
}

export const GameTime: FC<GameTimeProps> = ({ averageTimeTrendData }) => {
     return (
          <div className="my-10">
               <PageTitle title="Game time Insights" />
               <div className="grid mt-5 grid-cols-12 gap-5 items-stretch">
                    <div className="xl:col-span-6 lg:col-span-6 col-span-12 md:col-span-6">
                         <GraphContainer title="Game Time Spread">
                              <GameTimeDateBarGraph
                                   barDataKey={[
                                        {
                                             dataKey: "value",
                                             graphColor: "blue",
                                        },
                                   ]}
                                   graphData={averageTimeTrendData.map(
                                        (item) => ({
                                             name: item.date,
                                             value: item.avgTime,
                                        })
                                   )}
                                   xAxisDataKey="name"
                              />
                         </GraphContainer>
                    </div>
                    <div className="xl:col-span-6 lg:col-span-6 col-span-12 md:col-span-6">
                         <GraphContainer title="Game Time Spread">
                              <GameTimeDateLineGraph
                                   lineDataKey={[
                                        {
                                             dataKey: "value",
                                             graphColor: "blue",
                                        },
                                   ]}
                                   xAxisDataKey="name"
                                   graphData={averageTimeTrendData.map(
                                        (item) => ({
                                             name: item.date,
                                             value: item.avgTime,
                                        })
                                   )}
                              />
                         </GraphContainer>
                    </div>
               </div>
          </div>
     );
};
