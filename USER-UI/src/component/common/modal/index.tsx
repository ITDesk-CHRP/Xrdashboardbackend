import { FC, Fragment, ReactNode } from "react";
import {
  Description,
  Dialog,
  DialogPanel,
  DialogTitle,
  Transition,
  TransitionChild,
} from "@headlessui/react";
import clsx from "clsx";
import { AppButton } from "../../UI";

export interface AppModalProps {
  isOpen: boolean;
  onClose: () => void;
  modalAction: () => void;
  modalTitle: string;
  modalSubTitle?: string;
  btnTitle?: string;
  children: ReactNode;
  modalSize?: "sm" | "lg" | "md";
  saveLoader?: boolean;
  titleCentered?: boolean;
  closeBtnTitle?: string;
}

export const AppModal: FC<AppModalProps> = ({
  isOpen,
  modalSubTitle,
  modalTitle,
  onClose,
  modalAction,
  btnTitle,
  children,
  modalSize = "md",
  saveLoader,
  titleCentered,
  closeBtnTitle,
}) => {
  return (
    <Transition show={isOpen} as={Fragment}>
      <Dialog open={isOpen} onClose={onClose} className="relative z-50">
        {/* Background Overlay */}
        <TransitionChild
          as={Fragment}
          enter="ease-out duration-600"
          enterFrom="opacity-0"
          enterTo="opacity-100"
          leave="ease-in duration-400"
          leaveFrom="opacity-100"
          leaveTo="opacity-0"
        >
          <div className="fixed inset-0 bg-gray-950 bg-opacity-20" />
        </TransitionChild>

        {/* Modal Panel */}
        <div className="fixed inset-0 flex items-center justify-center p-4">
          <TransitionChild
            as={Fragment}
            enter="ease-out duration-600 transform"
            enterFrom="scale-95 opacity-0"
            enterTo="scale-100 opacity-200"
            leave="ease-in duration-400 transform"
            leaveFrom="scale-100 opacity-200"
            leaveTo="scale-95 opacity-0"
          >
            <DialogPanel
              className={clsx(
                "space-y-4 rounded-lg bg-white dark:bg-gray-900 dark:text-white p-6 shadow-xl transition-all max-h-[90vh] overflow-y-auto",
                modalSize === "sm" && "w-full sm:w-1/3 max-w-sm",
                modalSize === "md" && "w-full sm:w-2/3 md:w-1/2 max-w-2xl",
                modalSize === "lg" && "w-full sm:w-[90%] lg:w-[70%] max-w-4xl"
              )}
            >
              {/* Title & Subtitle */}
              <div>
                <DialogTitle
                  className={clsx(
                    "font-bold capitalize text-lg",
                    titleCentered && "text-center"
                  )}
                >
                  {modalTitle}
                </DialogTitle>
                {modalSubTitle && (
                  <Description className="text-gray-500 text-sm">
                    {modalSubTitle}
                  </Description>
                )}
              </div>

              {/* Modal Content */}
              <div>{children}</div>

              {/* Modal Actions */}
              <div
                className={clsx(
                  "flex flex-wrap gap-4",
                  titleCentered ? "justify-center" : "justify-end"
                )}
              >
                <AppButton type="button" muted onClick={onClose}>
                  {closeBtnTitle ?? "Cancel"}
                </AppButton>
                {btnTitle && (
                  <AppButton
                    type="button"
                    loading={saveLoader}
                    primary
                    onClick={modalAction}
                  >
                    {btnTitle}
                  </AppButton>
                )}
              </div>
            </DialogPanel>
          </TransitionChild>
        </div>
      </Dialog>
    </Transition>
  );
};
