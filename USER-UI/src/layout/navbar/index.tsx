import { BiLogOut, BiMenu } from "react-icons/bi";
import { useAppDispatch } from "../../redux/store";
import {
  normalizeContent,
  setAppSession,
  toggleSideBar,
  useLayoutSlice,
} from "../../redux/slice";
import { IDeviceConfigProps } from "../../interface";
import { FC } from "react";
import { TbUser } from "react-icons/tb";
import { useNavigate } from "react-router-dom";

export interface NavBarProps {
  currentRole: string;
}

export const NavBar: FC<NavBarProps> = ({ currentRole }) => {
  const dispatch = useAppDispatch();
  const { sidebar } = useLayoutSlice();
  const navigate = useNavigate();
  return (
    <nav className="w-full flex items-center px-5 justify-between !h-[3.75rem] bg-white dark:bg-gray-900">
      <button onClick={() => dispatch(toggleSideBar(!sidebar))}>
        <BiMenu className="size-6" />
      </button>
      <ul className="flex items-center gap-5">
        {/* <button onClick={themeToggle}>
                    {dark ? (
                        <BiMoon className="size-6" />
                    ) :
                        <BiSun className="size-6" />
                    }
                </button> */}
        {/* <button>
                    <BiBell className="size-6"/>
                </button> */}
        <button
          onClick={() => {
            navigate("profile");
          }}
          className="flex items-center gap-4 hover:text-primary-500"
        >
          <p className="capitalize">{currentRole}</p>
          <TbUser className="size-6" />
        </button>
        <button
          onClick={() => {
            dispatch(
              setAppSession({
                token: "",
                deviceInfo: {} as IDeviceConfigProps,
              })
            );
            dispatch(normalizeContent());
          }}
          className="hover:text-primary-500"
        >
          <BiLogOut className="size-6" />
        </button>
      </ul>
    </nav>
  );
};
