import { object, string } from "yup";

export const SignInValidation = object().shape({
    email: string().required("Login ID is required"),
    password: string().required("Password is required").min(8, "Password must be at least 8 characters long"),
});

export const ForgotPasswordValidation = object().shape({
    email: string().required("email is required"),
})