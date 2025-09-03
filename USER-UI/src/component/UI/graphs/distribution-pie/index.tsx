import { FC } from "react";
import {
     Cell,
     Legend,
     Pie,
     PieChart,
     ResponsiveContainer,
     Tooltip,
} from "recharts";

export interface DistributionPieGraphProps<T> {
     data: T[];
     dataKey: string;
}

export const DistributionPieGraph: FC<DistributionPieGraphProps<unknown>> = ({
     data,
     dataKey,
}) => {
     const COLORS = ["#A2C9F4", "#FFB482"];

     const renderCustomizedLabel = ({
          cx,
          cy,
          midAngle,
          innerRadius,
          outerRadius,
          percent,
     }: {
          cx: number;
          cy: number;
          midAngle: number;
          innerRadius: number;
          outerRadius: number;
          percent: number;
     }) => {
          const RADIAN = Math.PI / 180;
          const radius = innerRadius + (outerRadius - innerRadius) * 0.5;
          const x = cx + radius * Math.cos(-midAngle * RADIAN);
          const y = cy + radius * Math.sin(-midAngle * RADIAN);

          return (
               <text
                    x={x}
                    y={y}
                    fill="white"
                    textAnchor={x > cx ? "start" : "end"}
                    dominantBaseline="central"
               >
                    {`${(percent * 100).toFixed(0)}%`}
               </text>
          );
     };
     return (
          <ResponsiveContainer width="100%" height={400}>
               <PieChart width={500} height={500}>
                    <Pie
                         data={data}
                         cx="50%"
                         cy="50%"
                         stroke="0"
                         labelLine={false}
                         label={renderCustomizedLabel}
                         outerRadius={150}
                         dataKey={dataKey}
                    >
                         {data &&
                              data.map((_: unknown, index: number) => (
                                   <Cell
                                        key={`cell-${index}`}
                                        fill={COLORS[index % COLORS.length]}
                                   />
                              ))}
                    </Pie>
                    <Tooltip />
                    <Legend />
               </PieChart>
          </ResponsiveContainer>
     );
};
