import clsx from "clsx";
import {FC} from "react";
import {IconType} from "react-icons";
import {AiOutlineLoading} from "react-icons/ai";

export interface AppButtonProps {
	primary?: boolean;
	textPrimary?: boolean;
	danger?: boolean;
	muted?: boolean;
	flexed?: boolean;
	loading?: boolean;
	Icon?: IconType;
	removeRadius?: boolean;
	textUppercase?: boolean;
}

export const AppButton: FC<
	AppButtonProps &
	React.DetailedHTMLProps<
		React.ButtonHTMLAttributes<HTMLButtonElement>,
		HTMLButtonElement
	>
> = ({
		primary,
		textPrimary,
		flexed,
		children,
		loading,
		danger,
		muted,
		Icon,
		removeRadius,
		textUppercase,
		...rest
	}) => {
	return (
		<button
			className={clsx(
				"p-2 flex items-center justify-center gap-3 text-sm font-sans font-semibold disabled:bg-opacity-50 disabled:cursor-not-allowed",
				danger && "text-white bg-red-600",
				muted && "text-white bg-gray-600",
				primary && "text-white bg-primary-600 hover:bg-primary-500",
				textPrimary && "text-primary-500  hover:text-primary-500",
				Icon && "px-5",
				flexed && "w-full",
				!removeRadius && "rounded-lg",
				textUppercase && "uppercase"
			)}
			{...rest}
		>
			{Icon && <Icon className="size-6"/>}
			{loading ? (
				<AiOutlineLoading className="animate-spin size-6"/>
			) : (
				children
			)}
		</button>
	);
};
