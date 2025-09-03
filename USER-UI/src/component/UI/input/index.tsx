import clsx from "clsx";
import { FC } from "react";
import { IconType } from "react-icons";
import { Link } from "react-router-dom";

interface AppInputIconProps {
  Icon: IconType;
  onClick?: () => void;
}

export interface AppInputProps {
  label?: string;
  Right?: AppInputIconProps;
  Left?: AppInputIconProps;
  link?: {
    linkLabel: string;
    linkAction?: () => void;
    linkDanger?: boolean;
  };
  errors?: string;
  touched?: boolean;
  textCentered?: boolean;
}

export const AppInput: FC<
  React.DetailedHTMLProps<
    React.InputHTMLAttributes<HTMLInputElement>,
    HTMLInputElement
  > &
    AppInputProps
> = ({ label, Right, Left, link, errors, touched, textCentered, ...rest }) => {
  return (
    <div
      className={clsx(
        "flex flex-col w-full flex-1 bg-white dark:bg-transparent rounded-lg pt-0",
        textCentered && "items-center"
      )}
    >
      <div className="flex items-center justify-between mb-1">
        {link && (
          <Link
            className={clsx(
              "text-gray-500 text-sm",
              link.linkDanger && "text-red-500"
            )}
            onClick={link.linkAction}
            to={"#"}
          >
            {link.linkLabel}
          </Link>
        )}
      </div>
      <div
        className={clsx(
          "flex border border-gray-300 rounded-lg focus:border-gray-200 w-full items-center px-2 md:px-4",
          Left && "pl-2"
        )}
      >
        {Left && (
          <button
            type="button"
            onClick={Left.onClick}
            className="p-2 md:p-3 bg-gray-100 dark:bg-gray-700 rounded-l-lg"
          >
            <Left.Icon className="size-5 md:size-6 text-gray-600 dark:text-white" />
          </button>
        )}
        <input
          autoComplete="off"
          className={clsx(
            "placeholder:capitalize flex dark:text-white appearance-none rounded-lg items-center w-full py-[0.5rem] focus:outline-none dark:bg-gray-800 dark:border-none text-sm md:text-base",
            textCentered && "text-center"
          )}
          name={label}
          id={label}
          {...rest}
        />
        {Right && (
          <button
            type="button"
            onClick={Right.onClick}
            className=" bg-gray-100 dark:bg-gray-700 rounded-r-lg"
          >
            <Right.Icon className="size-5 md:size-6 text-gray-600 dark:text-white" />
          </button>
        )}
      </div>
      {touched && errors && (
        <p className="text-red-500 text-xs md:text-sm mt-1">{errors}</p>
      )}
    </div>
  );
};
