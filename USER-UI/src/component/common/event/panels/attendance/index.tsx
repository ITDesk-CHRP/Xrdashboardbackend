import { FC } from "react";
import { AppTable } from "../../../../UI";

interface IEventParticipant {
  name: string;
  joinTime: string;
  leaveTime: string;
  inEventDuration: string;
  rank: number;
}

export interface IEventAttendancePanelProps {
  title: string;
  eventParticipants: IEventParticipant[];
  attendanceBoard: { title: string; value: string }[];
}

export const EventAttendancePanel: FC<IEventAttendancePanelProps> = ({
  title,
  eventParticipants,
  attendanceBoard,
}) => {
  return (
    <div className="">
      <h6 className="text-xl font-semibold font-Montserrat">{title}</h6>
      <div className="my-5 grid grid-cols-12 xl:grid-cols-4 lg:grid-cols-4 md:grid-cols-4 gap-5">
        {attendanceBoard.map(({ title, value }, i) => (
          <div
            key={i}
            className="border-2 border-gray-200 dark:border-gray-600 rounded-lg p-5"
          >
            <p className="text-2xl font-semibold">{value}</p>
            <span className="block text-sm text-gray-500">{title}</span>
          </div>
        ))}
      </div>
      <div>
        <AppTable
          data={eventParticipants}
          columns={[
            {
              accessorKey: "name",
            },
            {
              accessorKey: "joinTime",
              header: "Join Time",
              meta: {
                className: "text-gray-500",
              },
            },
            {
              accessorKey: "leaveTime",
              header: "Leave Time",
              meta: {
                className: "text-gray-500",
              },
            },
            {
              accessorKey: "inEventDuration",
              header: "In Event Duration",
              meta: {
                className: "text-gray-500",
              },
            },
            {
              accessorKey: "rank",
              meta: {
                className: "text-gray-500",
              },
            },
            {
              accessorKey: "action",
              header: "certificate",
              meta: {
                className: "flex justify-end w-full border border-red-500",
              },
              cell: () => {
                return (
                  <button
                    onClick={() => {}}
                    className="py-1 px-5 bg-primary-500 text-white rounded-lg"
                  >
                    Print
                  </button>
                );
              },
            },
          ]}
        />
      </div>
    </div>
  );
};
