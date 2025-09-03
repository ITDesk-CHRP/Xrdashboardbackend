import { FC } from "react";
import {
     Bar,
     BarChart,
     CartesianGrid,
     ResponsiveContainer,
     Tooltip,
     XAxis,
     YAxis,
} from "recharts";

export interface GameTimeDateBarGraphProps {
     graphData: {
          name: string;
          value: number;
     }[];
     xAxisDataKey: string;
     yAxisDataKey?: string;
     barDataKey: {
          dataKey: string;
          graphColor?:
               | "red"
               | "blue"
               | "green"
               | "yellow"
               | "purple"
               | "gray"
               | "pink"
               | "cyan"
               | "teal"
               | "indigo"
               | "primaryLight"
               | "primary";
     }[];
}

export const GameTimeDateBarGraph: FC<GameTimeDateBarGraphProps> = ({
     graphData,
     barDataKey,
     xAxisDataKey,
     yAxisDataKey,
}) => {
     return (
          <ResponsiveContainer width="100%" height={400}>
               <BarChart
                    width={500}
                    height={300}
                    data={graphData}
                    margin={{
                         top: 5,
                         right: 30,
                         left: 20,
                         bottom: 20,
                    }}
               >
                    <CartesianGrid strokeDasharray="3 3" />
                    <XAxis
                         dataKey={xAxisDataKey}
                         label={{
                              value: "Activity Type",
                              position: "insideBottom", // or "outsideBottom"
                              offset: -15, // space from axis line (negative brings it closer)
                              style: {
                                   textAnchor: "middle",
                                   fontSize: 16,
                                   fill: "#555",
                              },
                         }}
                    />
                    <YAxis
                         label={{
                              value: "Time Spent",
                              angle: -90,
                              position: "insideLeft", // or "outsideLeft" for outside placement
                              style: {
                                   textAnchor: "middle",
                                   fontSize: 16,
                                   fill: "#555",
                              },
                         }}
                         dataKey={yAxisDataKey}
                    />
                    <Tooltip />
                    {/* <Legend /> */}
                    {barDataKey.map(({ dataKey }, i) => (
                         <Bar
                              key={i}
                              dataKey={dataKey}
                              shape={
                                   ((barProps: any) => {
                                        const normalized =
                                             barProps.index /
                                             (graphData.length - 1 || 1);
                                        const shade = Math.round(
                                             220 - normalized * 160
                                        );
                                        const color = `rgb(${shade}, ${shade}, ${shade})`;

                                        return (
                                             <rect
                                                  x={barProps.x}
                                                  y={barProps.y}
                                                  width={barProps.width}
                                                  height={barProps.height}
                                                  fill={color}
                                                  rx={4}
                                             />
                                        );
                                   }) as any
                              }
                              radius={[4, 4, 0, 0]}
                         />
                    ))}
               </BarChart>
          </ResponsiveContainer>
     );
};
