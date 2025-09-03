import { FC, ReactNode } from "react";

export interface GraphContainerProps {
  title: string;
  children: ReactNode;
}

export const GraphContainer: FC<GraphContainerProps> = ({
  title,
  children,
}) => {
  return (
    <div className="p-5 bg-white dark:bg-gray-900 dark:border-gray-800 rounded-lg border-2">
      <div className="flex items-center justify-between">
        <h6 className="text-lg font-sans text-slate-500">{title}</h6>
      </div>
      <div className="mt-5">{children}</div>
    </div>
  );
};
