import {Link} from "react-router-dom";
import SecuritySvg from "../../../assets/security.svg";
import {AppButton} from "../../../component";

export const AuthErrorPage = () => {
    return (
        <div className="flex flex-col items-center justify-center h-screen text-center">
            <div className="w-[30vw] mb-5">
                <img src={SecuritySvg} alt=""/>
            </div>
            <h1 className="text-3xl font-bold text-red-600">
                Session Expired
            </h1>
            <p className="text-gray-600 mt-2">
                Your session has expired. Please log in again.
            </p>
            <Link to="/sign-in" className="mt-5">
                <AppButton primary>Go to Login</AppButton>
            </Link>
        </div>
    );
};
