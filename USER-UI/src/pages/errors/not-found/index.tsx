import { useNavigate } from "react-router-dom";
import PageNotFound from "../../../assets/not-found.svg";
import { AppButton } from "../../../component";

export const NotFoundPage = () => {
  const navigate = useNavigate();
  return (
    <div className="flex items-center gap-5 justify-center flex-col h-screen">
      <div className="w-[30vw] mb-5">
        <img src={PageNotFound} alt="" />
      </div>
      <p className="text-5xl font-sans font-bold mt-5">404! Page Not Found</p>
      <AppButton onClick={() => navigate("/", { replace: true })} primary>
        Go Home
      </AppButton>
    </div>
  );
};
