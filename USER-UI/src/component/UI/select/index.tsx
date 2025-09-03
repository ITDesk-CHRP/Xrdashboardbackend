import { Select, SelectProps } from "@headlessui/react";
import { FC } from "react";

export interface AppSelectProps {
  options: {
    value: string;
    title: string;
    selected?: boolean;
    name?: string;
  }[];
  label?: string;

  errors?: string;
  touched?: boolean;
}

export const AppSelect: FC<AppSelectProps & SelectProps> = ({
  options,
  label,
  touched,
  errors,
  defaultValue,
  value,
  ...rest
}) => {
  return (
    <div className="flex-1 w-full">
      {/*{label && (*/}
      {/*  <label className="text-gray-600 capitalize" htmlFor={label}>*/}
      {/*    {label}*/}
      {/*  </label>*/}
      {/*)}*/}
      <Select
        className="flex border-2 rounded-lg items-center gap-5 w-full py-[0.5rem] px-[0.85rem] focus:outline-none border-gray-300  focus:border-gray-200"
        name="status"
        aria-label="Project status"
        defaultValue={defaultValue || value}
        {...rest}
      >
        <option value="" selected disabled>
          Select {label}
        </option>
        {options.map(({ title, value, selected }, i) => (
          <option key={i} value={value} selected={selected}>
            {title}
          </option>
        ))}
      </Select>
      {touched && errors && (
        <p className="text-red-500 text-xs md:text-sm mt-1">{errors}</p>
      )}
    </div>
  );
};
