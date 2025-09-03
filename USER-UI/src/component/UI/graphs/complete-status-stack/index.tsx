import { Legend } from "@headlessui/react";
import clsx from "clsx";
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

export interface CompleteStatusGraphProps {
     graphData: {
          name: string;
          completed: number;
          notCompleted: number;
     }[];
     barDataKeys: {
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
          stackId: string;
     }[];
}

const colorClasses: Record<string, string> = {
     red: "fill-red-500",
     blue: "fill-blue-500",
     indigo: "fill-indigo-500 ",
     green: "fill-green-500",
     yellow: "fill-yellow-500",
     purple: "fill-purple-500",
     gray: "fill-gray-500",
     pink: "fill-pink-500",
     cyan: "fill-cyan-500",
     teal: "fill-teal-500",
     primaryLight: "fill-primary-300",
     primary: "fill-primary-500",
};

export const CompleteStatusGraph: FC<CompleteStatusGraphProps> = ({
     graphData,
     barDataKeys,
}) => {
     const CustomTooltip: FC<{
          active?: boolean;
          payload?: {
               value: number;
               name: string;
               color: string;
               className: string;
          }[];
          label?: string;
     }> = ({ active, payload, label }) => {
          if (active && payload && payload.length) {
               return (
                    <div className="bg-white dark:bg-gray-900 dark:border-gray-800 px-5 py-3 border border-gray-300 shadow-md rounded-lg">
                         <p className="font-semibold font-sans text-lg">
                              {label}
                         </p>
                         {payload.map((entry, index) => (
                              <p
                                   key={index}
                                   className="text-primary-500 capitalize"
                              >
                                   {entry.name
                                        .replace(/([a-z])([A-Z])/g, "$1 $2")
                                        .toLowerCase()}{" "}
                                   -{" "}
                                   <span className="text-primary-500">
                                        {entry.value}
                                   </span>
                              </p>
                         ))}
                    </div>
               );
          }
          return null;
     };
     return (
          <ResponsiveContainer width="100%" height={400}>
               <BarChart
                    width={500}
                    height={400}
                    data={graphData}
                    margin={{
                         top: 20,
                         right: 30,
                         left: 30,
                         bottom: 50,
                    }}
               >
                    <CartesianGrid strokeDasharray="3 3" />
                    <XAxis
                         dataKey="name"
                         tick={
                              {
                                   fontSize: 12,
                                   angle: -45,
                                   dx: -10,
                                   dy: 10,
                                   fill: "#666",
                                   textAnchor: "end",
                              } as any
                         }
                    />

                    <YAxis />
                    <Tooltip content={<CustomTooltip />} />
                    <Legend />
                    {barDataKeys.map((barDataKey, i) => (
                         <Bar
                              key={i}
                              dataKey={barDataKey.dataKey}
                              stackId={barDataKey.stackId}
                              fill="currentColor"
                              className={clsx(
                                   colorClasses[
                                        barDataKey.graphColor || "primary"
                                   ] || "fill-primary-500"
                              )}
                         />
                    ))}
               </BarChart>
          </ResponsiveContainer>
     );
};
