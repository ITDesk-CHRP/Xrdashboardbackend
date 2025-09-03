import {
  AppButton,
  AppComboBox,
  AppInput,
  AppLoader,
  AppModal,
  PageTitle,
} from "../../../component";
import FullCalendar from "@fullcalendar/react";
import dayGridPlugin from "@fullcalendar/daygrid";
import timeGridPlugin from "@fullcalendar/timegrid";
import interactionPlugin, { DateClickArg } from "@fullcalendar/interaction";
import { ChangeEvent, useEffect, useMemo, useState } from "react";
import moment from "moment";
import {
  eventType,
  handleDetailsModal,
  handleEventFilter,
  handleNewEventModal,
  handleSelectedModule,
  handleViewMode,
  listType,
  RemoveSelectedModule,
  setAppError,
  setEventDetails,
  setEventInput,
  setEvents,
  useAppSlice,
  useEventSlice,
  ViewModeOptions,
} from "../../../redux/slice";
import { useAppDispatch } from "../../../redux/store";
import { BiCalendar, BiUserCheck } from "react-icons/bi";
import { useNavigate } from "react-router-dom";
import { Textarea } from "@headlessui/react";
import { IEventProps, INewEventProps } from "../../../interface";
import {
  useCreateNewEventMutation,
  useGetAllEventQuery,
} from "../../../redux/api";
import { decodeToken, extractServerError } from "../../../utils";
import { EventValidation } from "../../../validation";
import { toast } from "react-toastify";
import clsx from "clsx";
import { TbX } from "react-icons/tb";

