import { useAppSlice, useLayoutSlice } from "../../redux/slice";
import { AppDropdownMenu, AppMenuItem } from "../../component";
import { decodeToken, MenuOptions } from "../../utils";
import { userType } from "../../interface";
import { useMemo } from "react";
import ClientLogo from "../../assets/logo.svg";
import { motion } from "framer-motion";

export const SideBar = () => {
     const { sidebar } = useLayoutSlice();
     const { appSession } = useAppSlice();
     const decodedToken = decodeToken(appSession as string);
     const menuOption = useMemo(
          () => MenuOptions(decodedToken?.SystemUserType as userType),
          [decodedToken?.SystemUserType]
     );
     return (
          <motion.nav
               animate={{ width: sidebar ? "15%" : "4%" }}
               transition={{ duration: 0.2, ease: "easeInOut" }}
               className="bg-[#fff] dark:bg-slate-900 overflow-hidden h-screen"
          >
               <div className="text-white flex items-center bg-primary-500 m-1 justify-center p-5 font-Montserrat uppercase">
                    <img
                         alt={"logo"}
                         className="object-cover"
                         src={ClientLogo}
                    />
               </div>

               <div className="py-5 px-3">
                    <div className="my-0 space-y-3">
                         {menuOption.map((option, index) =>
                              option.menuType === "menu" && option.menu ? (
                                   <AppMenuItem
                                        sidebar={sidebar}
                                        key={index}
                                        Icon={option.menu.Icon}
                                        label={option.menu.label}
                                        to={option.menu.href}
                                   />
                              ) : (
                                   option.dropdownMenu && (
                                        <AppDropdownMenu
                                             sidebar={sidebar}
                                             key={index}
                                             {...option.dropdownMenu}
                                        />
                                   )
                              )
                         )}
                    </div>
               </div>
          </motion.nav>
     );
};
