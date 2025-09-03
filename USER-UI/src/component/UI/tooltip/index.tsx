import {FC, useState} from "react";

export interface TooltipProps {
    children: React.ReactNode;
    content: React.ReactNode;
    position?: "top" | "bottom" | "left" | "right";
}

export const Tooltip: FC<TooltipProps> = ({
                                              children,
                                              content,
                                              position = "right",
                                          }) => {
    const [isVisible, setIsVisible] = useState(false);

    return (
        <div
            className="relative flex items-center"
            onMouseEnter={() => setIsVisible(true)}
            onMouseLeave={() => setIsVisible(false)}
        >
            {children}
            {isVisible && (
                <div
                    className={`absolute z-50 px-3 py-1 text-sm text-white bg-gray-900 rounded shadow-lg whitespace-nowrap transition-opacity duration-200 ${
                        position === "top"
                            ? "bottom-full left-1/2 transform -translate-x-1/2 mb-2"
                            : position === "bottom"
                                ? "top-full left-1/2 transform -translate-x-1/2 mt-2"
                                : position === "left"
                                    ? "right-full top-1/2 transform -translate-y-1/2 mr-2"
                                    : "left-full top-1/2 transform -translate-y-1/2 ml-2"
                    }`}
                >
                    {content}
                </div>
            )}
        </div>
    );
};

export const TooltipProvider: FC<{ children: React.ReactNode }> = ({
                                                                       children,
                                                                   }) => {
    return <>{children};</>;
};

export const TooltipTrigger: FC<{ children: React.ReactNode }> = ({
                                                                      children,
                                                                  }) => {
    return <>{children};</>;
};

export const TooltipContent: FC<{ children: React.ReactNode }> = ({
                                                                      children,
                                                                  }) => {
    return <>{children};</>;
};
