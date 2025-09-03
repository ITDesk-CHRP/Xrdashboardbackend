import clsx from "clsx";
import { FC } from "react";
import {
     CartesianGrid,
     Legend,
     Line,
     LineChart,
     ResponsiveContainer,
     Tooltip,
     XAxis,
     YAxis,
} from "recharts";

export interface GameTimeDateLineGraphProps {
     graphData: {
          name: string;
          value: number;
     }[];
     xAxisDataKey: string;
     yAxisDataKey?: string;
     lineDataKey: {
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

const colorClasses: Record<string, string> = {
     red: "stroke-red-500",
     blue: "stroke-blue-500",
     indigo: "stroke-indigo-500 ",
     green: "stroke-green-500",
     yellow: "stroke-yellow-500",
     purple: "stroke-purple-500",
     gray: "stroke-gray-500",
     pink: "stroke-pink-500",
     cyan: "stroke-cyan-500",
     teal: "stroke-teal-500",
     primaryLight: "stroke-primary-300",
     primary: "stroke-primary-500",
};

export const GameTimeDateLineGraph: FC<GameTimeDateLineGraphProps> = ({
     graphData,
     lineDataKey,
     xAxisDataKey,
     yAxisDataKey,
}) => {
     return (
          <ResponsiveContainer width="100%" height={400}>
               <LineChart
                    width={500}
                    height={300}
                    data={graphData}
                    margin={{
                         top: 5,
                         right: 30,
                         left: 20,
                         bottom: 5,
                    }}
               >
                    <CartesianGrid strokeDasharray="3 3" />
                    <XAxis dataKey={xAxisDataKey} />
                    <YAxis dataKey={yAxisDataKey} />
                    <Tooltip />
                    <Legend />
                    {lineDataKey.map(({ dataKey, graphColor }, i) => (
                         <Line
                              key={i}
                              strokeWidth={2}
                              type="linear"
                              dataKey={dataKey}
                              fill="currentColor"
                              className={clsx(
                                   colorClasses[graphColor || "primary"] ||
                                        "stroke-primary-500"
                              )}
                              activeDot={{ r: 8 }}
                         />
                    ))}
               </LineChart>
          </ResponsiveContainer>
     );
};
