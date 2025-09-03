import {AiOutlineLoading} from "react-icons/ai";

export const AppLoader = () => {
    return (
        <div className="flex items-center justify-center h-[300px]">
            <AiOutlineLoading className="animate-spin size-20 fill-primary-500"/>
        </div>
    );
};
