import {FC} from "react";
import {IEventNoteProps} from "../../../../../data/participants";
import moment from "moment";
import {AppButton, AppInput} from "../../../../UI";

export interface IEventNotePanelProps {
    title: string;
    eventNotes: IEventNoteProps[];
}

export const EventNotePanel: FC<IEventNotePanelProps> = ({
                                                             title,
                                                             eventNotes,
                                                         }) => {
    return (
        <div>
            <h6 className="text-xl font-semibold font-Montserrat">
                {title}
            </h6>
            <div className="container mx-auto w-[60%] p-3 my-5 bg-slate-100 dark:bg-slate-950">
                <div className="space-y-3">
                    {eventNotes.map((note) => (
                        <div key={note.id} className="p-5 bg-white dark:bg-slate-900">
                            <p className="text-md font-semibold">
                                {note.title}
                            </p>
                            <p className="text-sm text-gray-500">
                                {note.description}
                            </p>
                            <p className="text-xs text-gray-500">
                                {moment(note.timestamp).format("lll")}
                            </p>
                        </div>
                    ))}
                </div>
                <div className="mt-10 space-y-5 rounded-lg p-5 bg-white dark:bg-slate-800">
                    <AppInput label="Enter Note title"/>
                    <AppInput label="Enter Note description"/>
                    <div className="flex justify-end">
                        <AppButton primary>Save Note</AppButton>
                    </div>
                </div>
            </div>
        </div>
    );
};
