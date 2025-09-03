import { FC } from "react";
import { PageTitle } from "../../../common";
import { RetakeFrequencyGraph } from "../retake-frequency-histogram";
import { RetakeOverTimeGraph } from "../retake-overtime-line";
import { GraphContainer } from "../container";
import { AverageTotalScoreGraph } from "../average-total-score-bar";

export interface RetakeFrequencyProps {
     retakeFrequency: {
          module: number;
          retakeCount: number;
     }[];
     retakeCount: {
          module: string;
          retakeCount: number;
     }[];
     moduleName: string;
}

export const RetakeFrequency: FC<RetakeFrequencyProps> = ({
     retakeFrequency,
     retakeCount,
}) => {
     return (
          <div className="my-0">
               <PageTitle title="Retake Analysis" />
               <div className="grid mt-5 grid-cols-12 md:grid-cols-12 gap-5 xl:grid-cols-12">
                    <div className="col-span-12">
                         <GraphContainer title="Retake Rate">
                              <RetakeFrequencyGraph
                                   xAxisDataKey="bin"
                                   barDataKey={[
                                        {
                                             dataKey: "frequency",
                                             graphColor: "blue",
                                        },
                                   ]}
                                   graphData={retakeFrequency.map((item) => ({
                                        bin: item.module,
                                        frequency: item.retakeCount,
                                   }))}
                              />
                         </GraphContainer>
                    </div>
                    <div className="xl:lg:md:col-span-6 col-span-12">
                         <GraphContainer title="Retake by time">
                              <RetakeOverTimeGraph
                                   xAxisDataKey="value"
                                   graphDataKey={[
                                        {
                                             dataKey: "value",
                                             graphColor: "blue",
                                        },
                                   ]}
                                   graphData={retakeCount.map((item) => ({
                                        name: item.module,
                                        value: item.retakeCount,
                                   }))}
                              />
                         </GraphContainer>
                    </div>
                    <div className="xl:lg:md:col-span-6 col-span-12">
                         <GraphContainer title="Average Score Over Time">
                              <AverageTotalScoreGraph
                                   xDataKey="value"
                                   barGraphKey={[
                                        {
                                             dataKey: "value",
                                             graphColor: "yellow",
                                        },
                                   ]}
                                   graphData={retakeCount.map((item) => ({
                                        name: item.module,
                                        value: item.retakeCount,
                                   }))}
                              />
                         </GraphContainer>
                    </div>
               </div>
          </div>
     );
};
