import { FC } from "react";

export interface DetailedGraphContainerProps {
  title: string;
  children: React.ReactNode;
}

export const DetailedGraphContainer: FC<DetailedGraphContainerProps> = ({
  children,
  title,
}) => {
  return (
    <div className="overflow-x-scroll hideScrollbar pb-10 p-5 bg-white dark:bg-gray-900 dark:border-gray-800 rounded-lg border-2">
      <div className="flex items-center justify-between">
        <h6 className="text-lg font-sans text-slate-900 dark:text-slate-100">
          {title}
        </h6>
      </div>
      <div className="mt-5">{children}</div>
    </div>
  );
};
