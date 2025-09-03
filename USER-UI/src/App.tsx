import { BrowserRouter } from "react-router-dom";

import { ToastContainer } from "react-toastify";
import "react-toastify/ReactToastify.css";
import { Routes } from "./routes.tsx";

export default function App() {
  return (
    <>
      {/* <ErrorBoundary> */}
      <BrowserRouter>
        <Routes />
      </BrowserRouter>
      {/* </ErrorBoundary> */}
      <ToastContainer toastClassName="bg-red-500" />
    </>
  );
}
