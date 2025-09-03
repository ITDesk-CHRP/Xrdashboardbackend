import { INewEventProps } from "../interface";

export const EventValidation = (
    eventInput: INewEventProps,
    setErrors: React.Dispatch<React.SetStateAction<INewEventProps>>
) => {
    const newErrors = {} as INewEventProps;

    if (!eventInput.eventTitle)
        newErrors.eventTitle = "Event title is required";

    if (!eventInput.eventStartDate)
        newErrors.eventStartDate = "Event start date is required";
    if (!eventInput.eventEndDate)
        newErrors.eventEndDate = "Event end date is required";

    setErrors(newErrors);

    return Object.keys(newErrors).length === 0;
};
