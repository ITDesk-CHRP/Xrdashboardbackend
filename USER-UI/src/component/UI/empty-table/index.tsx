import {FC} from "react";
import NoData from "../../../assets/no-data.svg";
import {AppButton} from "../button";

export interface EmptyComponentProps {
    title?: string;
    newAction?: () => void;
}

export const EmptyComponent: FC<EmptyComponentProps> = ({
                                                            title,
                                                            newAction,
                                                        }) => {
    return (
        <div className="flex flex-col gap-5 items-center justify-center h-[300px]">
            <div className="w-[200px]">
                <img src={NoData} alt={""}/>
            </div>
            <p className="text-gray-500">
                {title ? title : "No data found"}
            </p>
            <AppButton primary onClick={newAction}>
                Create New
            </AppButton>
        </div>
    );
};
