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

export interface EmployeeBarGraphProps<T> {
     data: T[];
     xDataKey: keyof T;
     yDataKey?: keyof T;
     barDataKey: {
          dataKey: keyof T;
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
               | "primary"
               | "black";
     }[];
}

export const EmployeeBarGraph = <T extends Record<string, any>>({
     data,
     xDataKey,
     yDataKey,
     barDataKey,
}: EmployeeBarGraphProps<T>) => {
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
                              <p key={index} className="text-primary-500">
                                   {entry.name} -{" "}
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
          <ResponsiveContainer width={"100%"} height={400}>
               <BarChart
                    width={500}
                    height={300}
                    data={data}
                    margin={{
                         top: 10,
                         right: -10,
                         left: 0,
                         bottom: 15,
                    }}
               >
                    <CartesianGrid strokeDasharray="3 3" />
                    <XAxis
                         label={{
                              value: "Employees",
                              position: "insideBottom",
                              offset: -10,
                              style: {
                                   textAnchor: "middle",
                                   fill: "#666",
                                   fontSize: 16,
                              },
                         }}
                         dataKey={xDataKey as string}
                    />
                    <YAxis
                         label={{
                              value: "Score",
                              angle: -90,
                              dx: -10,
                              style: {
                                   textAnchor: "middle",
                                   fontSize: 16,
                                   fill: "#555",
                              },
                         }}
                         dataKey={yDataKey as string | undefined}
                    />
                    <Tooltip content={<CustomTooltip />} />
                    <Legend />

                    {barDataKey.map(({ dataKey }) => (
                         <Bar
                              key={dataKey as string}
                              dataKey={dataKey as string}
                              shape={
                                   ((barProps: any) => {
                                        const normalized =
                                             barProps.index /
                                             (data.length - 1 || 1);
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
