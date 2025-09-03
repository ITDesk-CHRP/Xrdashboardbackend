import clsx from "clsx";
import { IconType } from "react-icons";
import { FC } from "react";
import { Link, useLocation, useMatch, useResolvedPath } from "react-router-dom";
import { motion } from "framer-motion";

export interface MenuItemProps {
     to: string;
     Icon: IconType;
     label: string;
     sidebar: boolean;
}

export const AppMenuItem: FC<MenuItemProps> = ({
     to,
     Icon,
     label,
     sidebar,
}) => {
     const resolved = useResolvedPath(to);
     const location = useLocation();

     const normalizeQuery = (search: string) => {
          const params = new URLSearchParams(search);
          return Array.from(params.entries()).sort().toString();
     };

     const isActive =
          useMatch({ path: resolved.pathname, end: true }) &&
          normalizeQuery(location.search) === normalizeQuery(resolved.search);

     return (
          <Link
               to={to}
               className={clsx(
                    "flex items-center rounded-lg py-2 px-2 transition-colors duration-300 dark:bg-transparent",
                    isActive
                         ? "font-bold text-primary-500 dark:text-menuText"
                         : "bg-[#fff] font-light text-gray-900 dark:text-menuText",
                    sidebar ? "gap-3" : "gap-0 justify-center"
               )}
          >
               <Icon className="size-[1.5rem]" />
               <motion.p
                    initial={false}
                    animate={{
                         opacity: sidebar ? 1 : 0,
                         width: sidebar ? "auto" : 0,
                         marginLeft: sidebar ? 8 : 0,
                    }}
                    transition={{ duration: 0.2 }}
                    className="capitalize text-md whitespace-nowrap overflow-hidden"
               >
                    {label}
               </motion.p>
          </Link>
     );
};
