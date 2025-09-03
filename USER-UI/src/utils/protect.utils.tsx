import {Navigate, Outlet} from "react-router-dom";
import {useAppSlice, useLayoutSlice} from "../redux/slice";
import {toast} from "react-toastify";

export const ProtectPage = () => {
    const {appSession} = useAppSlice();
    const {authError} = useLayoutSlice();
    if (authError) {
        toast.error(`${authError.errorCode} - ${authError.errorMessage}`);
        return <Navigate to="/sign-in" replace/>;
    }

    if (!appSession) return <Navigate to="sign-in" replace/>;
    else {
        return <Outlet/>;
    }
};
