import { ForgotPasswordForm, SignInForm } from "../../component";
import SignInBackground from "../../assets/sign-in-background.jpg";
import { ForgotPasswordValidation, SignInValidation } from "../../validation";
import { useLazyGetDeviceInfoQuery, useSignInMutation } from "../../redux/api";
import { useCallback, useEffect, useState } from "react";
import { useAppDispatch } from "../../redux/store";
import {
     setAppSession,
     setDeviceConfigs,
     useAppSlice,
     useLayoutSlice,
} from "../../redux/slice";
import {
     IDeviceConfigProps,
     IServerSuccessProps,
     ISignInProps,
} from "../../interface";
import {
     extractServerError,
     getDeviceInfo,
     getFinancialYear,
} from "../../utils";
import { toast } from "react-toastify";
import { useNavigate } from "react-router-dom";
import ClientLogo from "./../../assets/logo.svg";

export const SignInPage = () => {
     const [userInput, setUserInput] = useState<{
          email: string;
          password: string;
     }>({
          email: "",
          password: "",
     });
     const [rememberMe, setRememberMe] = useState<boolean>(false);

     const dispatch = useAppDispatch();
     const { deviceConfigs } = useAppSlice();
     const navigate = useNavigate();
     const { authMode } = useLayoutSlice();

     const [
          SignIn,
          {
               isError: isSignInError,
               error: signInError,
               isLoading: isSignInLoading,
               isSuccess: isSignInSuccess,
               data: signInData,
          },
     ] = useSignInMutation();
     const [
          GetDeviceConfig,
          {
               data: getDeviceConfigData,
               isError: isGetDeviceConfigError,
               error: getDeviceConfigError,
               isLoading: isGetDeviceConfigLoading,
          },
     ] = useLazyGetDeviceInfoQuery();

     useEffect(() => {
          if (isSignInError && signInError) {
               const errData = extractServerError(signInError);
               console.log(errData);
               if (errData && !errData.IsSuccess) {
                    toast.error(`Sign-in failed: ${errData.ResponseCode}`);
                    console.error("Sign-in Error:", errData);
               }
          }
     }, [isSignInError, signInError]);

     useEffect(() => {
          if (isGetDeviceConfigError) {
               toast.error("Failed to fetch device configuration.");
               console.error("Device Config Error:", getDeviceConfigError);
          }
     }, [isGetDeviceConfigError, getDeviceConfigError]);

     useEffect(() => {
          if (getDeviceConfigData) {
               dispatch(setDeviceConfigs(getDeviceConfigData));
          }
     }, [getDeviceConfigData, dispatch]);

     const handleSignIn = useCallback(
          async (email: string, password: string) => {
               if (!deviceConfigs) {
                    toast.error(
                         "Device configuration missing. Please try again."
                    );
                    return;
               }
               try {
                    const [latitude, longitude] =
                         deviceConfigs.loc?.split(",").map(Number) || [];

                    const params: ISignInProps = {
                         ipAddress: deviceConfigs.ip,
                         locationCode: `LOC-10001`,
                         latitude: String(latitude),
                         longitude: String(longitude),
                         userLoginId: email,
                         password,
                         nodeCode: "N001",
                         companyCode: "COM-10001",
                         financialYear: getFinancialYear(),
                         deviceInfo: getDeviceInfo(),
                         accuracy: "high",
                         branchCode: "BNC-10001",
                         locationInfo: deviceConfigs.country,
                    };

                    console.log("Sending Sign-in Request:", params);
                    await SignIn(params);
               } catch (error) {
                    toast.error("An unexpected error occurred during sign-in.");
                    console.error("Sign-in Process Error:", error);
               }
          },
          [SignIn, deviceConfigs]
     );

     const onSignIn = async ({
          email,
          password,
     }: {
          email: string;
          password: string;
     }) => {
          setUserInput({ email, password });
          try {
               await GetDeviceConfig();
          } catch (error) {
               toast.error("Failed to initiate device configuration fetch.");
               console.error("Device Config Fetch Error:", error);
          }
     };

     useEffect(() => {
          if (deviceConfigs && userInput.email && userInput.password) {
               (async () => {
                    await handleSignIn(userInput.email, userInput.password);
               })();
          }
     }, [deviceConfigs, userInput, handleSignIn]);

     useEffect(() => {
          if (isSignInSuccess) {
               toast.success(
                    (signInData as IServerSuccessProps<string>).responseMessages
               );
               dispatch(
                    setAppSession({
                         token: (signInData as IServerSuccessProps<string>)
                              .data as string,
                         deviceInfo: deviceConfigs as IDeviceConfigProps,
                    })
               );
               navigate("/", { replace: true });
          } else {
               if (signInData?.responseCode === "VALIDATION_ERROR")
                    toast.error(
                         (
                              signInData?.responseDetails as {
                                   message: string;
                              }[]
                         )?.map((error) => error.message)
                    );
          }
     }, [isSignInSuccess, deviceConfigs, navigate, dispatch, signInData]);

     return (
          <div className="flex flex-col md:flex-row items-center justify-center h-screen dark:bg-gray-950">
               <div className="w-full md:w-1/2 xl:px-0 px-5 flex items-center justify-center relative h-full">
                    <div className="xl:w-[40%] lg:w-[w-40%] md:w-[80%] w-full flex flex-col space-y-5 items-start justify-start">
                         <div
                              className={
                                   "flex bg-primary-500 py-5 justify-center w-full"
                              }
                         >
                              <img src={ClientLogo} alt="" />
                         </div>
                         <div className="w-full">
                              <h6 className="text-xl font-semibold text-center">
                                   {authMode === "sign-in" && "Sign In"}{" "}
                                   {authMode === "forgot-password" &&
                                        "Forgot Password"}
                              </h6>
                         </div>
                         {authMode === "sign-in" && (
                              <SignInForm
                                   setRememberMe={setRememberMe}
                                   rememberMe={rememberMe}
                                   formLoading={
                                        isSignInLoading ||
                                        isGetDeviceConfigLoading
                                   }
                                   Validation={SignInValidation}
                                   handleSubmit={onSignIn}
                                   initialValues={{
                                        email: "",
                                        password: "",
                                   }}
                              />
                         )}
                         {authMode === "forgot-password" && (
                              <ForgotPasswordForm
                                   Validation={ForgotPasswordValidation}
                                   handleSubmit={() => navigate("/")}
                                   initialValues={{ email: "" }}
                                   formLoading={false}
                              />
                         )}
                    </div>
                    <div className="absolute w-full flex justify-center bottom-5 left-5">
                         <p className="text-center text-gray-500">
                              XR Dashboard Copyright @2025 Powered by CHRP. All
                              Rights Reserved.
                         </p>
                    </div>
               </div>
               <div
                    style={{
                         backgroundImage: `url(${SignInBackground})`,
                         backgroundSize: "cover",
                         backgroundPosition: "center",
                    }}
                    className="hidden md:flex w-1/2 justify-center items-center h-full"
               />
          </div>
     );
};
