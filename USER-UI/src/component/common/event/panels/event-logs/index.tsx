import {FC} from "react";
import {IEventLogProps} from "../../../../../data/participants";

export interface IEventLogPanelProps {
    title: string;
    eventLogs: IEventLogProps[];
}

export const EventLogsPanel: FC<IEventLogPanelProps> = ({
                                                            title,
                                                            eventLogs,
                                                        }) => {
    return (
        <div>
            <h6 className="text-xl font-semibold font-Montserrat">
                {title}
            </h6>
            <div className="container mx-auto w-[40%] my-5">
                <div className="space-y-5">
                    {eventLogs.map((log) => (
                        <div className="relative bg-white dark:bg-gray-900 dark:text-white  p-5 border-2 rounded-lg">
                            <p className="text-sm border-l-2 pl-2 border-primary-500 -left-24 top-0 absolute font-semibold">
                                {log.time}
                            </p>
                            <p className="text-md text-gray-950 dark:text-gray-200">
                                {log.numberOfParticipants} Participants
                            </p>
                            <p className="text-md text-gray-500">
                                {log.description}
                            </p>
                            <p className="text-xs absolute -right-24 bottom-0 dark:bg-gray-950 bg-gray-300 text-gray-500 px-2 rounded-lg">
                                {log.date}
                            </p>
                        </div>
                    ))}
                </div>
            </div>
        </div>
    );
};
