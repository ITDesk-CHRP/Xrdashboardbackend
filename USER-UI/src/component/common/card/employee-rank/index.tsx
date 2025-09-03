import clsx from "clsx";
import { FC } from "react";

export interface IEmployeeRankCardProps {
  rank: number;
  name: string;
  score: number;
}

export const EmployeeRankCard: FC<IEmployeeRankCardProps> = ({
  name,
  rank,
  score,
}) => {
  return (
    <div
      key={rank}
      className={clsx(
        "flex relative flex-col bg-white dark:bg-gray-900 rounded-lg transition-all duration-300 w-full",
        rank === 1 ? "p-6" : "p-3"
      )}
    >
      <div className="flex items-center flex-row justify-between w-full">
        <div>
          <h6
            className={clsx(
              "font-semibold font-Montserrat",
              rank === 1 ? "text-3xl" : "text-md"
            )}
          >
            {name}
          </h6>
          <span className="block text-md opacity-30 font-sans font-semibold">
            Rank {rank}
          </span>
        </div>
        <img
          src="https://cdn-icons-png.flaticon.com/256/3135/3135715.png"
          className={clsx(rank == 1 ? "w-32 h-32" : "w-20 h-20")}
          alt=""
        />
      </div>
      <div
        className={clsx(
          "flex flex-col items-end w-full",
          rank === 1 ? "mt-20" : "mt-2"
        )}
      >
        <div className="w-full mt-0 bg-gray-200 rounded-full h-2.5">
          <div
            className="bg-primary-600 h-2.5 rounded-full transition-all duration-300"
            style={{ width: `${score}%` }}
          ></div>
        </div>
        <p className="text-xs capitalize text-primary-500 font-sans font-semibold">
          Factory Training Module
        </p>
      </div>
    </div>
  );
};
