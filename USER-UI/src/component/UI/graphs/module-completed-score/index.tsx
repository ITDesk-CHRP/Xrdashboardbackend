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

export interface ModuleCompletedScoreGraphProps {
     graphData: {
          name: string;
          completed: number;
          score: number;
     }[];
     barDataKeys: {
          dataKey: string;
          stackId: string;
     }[];
}

const colorClasses = [
     "#ef4444", // red
     "#3b82f6", // blue
     "#10b981", // green
     "#f59e0b", // yellow
     "#8b5cf6", // purple
     "#6b7280", // gray
     "#ec4899", // pink
     "#06b6d4", // cyan
     "#14b8a6", // teal
     "#6366f1", // indigo
     "#38bdf8", // primaryLight
     "#3b82f6", // primary
];

// Get a random color from the list
const getRandomColor = () => {
     return colorClasses[Math.floor(Math.random() * colorClasses.length)];
};

export const ModuleCompletedScoreGraph: FC<ModuleCompletedScoreGraphProps> = ({
     barDataKeys,
     graphData,
}) => {
     return (
          <ResponsiveContainer width="100%" height={400}>
               <BarChart
                    width={500}
                    height={400}
                    data={graphData}
                    margin={{
                         top: 20,
                         right: 20,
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
                                   angle: "90",
                                   textAnchor: "start",
                              } as any
                         }
                         angle={-15}
                         dy={20}
                    />
                    <YAxis />
                    <Tooltip />
                    <Legend />

                    {barDataKeys.map((barDataKey, i) => (
                         <Bar
                              key={i}
                              dataKey={barDataKey.dataKey}
                              stackId={barDataKey.stackId}
                              shape={({ x, y, width, height }: any) => {
                                   const fill = getRandomColor();
                                   return (
                                        <rect
                                             x={x}
                                             y={y}
                                             width={width}
                                             height={height}
                                             fill={fill}
                                             rx={4}
                                        />
                                   );
                              }}
                         />
                    ))}
               </BarChart>
          </ResponsiveContainer>
     );
};
