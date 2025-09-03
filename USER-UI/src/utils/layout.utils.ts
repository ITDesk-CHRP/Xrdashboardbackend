import {
     BiCertification,
     BiHome,
     BiListOl,
     BiShield,
     BiUser,
     BiUserPin,
} from "react-icons/bi";
import { userType } from "../interface";
import { LuGamepad2 } from "react-icons/lu";

export const MenuOptions = (role: userType) => {
     const menuOptions = [
          {
               menuType: "menu",
               menu: {
                    label: "dashboard",
                    Icon: BiHome,
                    href: "/",
               },
          },
          ...(role === "ADMIN"
               ? [
                      {
                           menuType: "dropdown",
                           dropdownMenu: {
                                darkBg: true,
                                Icon: BiListOl,
                                label: "Master",
                                menuOption: [
                                     {
                                          href: "departments",
                                          title: "Departments",
                                     },
                                     {
                                          href: "designations",
                                          title: "Designations",
                                     },
                                ],
                           },
                      },
                 ]
               : []),
          {
               menuType: "menu",
               menu: {
                    label: "employee",
                    Icon: BiUser,
                    href: "/employees?userType=EMPLOYEE",
               },
          },
          ...(role === "ADMIN"
               ? [
                      {
                           menuType: "menu",
                           menu: {
                                label: "trainer",
                                Icon: BiUserPin,
                                href: "/employees?userType=TRAINER",
                           },
                      },
                 ]
               : []),
          ...(role === "ADMIN"
               ? [
                      {
                           menuType: "menu",
                           menu: {
                                label: "admin",
                                Icon: BiShield,
                                href: "/employees?userType=ADMIN",
                           },
                      },
                 ]
               : []),
          // {

          //     menuType: "menu",
          //     menu: {
          //         label: "Events",
          //         Icon: BiCalendarEvent,
          //         href: "/events",
          //     },
          // },
          {
               menuType: "menu",
               menu: {
                    label: "Modules",
                    Icon: LuGamepad2,
                    href: "/module-list",
               },
          },
          {
               menuType: "dropdown",
               dropdownMenu: {
                    Icon: BiCertification,
                    label: "Certificates",
                    menuOption: [
                         { href: "/certificates", title: "Add Logo" },
                         {
                              href: "/certificates?certificateType=event",
                              title: "Events",
                         },
                         {
                              href: "/certificates?certificateType=module",
                              title: "Module",
                         },
                    ],
               },
          },
     ].filter((item): item is Exclude<typeof item, false> => Boolean(item));
     return menuOptions;
};
