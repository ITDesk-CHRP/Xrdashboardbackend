import { Legend } from "@headlessui/react";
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

export interface LanguagePreferenceBarGraphProps {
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

export const LanguagePreferenceBarGraph: FC<
     LanguagePreferenceBarGraphProps
> = ({ graphData, barDataKey, xAxisDataKey, yAxisDataKey }) => {
     return (
          <ResponsiveContainer width="100%" height={400}>
               <BarChart
                    data={graphData}
                    margin={{ top: 20, right: 30, left: 20, bottom: 60 }}
               >
                    <CartesianGrid strokeDasharray="3 3" />
                    <XAxis
                         dataKey={xAxisDataKey}
                         tick={{ angle: -45, textAnchor: "end" } as any}
                         label={{
                              value: "Languages",
                              position: "insideBottom", // or "outsideBottom"
                              offset: -50,
                              style: {
                                   textAnchor: "middle",
                                   fill: "#666",
                                   fontSize: 16,
                              },
                         }}
                    />
                    <YAxis
                         label={{
                              value: "No. of Users",
                              position: "insideRight",
                              angle: 90,
                              offset: 50,
                              style: {
                                   textAnchor: "start",
                                   fontSize: 14,
                                   fill: "#555",
                              },
                         }}
                         dataKey={yAxisDataKey}
                    />
                    <Tooltip />
                    <Legend />
                    {barDataKey.map(({ dataKey }, i) => (
                         <Bar
                              key={i}
                              dataKey={dataKey}
                              fill="currentColor"
                              shape={
                                   ((barProps: any) => {
                                        const normalized =
                                             barProps.index /
                                             (graphData.length - 1 || 1);

                                        const shade = Math.round(
                                             220 - normalized * 160
                                        ); // lighter to darker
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
                              barSize={50}
                         />
                    ))}
               </BarChart>
          </ResponsiveContainer>
     );
};
