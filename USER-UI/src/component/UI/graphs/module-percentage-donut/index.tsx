import { FC } from "react";
import {
     Cell,
     Legend,
     Pie,
     PieChart,
     ResponsiveContainer,
     Tooltip,
} from "recharts";

export interface ModulePercentageGraphProps {
     graphData: { name: string; value: number }[];
     dataKey: string;
}

const COLORS = [
     "#0088FE",
     "#00C49F",
     "#FFBB28",
     "#FF8042",
     "#FF6384",
     "#36A2EB",
     "#4BC0C0",
     "#9966FF",
     "#FF9F40",
     "#FFD700",
     "#DC143C",
     "#8A2BE2",
     "#20B2AA",
     "#FF4500",
     "#32CD32",
     "#BA55D3",
     "#ADFF2F",
     "#FF1493",
     "#7B68EE",
     "#4682B4",
     "#D2691E",
     "#00CED1",
     "#FF6347",
     "#6B8E23",
     "#8B0000",
     "#556B2F",
     "#2E8B57",
     "#FFDAB9",
];

export const ModulePercentageGraph: FC<ModulePercentageGraphProps> = ({
     graphData,
     dataKey,
}) => {
     return (
          <ResponsiveContainer width="100%" height={400}>
               <PieChart width={400} height={400}>
                    <Pie
                         data={graphData}
                         cx="50%"
                         cy="50%"
                         innerRadius={100} // increased from 80
                         outerRadius={140} // increased from 100
                         fill="#8884d8"
                         paddingAngle={5}
                         dataKey={dataKey}
                    >
                         {graphData.map((_, index) => (
                              <Cell
                                   key={`cell-${index}`}
                                   fill={COLORS[index % COLORS.length]}
                              />
                         ))}
                    </Pie>
                    <Legend
                         layout="vertical"
                         align="right"
                         verticalAlign="middle"
                    />
                    <Tooltip />
               </PieChart>
          </ResponsiveContainer>
     );
};
