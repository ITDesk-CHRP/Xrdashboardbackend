import {FC, useEffect, useState} from "react";
import moment from "moment";

interface CountdownTimerProps {
    eventStartDate: Date;
}

const CountdownTimer: FC<CountdownTimerProps> = ({eventStartDate}) => {
    const calculateTimeLeft = () => {
        const difference = moment(eventStartDate).diff(moment());
        if (difference <= 0) {
            return {hours: 0, minutes: 0, seconds: 0};
        }
        return {
            hours: Math.floor(moment.duration(difference).asHours()),
            minutes: moment.duration(difference).minutes(),
            seconds: moment.duration(difference).seconds(),
        };
    };

    const [timeLeft, setTimeLeft] = useState(calculateTimeLeft());

    useEffect(() => {
        const timer = setInterval(() => {
            setTimeLeft(calculateTimeLeft());
        }, 1000);

        return () => clearInterval(timer);
    }, [eventStartDate]);

    return (
        <p className="text-xl font-semibold">
            {String(timeLeft.hours).padStart(2, "0")}:
            {String(timeLeft.minutes).padStart(2, "0")}:
            {String(timeLeft.seconds).padStart(2, "0")}
        </p>
    );
};

export default CountdownTimer;
