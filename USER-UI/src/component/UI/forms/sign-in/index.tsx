import { AppInput } from "../../input";
import { FC, Fragment, useState } from "react";
import { AppButton } from "../../button";
import { AnyObject, ObjectSchema } from "yup";
import { Formik } from "formik";
import { Checkbox } from "@headlessui/react";
import clsx from "clsx";
import { FaEye, FaEyeSlash } from "react-icons/fa";

export interface SignInFormProps {
  Validation: ObjectSchema<
    {
      email: string;
      password: string;
    },
    AnyObject,
    {
      email: undefined;
      password: undefined;
    },
    ""
  >;
  initialValues: {
    email: string;
    password: string;
  };
  handleSubmit: (values: { email: string; password: string }) => void;
  formLoading?: boolean;
  rememberMe: boolean;
  setRememberMe: React.Dispatch<React.SetStateAction<boolean>>;
}

export const SignInForm: FC<SignInFormProps> = ({
  Validation,
  handleSubmit: onSubmit,
  initialValues,
  formLoading,
  rememberMe,
  setRememberMe,
}) => {
  const [showPassword, setShowPassword] = useState<boolean>(false);

  return (
    <Formik
      enableReinitialize
      initialValues={initialValues}
      onSubmit={onSubmit}
      validationSchema={Validation}
    >
      {({
        handleBlur,
        handleChange,
        handleSubmit,
        values,
        errors,
        touched,
      }) => (
        <form
          className="w-full flex flex-col space-y-3 select-none items-start justify-start"
          onSubmit={handleSubmit}
        >
          <AppInput
            required
            textCentered
            type={"text"}
            errors={touched.email && errors.email ? errors.email : ""}
            touched={touched.email}
            value={values.email}
            onChange={handleChange("email")}
            onBlur={handleBlur("email")}
            label="Login ID"
            placeholder="Enter Login ID"
          />
          <AppInput
            errors={touched.password && errors.password ? errors.password : ""}
            textCentered
            touched={touched.password}
            value={values.password}
            onChange={handleChange("password")}
            onBlur={handleBlur("password")}
            type={showPassword ? "text" : "password"}
            label="Password"
            placeholder="Password"
          />
          <div className="flex items-center flex-wrap justify-between w-full">
            <div className="w-full flex-1 xl:justify-start flex items-center gap-2">
              <Checkbox
                name="remember-me"
                onChange={setRememberMe}
                checked={rememberMe}
                as={Fragment}
              >
                {({ checked, disabled }) => (
                  <span
                    className={clsx(
                      "block size-4 rounded border",
                      !checked && "bg-white border border-gray-500",
                      checked && !disabled && "bg-primary-500",
                      checked && disabled && "bg-gray-500",
                      disabled && "cursor-not-allowed opacity-50"
                    )}
                  >
                    <svg
                      className={clsx(
                        "stroke-white",
                        checked ? "opacity-100" : "opacity-0"
                      )}
                      viewBox="0 0 14 14"
                      fill="none"
                    >
                      <path
                        d="M3 8L6 11L11 3.5"
                        strokeWidth={2}
                        strokeLinecap="round"
                        strokeLinejoin="round"
                      />
                    </svg>
                  </span>
                )}
              </Checkbox>
              <label
                htmlFor="remember-me"
                className="select-none text-gray-500"
              >
                Remember Me
              </label>
            </div>
            <div className="w-full flex-1 justify-end xl:justify-end flex items-center gap-2">
              {showPassword ? <FaEye /> : <FaEyeSlash />}
              <p
                onClick={() => setShowPassword(!showPassword)}
                className="select-none text-gray-500"
              >
                Show Password
              </p>
            </div>
          </div>
          <AppButton
            loading={formLoading}
            type="submit"
            flexed
            primary
            disabled={formLoading}
          >
            Sign In
          </AppButton>
        </form>
      )}
    </Formik>
  );
};
