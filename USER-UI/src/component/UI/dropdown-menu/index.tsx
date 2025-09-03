import { Menu, MenuButton, MenuItem, MenuItems } from "@headlessui/react";
import { FC } from "react";
import { IconType } from "react-icons";
import { BiChevronDown, BiChevronRight } from "react-icons/bi";
import { Link, useLocation, useResolvedPath, useMatch } from "react-router-dom";
import { FaDotCircle } from "react-icons/fa";
import clsx from "clsx";
import { motion } from "framer-motion";

export interface IDropdownMenuProps {
     menuOption: {
          title: string;
          href: string;
     }[];
     label: string;
     Icon: IconType;
     darkBg?: boolean;
     sidebar: boolean;
}

export const AppDropdownMenu: FC<IDropdownMenuProps> = ({
     label,
     menuOption,
     Icon,
     darkBg,
     sidebar,
}) => {
     const location = useLocation();

     const normalizeQuery = (search: string) => {
          const params = new URLSearchParams(search);
          return Array.from(params.entries()).sort().toString();
     };

     const activePaths = menuOption.map(({ href }) => {
          const resolved = useResolvedPath(href);
          const match = useMatch(resolved.pathname);
          return {
               match,
               search: normalizeQuery(resolved.search),
          };
     });

     const isDropdownActive = activePaths.some(
          ({ match, search }) =>
               match && normalizeQuery(location.search) === search
     );

     return (
          <Menu as="div" className="w-full relative">
               {({ open }) => (
                    <div className="flex flex-col">
                         <MenuButton
                              className={clsx(
                                   "flex items-center justify-between w-full px-2 py-2 transition-all duration-300 text-gray-900 dark:text-menuText",
                                   isDropdownActive &&
                                        "font-bold text-primary-500 dark:text-menuText",
                                   sidebar ? "gap-3" : "gap-0 justify-center"
                              )}
                         >
                              <div className="flex items-center gap-3">
                                   <Icon className="size-[1.5rem]" />
                                   <motion.p
                                        initial={false}
                                        animate={{
                                             opacity: sidebar ? 1 : 0,
                                             width: sidebar ? "auto" : 0,
                                             marginLeft: sidebar ? 8 : 0,
                                        }}
                                        transition={{ duration: 0.2 }}
                                        className="text-md whitespace-nowrap overflow-hidden"
                                   >
                                        {label}
                                   </motion.p>
                              </div>
                              {sidebar && (
                                   <>
                                        {open ? (
                                             <BiChevronDown className="size-[1.5rem]" />
                                        ) : (
                                             <BiChevronRight className="size-[1.5rem]" />
                                        )}
                                   </>
                              )}
                         </MenuButton>

                         <MenuItems
                              className={clsx(
                                   "w-full text-left overflow-hidden transition-all duration-300 ease-in-out",
                                   sidebar && "p-2",
                                   darkBg &&
                                        "bg-transparent text-950 rounded-lg",
                                   open
                                        ? "max-h-[500px] opacity-100"
                                        : "max-h-0 opacity-0"
                              )}
                         >
                              {menuOption.map(({ href, title }, i) => (
                                   <MenuItem as="div" key={i}>
                                        <AppDropdownMenuItem
                                             href={href}
                                             title={title}
                                             sidebar={sidebar}
                                        />
                                   </MenuItem>
                              ))}
                         </MenuItems>
                    </div>
               )}
          </Menu>
     );
};

const AppDropdownMenuItem: FC<{
     href: string;
     title: string;
     sidebar: boolean;
}> = ({ href, title, sidebar }) => {
     const resolved = useResolvedPath(href);
     const match = useMatch(resolved.pathname);

     return (
          <Link
               to={href}
               className={clsx(
                    "text-gray-700 dark:text-menuText py-2 flex items-center px-3 rounded-lg bg-opacity-10 text-sm",
                    match && "font-bold text-gray-900 dark:text-menuText"
               )}
          >
               <FaDotCircle
                    className={clsx(
                         sidebar && "mr-4",
                         "inline-block size-[0.5rem]"
                    )}
               />
               {sidebar && <p className="capitalize">{title}</p>}
          </Link>
     );
};
