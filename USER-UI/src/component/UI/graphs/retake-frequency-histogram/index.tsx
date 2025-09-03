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

export interface RetakeFrequencyGraphProps {
     graphData: {
          bin: number;
          frequency: number;
     }[];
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
               | "primary";
     }[];
     xAxisDataKey: string;
     yAxisDataKey?: string;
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

export const RetakeFrequencyGraph: FC<RetakeFrequencyGraphProps> = ({
     graphData,
     barDataKey,
     xAxisDataKey,
}) => {
     return (
          <ResponsiveContainer width="100%" height={400}>
               <BarChart
                    data={graphData}
                    margin={{ top: 20, right: 30, left: 20, bottom: 20 }}
                    barGap={0}
                    barCategoryGap={0}
               >
                    <CartesianGrid strokeDasharray="3 3" />
                    <XAxis
                         dataKey={xAxisDataKey}
                         type="number"
                         domain={["dataMin - 0.6", "dataMax + 0.6"]}
                    />{" "}
                    <YAxis allowDecimals={false} />
                    <Tooltip cursor={{ fill: "rgba(0, 0, 0, 0.1)" }} />
                    <Legend />
                    {barDataKey.map(({ dataKey, graphColor }, index) => (
                         <Bar
                              key={`bar-${dataKey}-${index}`}
                              dataKey={dataKey}
                              fill={colorClasses[graphColor || "primary"]}
                         />
                    ))}
               </BarChart>
          </ResponsiveContainer>
     );
};
