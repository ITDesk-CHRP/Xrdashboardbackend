import { FC } from "react";
import { IconType } from "react-icons";
import { AppButton, AppSelect } from "../../UI";
import clsx from "clsx";

export interface PageTitleProps {
  title: string;
  subTitle?: string;
  rightActions?: {
    textPrimary?: boolean;
    primary?: boolean;
    buttonTitle: string;
    Icon?: IconType;
    action: () => void;
  }[];
  filterable?: {
    filterLabel: string;
    option: {
      title: string;
      value: string;
    }[];
  }[];
  titleCentered?: boolean;
}

export const PageTitle: FC<PageTitleProps> = ({
  title,
  subTitle,
  rightActions,
  filterable,
  titleCentered,
}) => {
  return (
    <div
      className={clsx(
        "flex items-center flex-wrap w-full",
        titleCentered ? "justify-center" : "justify-between"
      )}
    >
      <div>
        <h1 className="text-lg font-semibold capitalize select-none">
          {title}
        </h1>
        {subTitle && (
          <p className="text-defaultSize text-slate-400 select-none">
            {subTitle}
          </p>
        )}
      </div>
      <div className="flex items-end gap-3">
        {rightActions &&
          rightActions.map(
            ({ action, buttonTitle, Icon, primary, textPrimary }, i) => (
              <AppButton
                key={i}
                primary={primary}
                textPrimary={!primary && textPrimary}
                onClick={action}
                Icon={Icon}
              >
                {buttonTitle}
              </AppButton>
            )
          )}
        {filterable &&
          filterable.map(({ filterLabel, option }) => (
            <div className="flex gap-2">
              <AppSelect
                label={filterLabel}
                options={option.map(({ title, value }) => ({
                  title: title,
                  value: value,
                }))}
              />
            </div>
          ))}
      </div>
    </div>
  );
};
