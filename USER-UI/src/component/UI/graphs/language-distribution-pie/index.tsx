import {FC} from "react";
import {Cell, Legend, Pie, PieChart, ResponsiveContainer, Tooltip,} from "recharts";

export interface LanguagePreferencePieGraphProps {
    graphData: { name: string; value: number }[];
}

const COLORS = [
    "#0088FE",
    "#00C49F",
    "#FFBB28",
    "#FF8042",
    "#A855F7",
    "#FACC15",
    "#EF4444",
    "#14B8A6",
];

export const LanguagePreferencePieGraph: FC<
    LanguagePreferencePieGraphProps
> = ({graphData}) => {
    return (
        <ResponsiveContainer width="100%" height={400}>
            <PieChart>
                <Pie
                    data={graphData}
                    cx="50%"
                    cy="50%"
                    innerRadius={80}
                    outerRadius={120}
                    paddingAngle={5}
                    dataKey="value"
                >
                    {graphData.map((_, index) => (
                        <Cell
                            key={`cell-${index}`}
                            fill={COLORS[index % COLORS.length]}
                        />
                    ))}
                </Pie>
                <Tooltip/>
                <Legend
                    layout="vertical"
                    align="right"
                    verticalAlign="middle"
                />
            </PieChart>
        </ResponsiveContainer>
    );
};
