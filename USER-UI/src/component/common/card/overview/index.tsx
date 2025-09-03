import clsx from "clsx";
import { FC } from "react";
import { IconType } from "react-icons";
import { TiArrowRight } from "react-icons/ti";
import { Link } from "react-router-dom";

export interface OverviewCardProps {
  Icon: IconType;
  title: string;
  value: number | string;
  cardColor?:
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
    | "black"
    | "primary";
  path: string;
  btnLabel?: string;
  hideLabel?: boolean;
}

const colorClasses: Record<string, string> = {
  red: "bg-red-500 text-red-500",
  blue: "bg-blue-500 text-blue-500",
  indigo: "bg-indigo-500 text-indigo-500",
  green: "bg-green-500 text-green-500",
  yellow: "bg-yellow-500 text-yellow-500",
  purple: "bg-purple-500 text-purple-500",
  gray: "bg-gray-500 text-gray-500",
  pink: "bg-pink-500 text-pink-500",
  cyan: "bg-cyan-500 text-cyan-500",
  teal: "bg-teal-500 text-teal-500",
  black: "bg-black text-white",
  primary: "bg-primary-500 text-primary-500",
};

export const OverviewCard: FC<OverviewCardProps> = ({
  Icon,
  title,
  value,
  cardColor = "blue",
  path,
  btnLabel,
  hideLabel,
}) => {
  return (
    <div
      className={clsx(
        "relative rounded-lg bg-white dark:bg-gray-900 p-3.5 ",
        !hideLabel && "pb-10"
      )}
    >
      <div className="flex items-center gap-5">
        {Icon && (
          <div
            className={clsx(
              "p-3 rounded-lg text-white",
              colorClasses[cardColor]?.split(" ")[0] || "bg-primary-500"
            )}
          >
            <Icon className="size-6" />
          </div>
        )}
        <div className="flex flex-col gap-0">
          <p className="text-lg font-semibold line-clamp-1">
            {value && value?.toLocaleString()}
          </p>
          <p className="text-slate-500 text-sm capitalize">{title}</p>
        </div>
      </div>
      {!hideLabel && (
        <div
          className={clsx(
            "left-[22%] bottom-[12%] absolute flex items-center",
            colorClasses[cardColor]?.split(" ")[1] || "text-primary-500"
          )}
        >
          <Link to={path}>
            <p className={clsx("text-xs font-semibold cursor-pointer")}>
              {btnLabel ? btnLabel : "View All"}
            </p>
          </Link>
          <TiArrowRight className="size-5" />
        </div>
      )}
    </div>
  );
};
