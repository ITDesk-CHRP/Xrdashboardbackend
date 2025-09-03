import { FC } from "react";
import {
     CartesianGrid,
     Line,
     LineChart,
     ResponsiveContainer,
     Tooltip,
     XAxis,
     YAxis,
} from "recharts";

export interface ModuleOvertimeGraphProps {
     graphData: {
          name: string;
          value: number;
     }[];
     lineDataKeys: {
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
               | "primary";
     }[];
     xDataKey: string;
}

const colorClasses: Record<string, string> = {
     red: "#EF4444",
     blue: "#3B82F6",
     indigo: "#6366F1",
     green: "#10B981",
     yellow: "#FACC15",
     purple: "#A855F7",
     gray: "#6B7280",
     pink: "#EC4899",
     cyan: "#06B6D4",
     teal: "#14B8A6",
     primary: "#2563EB",
};

export const ModuleOvertimeGraph: FC<ModuleOvertimeGraphProps> = ({
     graphData,
     lineDataKeys,
     xDataKey,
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
                         bottom: 10,
                    }}
               >
                    <CartesianGrid strokeDasharray="3 3" />
                    <XAxis
                         label={{
                              value: "Date",
                              position: "insideBottom",
                              offset: -10,
                              style: {
                                   textAnchor: "middle",
                                   fill: "#666",
                                   fontSize: 16,
                              },
                         }}
                         dataKey={xDataKey}
                    />
                    <YAxis
                         label={{
                              value: "Completions",
                              angle: -90,
                              position: "insideLeft",
                              style: {
                                   textAnchor: "middle",
                                   fill: "#666",
                                   fontSize: 16,
                              },
                         }}
                    />
                    <Tooltip />
                    {lineDataKeys.map(({ dataKey, graphColor }, index) => (
                         <Line
                              key={`line-${index}`}
                              strokeWidth={2}
                              type="linear"
                              dataKey={dataKey}
                              stroke={colorClasses[graphColor || "primary"]}
                              activeDot={{ r: 8 }}
                         />
                    ))}
               </LineChart>
          </ResponsiveContainer>
     );
};
