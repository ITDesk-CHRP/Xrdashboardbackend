import { FC, useEffect } from "react";
import { Outlet } from "react-router-dom";
import {
     setAppError,
     setAppSuccess,
     useAppSlice,
     useLayoutSlice,
} from "../../redux/slice";
import { toast } from "react-toastify";
import { NavBar } from "../navbar";
import { SideBar } from "../side-bar";
import { useAppDispatch } from "../../redux/store";
import { jwtDecode } from "jwt-decode";
import { AnimatePresence, motion } from "framer-motion";
import { fadeIn } from "../../utils";

export const MainLayout: FC = () => {
     const { appError, appSuccess } = useLayoutSlice();
     const dispatch = useAppDispatch();
     const { appSession } = useAppSlice();
     const decoded: { role: string } = jwtDecode(appSession as string);

     useEffect(() => {
          if (appError) {
               toast.error(appError);
               dispatch(setAppError(null));
          }
     }, [appError, dispatch]);

     useEffect(() => {
          if (appSuccess) {
               toast.success(appSuccess);
               dispatch(setAppSuccess(null));
          }
     }, [appSuccess, dispatch]);

     return (
          <motion.div animate className="flex h-screen relative">
               <SideBar />
               <main
                    className="transition-colors duration-300 bg-lightBody dark:bg-gray-950 dark:text-white dark:bg-darkBody flex-1 overflow-y-scroll"
                    style={{ transition: "margin-left 0.3s ease" }}
               >
                    <NavBar currentRole={decoded.role} />
                    <section className="p-5">
                         <AnimatePresence key={location.pathname} mode="sync">
                              <motion.div
                                   key={location.pathname}
                                   variants={fadeIn}
                                   initial="initial"
                                   animate="animate"
                                   exit="exit"
                              >
                                   <Outlet />
                              </motion.div>
                         </AnimatePresence>
                    </section>
               </main>
          </motion.div>
     );
};
