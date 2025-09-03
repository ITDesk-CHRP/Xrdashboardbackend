import {Formik} from "formik";
import {FC} from "react";
import {AppInput} from "../../input";
import {AppButton} from "../../button";
import {AnyObject, ObjectSchema} from "yup";
import {useAppDispatch} from "../../../../redux/store.ts";
import {handleAuthMode} from "../../../../redux/slice";

export interface ForgotPasswordFormProps {
    formLoading?: boolean
    handleSubmit: () => void;
    initialValues: { email: string }
    Validation: ObjectSchema<
        {
            email: string;
        },
        AnyObject,
        {
            email: undefined;
        },
        ""
    >;
}

export const ForgotPasswordForm: FC<ForgotPasswordFormProps> = ({
                                                                    formLoading,
                                                                    handleSubmit,
                                                                    initialValues,
                                                                    Validation
                                                                }) => {
    const dispatch = useAppDispatch()
    return (
        <Formik onSubmit={handleSubmit} initialValues={initialValues} validationSchema={Validation}>
            {({handleSubmit, handleChange, handleBlur, values, errors, touched}) => (
                <form onSubmit={handleSubmit}
                      className="w-full flex flex-col space-y-5 items-start justify-start"
                >
                    <AppInput
                        type="text"
                        required
                        touched={touched.email as boolean}
                        errors={errors.email as string}
                        label=" Login ID"
                        placeholder="Enter Login ID"
                        value={values.email}
                        onChange={handleChange('email')}
                        onBlur={handleBlur('email')}
                    />
                    <AppButton flexed primary loading={formLoading}>Send Link</AppButton>
                    <AppButton onClick={() => dispatch(handleAuthMode('sign-in'))} flexed textPrimary>Go Back to Sign
                        in</AppButton>
                </form>
            )}
        </Formik>
    )
};