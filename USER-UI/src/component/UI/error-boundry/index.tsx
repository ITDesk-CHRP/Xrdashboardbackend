import {ReactNode, useEffect, useState} from "react";
import {AppButton} from "../button";
import {ErrorSvg} from "../../../assets/error-svg";
import {MdOutlineBugReport} from "react-icons/md";

interface ErrorBoundaryProps {
    children: ReactNode;
}

export default function ErrorBoundary({children}: ErrorBoundaryProps) {
    const [appError, setAppError] = useState<string | null>(null);

    useEffect((): () => void => {
        const handleError: (error: { message: string }) => void = (error: { message: string }) => {
            console.error("Error Caught by Error Boundary:", error);
            setAppError(error?.message || "An unexpected error occurred.");
        };

        const errorListener = (event: ErrorEvent) => {
            event.preventDefault();
            handleError(event.error);
        };

        const rejectionListener = (event: PromiseRejectionEvent) => {
            event.preventDefault();
            handleError(event.reason);
        };

        window.addEventListener("error", errorListener);
        window.addEventListener("unhandledrejection", rejectionListener);

        return () => {
            window.removeEventListener("error", errorListener);
            window.removeEventListener(
                "unhandledrejection",
                rejectionListener
            );
        };
    }, []);

    if (appError) {
        return (
            <div className="h-screen flex items-center justify-center flex-col space-y-5">
                <ErrorSvg/>
                <h1 className="text-2xl font-bold text-gray-600">
                    Oops! Something went wrong.
                </h1>
                <p className="text-red-500 mt-2">ERROR - {appError}</p>
                <div className="flex items-center gap-5 mt-5">
                    <AppButton onClick={() => setAppError(null)} primary>
                        Back to site
                    </AppButton>
                    <AppButton Icon={MdOutlineBugReport} danger>
                        Report a problem
                    </AppButton>
                </div>
            </div>
        );
    }

    return children;
}
