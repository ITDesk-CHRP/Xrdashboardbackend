import { FC } from "react";
import { AiOutlineCalendar, AiOutlineClockCircle } from "react-icons/ai";
import { IoPeopleOutline } from "react-icons/io5";
import { MdOutlineContactPage, MdOutlineLocationOn } from "react-icons/md";
import { AppButton } from "../../../../UI";
import { BiNote, BiShare } from "react-icons/bi";
import moment from "moment";
import { useNavigate } from "react-router-dom";
import CountDown from "../../../../UI/count-down";

export interface IEventDetailPanelProps {
  title: string;
  handleTab: (index: number) => void;
  employeesData: {
    name: string;
    response: string;
  }[];
  date: string;
  time: string;
  location: string;
  noOfParticipants: string;
  description?: string;
  organizer: {
    name: string;
    image: string;
    position: string;
  };
  eventId: string;
  eventStartDate: string;
}

export const EventDetailPanel: FC<IEventDetailPanelProps> = ({
  title,
  handleTab,
  employeesData,
  time,
  location,
  noOfParticipants,
  description,
  organizer,
  date,
  eventId,
  eventStartDate,
}) => {
  const navigate = useNavigate();
  return (
    <div className="grid grid-cols-12 gap-0">
      <div className="col-span-12 xl:col-span-8 lg:col-span-8 md:col-span-8 px-5">
        <h6 className="text-xl font-semibold font-Montserrat">{title}</h6>
        <div className="mt-5 space-y-3">
          <div className="flex items-center gap-3 text-gray-500">
            <AiOutlineCalendar className="size-6" />
            <p className="text-md">{date}</p>
          </div>
          <div className="flex items-center gap-3 text-gray-500">
            <AiOutlineClockCircle className="size-6" />
            <p className="text-md">{time}</p>
          </div>
          <div className="flex items-center gap-3 text-gray-500">
            <MdOutlineLocationOn className="size-6" />
            <p className="text-md">{location}</p>
          </div>
          <div className="flex items-center gap-3 text-gray-500">
            <IoPeopleOutline className="size-6" />
            <p className="text-md">{noOfParticipants} Participants</p>
          </div>
          {description && (
            <div className="flex items-start gap-3 text-gray-500">
              <MdOutlineContactPage className="size-6" />
              <div className="flex-1">
                <p className="text-md">{description}</p>
              </div>
            </div>
          )}
        </div>
        <div className="mt-5 flex justify-end gap-5 items-center">
          <CountDown eventStartDate={new Date(eventStartDate)} />
          <AppButton
            primary
            onClick={() => {
              navigate(
                `/events/invitations?eventId=${eventId}&eventName=${title}`
              );
            }}
          >
            Invite
          </AppButton>
          <AppButton primary Icon={BiShare}>
            Share details
          </AppButton>
          <AppButton
            muted
            Icon={BiNote}
            onClick={() => {
              handleTab(2);
            }}
          >
            Notes
          </AppButton>
        </div>
      </div>
      <div className="col-span-12 border-l dark:border-gray-600 pl-5  border-opacity-50 xl:col-span-4 lg:col-span-4 md:col-span-4">
        <h6 className="text-xl font-semibold font-Montserrat">Tracking</h6>
        <div className="flex p-3 items-center mt-5 gap-5 border-2 border-primary-500 border-opacity-50 rounded-lg">
          <img src={organizer.image} className="size-10 rounded-full" alt="" />
          <div>
            <p className="text-xl">{organizer.name}</p>
            <p className="text-sm text-primary-500 uppercase font-semibold">
              {organizer.position}
            </p>
          </div>
        </div>
        <div className="mt-5 pt-5 border-t-2 dark:border-gray-700">
          <div className="flex items-center gap-3">
            <IoPeopleOutline className="size-6" />
            <h6 className="text-xl font-semibold font-Montserrat">
              Participants
            </h6>
          </div>
          <div className="space-y-5 mt-5">
            {employeesData.map(({ name, response }, i) => (
              <div key={i}>
                <div className="flex items-center gap-3">
                  <img
                    src="https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcTnSA1zygA3rubv-VK0DrVcQ02Po79kJhXo_A&s"
                    className="size-8 rounded-full"
                    alt=""
                  />
                  <div className="flex items-start justify-between flex-1">
                    <div>
                      <p className="text-lg">{name}</p>
                      <p className="uppercase text-sm text-gray-500">
                        {response}
                      </p>
                    </div>
                    <p className="text-xs text-gray-500">
                      {moment(new Date()).fromNow()}
                    </p>
                  </div>
                </div>
              </div>
            ))}
          </div>
        </div>
      </div>
    </div>
  );
};
