import {
  Combobox,
  ComboboxInput,
  ComboboxOption,
  ComboboxOptions,
} from "@headlessui/react";
import { FC, useState } from "react";

export interface AppComboBoxProps {
  options: { id: string; name: string }[];
  label?: string;
  selection: (value: string) => void;
  placeholder?: string;
  touched?: boolean;
  errors?: string;
  disabled?: boolean;
  multiSelect?: boolean;
  value?: string;
}

export const AppComboBox: FC<AppComboBoxProps> = ({
  options,
  label,
  selection,
  placeholder = "Search...",
  touched,
  errors,
  disabled,
  value,
  multiSelect = false,
  ...rest
}) => {
  const [selected, setSelected] = useState<{ id: string; name: string } | null>(
    null
  );
  const [query, setQuery] = useState(value || "");
  const [open, setOpen] = useState(false);

  const filteredOptions = options.filter((option) =>
    option.name.toLowerCase().includes(query.toLowerCase())
  );

  const displayOptions =
    query === "" ? options.slice(0, 5) : filteredOptions.slice(0, 5);

  const highlightText = (text: string) => {
    if (!query) return text;
    const parts = text.split(new RegExp(`(${query})`, "gi"));
    return parts.map((part, index) =>
      part.toLowerCase() === query.toLowerCase() ? (
        <span key={index} className="text-black font-semibold">
          {part}
        </span>
      ) : (
        part
      )
    );
  };

  return (
    <div className="relative w-full">
      {/*{label && (*/}
      {/*  <label className="block text-sm text-gray-600 mb-1">{label}</label>*/}
      {/*)}*/}
      <Combobox
        disabled={disabled}
        value={selected}
        onChange={(option) => {
          setSelected(option);
          selection(option?.id || "");
          setOpen(false);
          setQuery(multiSelect ? "" : option?.name || "");
        }}
        {...rest}
      >
        <div className="relative">
          <ComboboxInput
            disabled={disabled}
            type="text"
            placeholder={placeholder}
            className="w-full px-4 py-2.5 text-sm border-2 border-gray-300 rounded-md focus:outline-none"
            value={query}
            onChange={(event) => {
              setQuery(event.target.value);
              setOpen(true);
            }}
            onFocus={() => setOpen(true)}
            onBlur={() => setTimeout(() => setOpen(false), 200)}
            onKeyDown={(e) => {
              if (e.key === "Escape") setOpen(false);
              if (e.key === "ArrowDown") setOpen(true);
            }}
          />
        </div>

        {open && displayOptions.length > 0 && (
          <ComboboxOptions className="absolute z-10 w-full bg-white dark:bg-gray-800 mt-2 border dark:border-gray-700 rounded-md shadow-md">
            {displayOptions.map((option) => (
              <ComboboxOption
                key={option.id}
                value={option}
                className="p-2 hover:bg-primary/10 text-gray-500 cursor-pointer rounded-md"
              >
                {highlightText(option.name)}
              </ComboboxOption>
            ))}
          </ComboboxOptions>
        )}

        {open && displayOptions.length === 0 && (
          <div className="absolute z-10 w-full bg-white dark:bg-gray-800 mt-2 border dark:border-gray-700 rounded-md shadow-md p-2 text-gray-500">
            No results found
          </div>
        )}
      </Combobox>
      {touched && errors && (
        <p className="text-red-500 text-sm mt-1">{errors}</p>
      )}
    </div>
  );
};
