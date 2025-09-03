import { FC } from "react";
import { EmployeeRankCard } from "../../../common";
import clsx from "clsx";

export interface EmployeeLeaderboardProps {
     data: {
          name: string;
          employeeId: string;
          rank: number;
          points: number;
     }[];
}

export const EmployeeLeaderboard: FC<EmployeeLeaderboardProps> = ({ data }) => {
     const maxPoints = Math.max(...data.map((emp) => emp.points));

     const normalizedLeaderboard = data.map((emp) => ({
          ...emp,
          points: Math.round((emp.points / maxPoints) * 100),
     }));

     return (
          <div>
               <h6 className="text-lg mt-5 font-sans text-slate-900 font-semibold">
                    Employee Rankings
               </h6>
               <div className="grid grid-cols-12 items-center xl:grid-cols-6 gap-5 lg:grid-cols-6 md:grid-cols-6">
                    {normalizedLeaderboard
                         .slice(0, 9)
                         .map(({ points, rank, ...rest }, i) => (
                              <div
                                   key={i}
                                   className={clsx(
                                        "rounded-lg",
                                        rank === 1
                                             ? "xl:col-span-2 col-span-12 flex flex-col border-4 border-opacity-50 justify-center items-center xl:row-span-2 lg:col-span-2 lg:row-span-2 md:col-span-2 md:row-span-2 border-primary-500"
                                             : "xl:col-span-1 col-span-12 row-span-1 border border-gray-200 dark:border-gray-800"
                                   )}
                              >
                                   <EmployeeRankCard
                                        rank={rank}
                                        score={points}
                                        {...rest}
                                   />
                              </div>
                         ))}
               </div>
          </div>
     );
};
