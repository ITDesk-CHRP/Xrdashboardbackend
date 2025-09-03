import {useRoutes} from "react-router-dom";
import {FC} from "react";
import {AppRoutes} from "./utils";


export const Routes: FC = () => {
    const appRoutes = useRoutes(AppRoutes);
    return (
        <>
            {appRoutes}
        </>
    )
}