export const EventPage = () => {
  const {
    detailsModel,
    newEventModal,
    eventInputs,
    eventDetails,
    viewMode,
    filter,
    filteredEvents,
    selectedModule,
  } = useEventSlice();
  const dispatch = useAppDispatch();
  const navigate = useNavigate();

  const { appSession } = useAppSlice();
  const decodedToken = decodeToken(appSession as string);
  const [errors, setErrors] = useState<INewEventProps>({} as INewEventProps);

  const { data, isSuccess, isLoading } = useGetAllEventQuery();
  const [
    Create,
    {
      isError: isNewError,
      error: newError,
      data: newData,
      isLoading: isNewLoading,
      isSuccess: isNewSuccess,
    },
  ] = useCreateNewEventMutation();

  useEffect(() => {
    if (isNewError && newError) {
      const errData = extractServerError(newError);
      if (errData && !errData.IsSuccess) {
        dispatch(setAppError(errData.ResponseCode));
      }
    }
  }, [isNewError, newError, dispatch]);

  useEffect(() => {
    if (isNewSuccess) {
      toast.success(newData?.responseMessages as string);
      navigate(
        `/events/invitations?eventId=${
          (newData.data as IEventProps).eventId
        }&eventName=${(newData.data as IEventProps).eventTitle}`
      );
    }
  }, [isNewSuccess, newData, navigate]);

  useEffect(() => {
    if (isSuccess && data?.data) {
      dispatch(setEvents(data.data as IEventProps[]));
    }
  }, [dispatch, data, isSuccess]);

  const handleSubmit = async () => {
    if (!EventValidation(eventInputs, setErrors)) return console.log(errors);

    await Create({
      departmentId: eventInputs.departmentId,
      designationId: eventInputs.designationId,
      eventDescription: eventInputs.eventDescription,
      eventEndDate: eventInputs.eventEndDate,
      eventStartDate: eventInputs.eventStartDate,
      eventTitle: eventInputs.eventTitle,
      eventLocation: eventInputs.eventLocation,
      isOnlineMeeting: eventInputs.isOnlineMeeting,
      createdBy: decodedToken?.UserId as string,
      sessionId: decodedToken?.SessionId as string,
    });
  };

  const correctedDateValue = filter.selectedDate
    ? moment(filter.selectedDate).format("YYYY-MM-DD")
    : "";

  const handleDateChange = (e: ChangeEvent<HTMLInputElement>) => {
    const parsedDate = moment(e.target.value, "YYYY-MM-DD", true);
    if (parsedDate.isValid()) {
      dispatch(
        handleEventFilter({
          ...filter,
          selectedDate: parsedDate.toDate(),
        })
      );
    } else {
      toast.error("Invalid date format. Please select a valid date.");
    }
  };

  const eventData = useMemo(() => {
    return (
      filteredEvents?.map(
        ({
          endDate,
          eventId,
          eventTitle,
          starteDate,
          description,
          totalParticipates,
        }) => ({
          id: eventId,
          title: eventTitle,
          start: moment(starteDate).toISOString(),
          end: moment(endDate).toISOString(),
          allDay: true,
          extendedProps: {
            description,
            totalParticipates,
            startDate: starteDate,
            endDate,
          },
        })
      ) || []
    );
  }, [filteredEvents]);

  const handleDateClick = (event: DateClickArg) => {
    console.log(event);
    dispatch(handleNewEventModal(true));
  };

  const eventDetailsData = eventDetails || {
    eventTitle: "No Title",
    description: "No Description",
    starteDate: new Date(),
    endDate: new Date(),
    totalParticipates: 0,
    eventId: "none",
  };
  return (
    <div>
      <PageTitle
        rightActions={[
          {
            action: () => dispatch(handleNewEventModal(true)),
            buttonTitle: "New event",
            primary: true,
          },
        ]}
        title="Manage Events"
      />
      <div className="flex justify-between items-center">
        {ViewModeOptions && (
          <div className="flex gap-5 items-center my-5">
            {ViewModeOptions.map((element: string) => (
              <button
                className={clsx(
                  element === viewMode
                    ? "bg-primary-500 text-white"
                    : "bg-gray-300 dark:bg-gray-700",
                  "capitalize text-sm px-2 py-1 rounded-lg"
                )}
                onClick={() =>
                  dispatch(handleViewMode(element as "list" | "calendar"))
                }
                key={element}
              >
                {element}
              </button>
            ))}
          </div>
        )}
        <div className="flex items-center gap-4">
          {eventType.map((option, i) => (
            <div key={i}>
              <button
                className={clsx(
                  "capitalize",
                  filter.selectedType === option && "text-primary-500"
                )}
                onClick={() => {
                  dispatch(
                    handleEventFilter({
                      ...filter,
                      selectedType: option,
                    })
                  );
                }}
              >
                {option}
              </button>
            </div>
          ))}
        </div>
      </div>

      {isLoading && <AppLoader />}
      {!isLoading && viewMode === "list" && (
        <div className="space-y-5">
          <div className="flex flex-row justify-between items-end">
            <div>
              <AppInput
                value={correctedDateValue}
                onChange={handleDateChange}
                type="date"
                label="Custom Date"
              />
            </div>
            <div className="flex flex-row justify-end items-center gap-3">
              {listType.map((listType) => (
                <AppButton
                  textUppercase
                  onClick={() => {
                    dispatch(
                      handleEventFilter({
                        ...filter,
                        listType,
                      })
                    );
                  }}
                  textPrimary={filter.listType !== listType}
                  primary={filter.listType === listType}
                >
                  {listType}
                </AppButton>
              ))}
            </div>
          </div>
          {filteredEvents?.length ? (
            (filteredEvents as IEventProps[])?.map(
              (
                {
                  eventTitle,
                  eventId,
                  description,
                  totalParticipates,
                  endDate,
                  starteDate,
                },
                i
              ) => (
                <div
                  key={i}
                  className="bg-gray-300 dark:bg-gray-800 rounded-xl p-4 flex items-center justify-between"
                >
                  <div>
                    <h5 className="text-xl font-semibold capitalize">
                      {eventTitle}
                    </h5>
                    <p className="text-sm text-gray-600">
                      {moment(starteDate).calendar(null, {
                        sameDay: "[Today at] h:mm A",
                        nextDay: "[Tomorrow at] h:mm A",
                        nextWeek: "dddd [at] h:mm A",
                        lastDay: "[Yesterday at] h:mm A",
                        lastWeek: "[Last] dddd [at] h:mm A",
                        sameElse: "MMMM D, YYYY [at] h:mm A",
                      })}{" "}
                      -
                      {moment(endDate).calendar(null, {
                        sameDay: "[Today at] h:mm A",
                        nextDay: "[Tomorrow at] h:mm A",
                        nextWeek: "dddd [at] h:mm A",
                        lastDay: "[Yesterday at] h:mm A",
                        lastWeek: "[Last] dddd [at] h:mm A",
                        sameElse: "MMMM D, YYYY [at] h:mm A",
                      })}
                    </p>
                  </div>
                  <div>
                    <AppButton
                      onClick={() => {
                        dispatch(handleDetailsModal(true));
                        dispatch(
                          setEventDetails({
                            eventTitle,
                            starteDate,
                            endDate,
                            eventId,
                            description,
                            totalParticipates,
                          })
                        );
                      }}
                    >
                      View
                    </AppButton>
                  </div>
                </div>
              )
            )
          ) : (
            <div className="bg-gray-300 rounded-xl p-4 flex items-center justify-center">
              <p className="capitalize">
                No {filter.selectedType.toString()} Event found!
              </p>
            </div>
          )}
        </div>
      )}
      {!isLoading && viewMode === "calendar" && (
        <div className="py-5 px-5 mt-10 bg-white dark:bg-gray-800 rounded-lg">
          <FullCalendar
            dateClick={handleDateClick}
            plugins={[dayGridPlugin, timeGridPlugin, interactionPlugin]}
            headerToolbar={{
              left: "prev,next today",
              center: "title",
              right: "dayGridMonth,timeGridWeek,timeGridDay",
            }}
            initialView="dayGridMonth"
            eventClassNames="w-[200px] dark:border-none"
            editable={true}
            selectable={true}
            selectMirror={true}
            dayMaxEvents={true}
            events={eventData}
            eventClick={(e) => {
              dispatch(handleDetailsModal(true));
              const details = e.event._def;
              dispatch(
                setEventDetails({
                  description: details.extendedProps.details,
                  starteDate: details.extendedProps.startDate,
                  eventId: details.publicId,
                  eventTitle: details.title,
                  totalParticipates: details.extendedProps.totalParticipates,
                  endDate: details.extendedProps.endDate,
                })
              );
            }}
          />
        </div>
      )}
      <AppModal
        isOpen={detailsModel}
        onClose={() => dispatch(handleDetailsModal(false))}
        modalTitle="Event Details"
        modalAction={() => {
          navigate(`/event-details?eventId=${eventDetailsData.eventId}`);
          dispatch(handleDetailsModal(false));
        }}
        btnTitle="Show More Details"
        modalSize="sm"
        saveLoader={false}
      >
        <div>
          <h6 className="text-xl capitalize font-semibold">
            {eventDetailsData.eventTitle}
          </h6>
          <p className="text-gray-500">{eventDetailsData.description}</p>
          <div className="my-5 space-y-2">
            <div className="flex items-center gap-3">
              <BiCalendar className="size-8" />
              <p className="text-gray-500 text-sm">
                {moment(eventDetailsData.starteDate).format("lll")}
              </p>
            </div>
            <div className="flex items-center gap-3">
              <BiUserCheck className="size-8" />
              <p className="text-gray-500 text-sm">
                {eventDetailsData.totalParticipates} Participants
              </p>
            </div>
          </div>
        </div>
      </AppModal>
      <AppModal
        isOpen={newEventModal}
        onClose={() => dispatch(handleNewEventModal(false))}
        modalAction={handleSubmit}
        modalTitle="Create new event"
        btnTitle="Save"
        modalSize="lg"
        saveLoader={isNewLoading}
      >
        <div className="space-y-5">
          <div className="flex items-end gap-2.5 uppercase">
            <div className="flex-1">
              <AppInput
                errors={errors.eventTitle}
                touched={!!errors.eventTitle}
                label="Event title"
                placeholder="Enter title"
                value={eventInputs.eventTitle}
                onChange={(e) =>
                  dispatch(
                    setEventInput({
                      ...eventInputs,
                      eventTitle: e.target.value,
                    })
                  )
                }
              />
            </div>
          </div>
          <div className="flex  flex-wrap gap-2.5 uppercase">
            <div className="flex-1">
              <AppInput
                errors={errors.eventStartDate}
                touched={!!errors.eventStartDate}
                label="Start date"
                value={eventInputs.eventStartDate}
                onChange={(e) => {
                  dispatch(
                    setEventInput({
                      ...eventInputs,
                      eventStartDate: e.target.value,
                    })
                  );
                }}
                type="datetime-local"
              />
            </div>
            <div className="flex-1">
              <AppInput
                errors={errors.eventEndDate}
                touched={!!errors.eventEndDate}
                label="End date"
                type="datetime-local"
                value={eventInputs.eventEndDate}
                onChange={(e) => {
                  dispatch(
                    setEventInput({
                      ...eventInputs,
                      eventEndDate: e.target.value,
                    })
                  );
                }}
              />
            </div>
          </div>
          <div className="space-y-2">
            <Textarea
              value={eventInputs.eventDescription}
              onChange={(e) => {
                dispatch(
                  setEventInput({
                    ...eventInputs,
                    eventDescription: e.target.value,
                  })
                );
              }}
              placeholder="Enter description"
              rows={4}
              className="flex appearance-none rounded-lg items-center w-full py-[0.5rem] px-[0.85rem] pr-10 focus:outline-none border"
            />
            {errors.eventDescription && (
              <p className="text-red-500 text-md uppercase">
                {errors.eventDescription}
              </p>
            )}
          </div>
          <AppComboBox
            multiSelect
            selection={(module) => {
              if (module !== "") {
                return dispatch(
                  handleSelectedModule({
                    name: module,
                  })
                );
              } else {
                return null;
              }
            }}
            placeholder="Select Module"
            options={[
              {
                id: "Safety & Compliance Training",
                name: "Safety & Compliance Training",
              },
              {
                id: "Quality Control Procedures",
                name: "Quality Control Procedures",
              },
              {
                id: "Machine Operation & Maintenance",
                name: "Machine Operation & Maintenance",
              },
              {
                id: "Lean Manufacturing & 5S",
                name: "Lean Manufacturing & 5S",
              },
              { id: "Workplace Ergonomics", name: "Workplace Ergonomics" },
              {
                id: "Material Handling & Logistics",
                name: "Material Handling & Logistics",
              },
              {
                id: "Electrical & Mechanical Safety",
                name: "Electrical & Mechanical Safety",
              },
              {
                id: "Production Planning & Scheduling",
                name: "Production Planning & Scheduling",
              },
              { id: "Inventory Management", name: "Inventory Management" },
              {
                id: "First Aid & Emergency Response",
                name: "First Aid & Emergency Response",
              },
              {
                id: "Hazardous Material Handling",
                name: "Hazardous Material Handling",
              },
              {
                id: "Process Optimization & Efficiency",
                name: "Process Optimization & Efficiency",
              },
              {
                id: "Equipment Calibration & Testing",
                name: "Equipment Calibration & Testing",
              },
              {
                id: "Energy Management & Sustainability",
                name: "Energy Management & Sustainability",
              },
              {
                id: "Problem Solving & Root Cause Analysis",
                name: "Problem Solving & Root Cause Analysis",
              },
              {
                id: "Automation & Robotics Training",
                name: "Automation & Robotics Training",
              },
              {
                id: "Supply Chain & Vendor Management",
                name: "Supply Chain & Vendor Management",
              },
              {
                id: "Product Assembly & Packaging",
                name: "Product Assembly & Packaging",
              },
            ]}
          />
          {selectedModule.length > 0 && (
            <div>
              {selectedModule.map(({ name }, i) => (
                <div className="flex items-center justify-between w-full">
                  <p className="text-sm" key={name}>
                    <span className="mr-3">{i + 1}.</span>
                    {name}
                  </p>
                  <button
                    onClick={() => dispatch(RemoveSelectedModule({ name }))}
                    className="p-2 text-red-500"
                  >
                    <TbX />
                  </button>
                </div>
              ))}
            </div>
          )}
        </div>
      </AppModal>
    </div>
  );
};
