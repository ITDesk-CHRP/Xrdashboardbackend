import { Tab, TabGroup, TabList, TabPanel, TabPanels } from "@headlessui/react";
import {
  EventAttendancePanel,
  EventDetailPanel,
  EventLogsPanel,
  EventNotePanel,
  PageTitle,
} from "../../../component";
import clsx from "clsx";
import { setCurrentTab, useEventSlice } from "../../../redux/slice";
import { useAppDispatch } from "../../../redux/store";
import {
  attendanceBoardData,
  employeesData,
  eventLogs,
  eventNotes,
  eventParticipants,
} from "../../../data/participants";
import moment from "moment";

export const EventDetailsPage = () => {
  const { eventDetails } = useEventSlice();

  const dispatch = useAppDispatch();

  const handleTab = (index: number) => {
    dispatch(setCurrentTab(index));
  };

  return (
    <div>
      <PageTitle title="Event details" />
      <div className="p-3 bg-white dark:bg-gray-900 rounded-lg mt-5">
        <div>
          <TabGroup>
            <TabList
              className={() =>
                clsx(
                  "space-x-3 w-full flex justify-between border-b dark:border-gray-600 pb-2"
                )
              }
            >
              <Tab
                onClick={() => {
                  handleTab(0);
                }}
                className={({ selected, hover }) =>
                  clsx(
                    "px-3 py-1 rounded-lg text-center text-sm flex-1 focus:outline-none text-gray-500 dark:text-gray-300",
                    selected &&
                      "text-primary-500 bg-primary-100 dark:bg-primary-800 dark:text-primary-200",
                    hover &&
                      "text-primary-500 bg-primary-100 dark:bg-primary-800 dark:text-primary-200"
                  )
                }
              >
                Details
              </Tab>
              <Tab
                className={({ selected, hover }) =>
                  clsx(
                    "px-3 py-1 rounded-lg text-center text-sm flex-1 focus:outline-none text-gray-500",

                    selected &&
                      "text-primary-500 bg-primary-100 dark:bg-primary-800 dark:text-primary-200",
                    hover &&
                      "text-primary-500 bg-primary-100 dark:bg-primary-800 dark:text-primary-200"
                  )
                }
                onClick={() => {
                  handleTab(1);
                }}
              >
                Attendance
              </Tab>
              <Tab
                className={({ selected, hover }) =>
                  clsx(
                    "px-3 py-1 rounded-lg text-center text-sm flex-1 focus:outline-none text-gray-500",

                    selected &&
                      "text-primary-500 bg-primary-100 dark:bg-primary-800 dark:text-primary-200",
                    hover &&
                      "text-primary-500 bg-primary-100 dark:bg-primary-800 dark:text-primary-200"
                  )
                }
                onClick={() => {
                  handleTab(2);
                }}
              >
                Notes
              </Tab>
              <Tab
                className={({ selected, hover }) =>
                  clsx(
                    "px-3 py-1 rounded-lg text-center text-sm flex-1 focus:outline-none text-gray-500",

                    selected &&
                      "text-primary-500 bg-primary-100 dark:bg-primary-800 dark:text-primary-200",
                    hover &&
                      "text-primary-500 bg-primary-100 dark:bg-primary-800 dark:text-primary-200"
                  )
                }
                onClick={() => {
                  handleTab(3);
                }}
              >
                Event Logs
              </Tab>
            </TabList>
            <TabPanels className={"mt-5"}>
              <TabPanel>
                <EventDetailPanel
                  eventStartDate={eventDetails?.starteDate as string}
                  eventId={eventDetails?.eventId as string}
                  description={eventDetails?.description}
                  employeesData={employeesData}
                  handleTab={handleTab}
                  location="456 MG Road, Indiranagar, Bengaluru, Karnataka, 560038, Indias"
                  noOfParticipants={
                    eventDetails?.totalParticipates.toString() as string
                  }
                  organizer={{
                    image:
                      "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcTnSA1zygA3rubv-VK0DrVcQ02Po79kJhXo_A&s",
                    name: "Jhon Doe",
                    position: "CEO",
                  }}
                  date={moment(eventDetails?.starteDate).format("ll")}
                  time={moment(eventDetails?.starteDate).format("hh:mm A")}
                  title={eventDetails?.eventTitle as string}
                />
              </TabPanel>
              <TabPanel>
                <EventAttendancePanel
                  title="Attendance / Employees"
                  attendanceBoard={attendanceBoardData}
                  eventParticipants={eventParticipants}
                />
              </TabPanel>
              <TabPanel>
                <EventNotePanel title="Notes" eventNotes={eventNotes} />
              </TabPanel>
              <TabPanel>
                <EventLogsPanel title="Event Log" eventLogs={eventLogs} />
              </TabPanel>
            </TabPanels>
          </TabGroup>
        </div>
      </div>
    </div>
  );
};
