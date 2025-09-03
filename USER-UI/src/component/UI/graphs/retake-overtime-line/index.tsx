import {Legend} from "@headlessui/react";
import {FC} from "react";
import {CartesianGrid, Line, LineChart, ResponsiveContainer, Tooltip, XAxis, YAxis,} from "recharts";

export interface RetakeOverTimeGraphProps {
    graphData: {
        name: string;
        value: number;
    }[];
    graphDataKey: {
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
export const RetakeOverTimeGraph: FC<RetakeOverTimeGraphProps> = ({
                                                                      graphData,
                                                                      graphDataKey,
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
                    right: 0,
                    left: 0,
                    bottom: 5,
                }}
            >
                <CartesianGrid strokeDasharray="3 3"/>
                <XAxis dataKey={xAxisDataKey}/>
                <YAxis dataKey={yAxisDataKey}/>
                <Tooltip/>
                <Legend/>
                {graphDataKey.map(({dataKey, graphColor}, index) => (
                    <Line
                        key={`line-${index}`}
                        strokeWidth={2}
                        type="monotone"
                        dataKey={dataKey}
                        stroke={colorClasses[graphColor || "primary"]}
                    />
                ))}
            </LineChart>
        </ResponsiveContainer>
    );
};
