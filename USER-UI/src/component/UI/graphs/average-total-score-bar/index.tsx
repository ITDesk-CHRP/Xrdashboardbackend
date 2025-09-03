import { FC } from "react";
import {
     Bar,
     BarChart,
     CartesianGrid,
     Legend,
     ResponsiveContainer,
     Tooltip,
     XAxis,
     YAxis,
} from "recharts";

export interface AverageTotalScoreBarProps {
     graphData: {
          name: string;
          value: number;
     }[];
     xDataKey: string;
     yDataKey?: string;
     barGraphKey: {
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

export const AverageTotalScoreGraph: FC<AverageTotalScoreBarProps> = ({
     graphData,
     xDataKey,
     yDataKey,
     barGraphKey,
}) => {
     return (
          <ResponsiveContainer width="100%" height={400}>
               <BarChart width={150} height={40} data={graphData}>
                    <CartesianGrid strokeDasharray="3 3" />
                    <XAxis dataKey={xDataKey} />
                    <YAxis dataKey={yDataKey} />
                    <Tooltip />
                    <Legend />
                    {barGraphKey.map(({ dataKey }, index) => (
                         <Bar
                              key={index}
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
                         />
                    ))}
               </BarChart>
          </ResponsiveContainer>
     );
};
