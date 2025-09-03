import axios from "axios";
import { toast } from "react-toastify";
import { store } from "../redux/store";
import { removeAppSession, setAuthError, useAppSlice } from "../redux/slice";

const api = axios.create({
  baseURL: import.meta.env.VITE_SERVER_URL,
  headers: {
    "Content-Type": "application/json",
  },
});

api.interceptors.request.use(
  (config) => {
    const { appSession } = useAppSlice();
    const token = appSession;
    if (token) {
      config.headers.Authorization = `Bearer ${token}`;
    }
    return config;
  },
  (error) => Promise.reject(error)
);

api.interceptors.response.use(
  (response) => response,
  (error) => {
    if (error.response) {
      const { status, data } = error.response;

      if (status === 401 || status === 403) {
        toast.error(data?.message || "Session expired! Please log in.");
        store.dispatch(
          setAuthError({
            errorCode: status,
            errorMessage: data?.message || "Session expired!",
          })
        );
        store.dispatch(removeAppSession());
      } else if (status >= 500) {
        toast.error("Something went wrong on the server.");
      }
    } else {
      toast.error("Network error! Check your internet connection.");
    }

    return Promise.reject(error);
  }
);

export default api;
