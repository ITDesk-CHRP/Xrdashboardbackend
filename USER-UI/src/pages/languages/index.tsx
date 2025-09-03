import {ColumnDef} from "@tanstack/react-table";
import {AppTable, PageTitle} from "../../component";
import {useLanguageSlice} from "../../redux/slice";
import {BiEdit} from "react-icons/bi";

export const LanguagesPage = () => {
    const {languages} = useLanguageSlice();

    const columns: ColumnDef<(typeof languages)[0]>[] = [
        {
            accessorKey: "ID",
            meta: {
                className: "w-[100px]",
            },
            cell: ({row}: { row: { index: number } }) => {
                return <p>{row.index + 1}</p>;
            },
        },
        {
            accessorKey: "languageName",
            header: "Name",
            meta: {
                className: "font-semibold",
            },
        },
        {
            accessorKey: "action",
            header: "Action",
            meta: {
                className: "w-[5rem]",
            },
            cell: () => {
                return (
                    <div className="flex justify-center gap-3">
                        <button className="p-2 bg-gray-300 dark:bg-gray-900 rounded-lg">
                            <BiEdit className="size-6"/>
                        </button>
                    </div>
                );
            },
        },
    ];
    return (
        <div>
            <PageTitle
                title="Languages"
                rightActions={[
                    {
                        buttonTitle: "New Language", action: () => {
                        }
                    },
                ]}
            />
            <div className="my-5">
                <AppTable
                    columns={columns as ColumnDef<unknown>[]}
                    data={languages}
                />
            </div>
        </div>
    );
};
