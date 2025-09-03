import { INewUserProps } from "../interface";

export const employeeFormValidation = (
    employeeInputs: INewUserProps,
    setErrors: React.Dispatch<React.SetStateAction<INewUserProps>>
) => {
    const newErrors: INewUserProps = {} as INewUserProps;
    if (!employeeInputs.firstName)
        newErrors.firstName = "First name is required";
    if (!employeeInputs.state)
        newErrors.state = "State is required";
    if (!employeeInputs.city)
        newErrors.city = "City is required";
    if (!employeeInputs.preferredLanguage)
        newErrors.preferredLanguage = "Language is required";
    if (!employeeInputs.aadharcard)
        newErrors.aadharcard = "Aadhar Card is required";
    if (!employeeInputs.employeeType)
        newErrors.employeeType = "Select employee type is required";
    setErrors(newErrors);
    return Object.keys(newErrors).length === 0;
};

