import { RouteObject } from "react-router-dom";
import { ProtectPage } from "./protect.utils.tsx";
import { MainLayout } from "../layout";
import {
  CertificatePage,
  ChartDetailsPage,
  DashboardPage,
  DepartmentPage,
  DesignationPage,
  EmployeePage,
  EmployeeReportPage,
  EventDetailsPage,
  EventInvitationsPage,
  EventPage,
  LanguagesPage,
  ModuleAnalysisPage,
  ModuleListPage,
  ProfilePage,
  SignInPage,
  StatePage,
} from "../pages";
import { AuthErrorPage, NotFoundPage } from "../pages/errors";

export const AppRoutes: RouteObject[] = [
  {
    path: "/",
    element: <ProtectPage />,
    children: [
      {
        element: <MainLayout />,
        children: [
          { path: "/", element: <DashboardPage /> },
          { path: "/profile", element: <ProfilePage /> },
          { path: "/detailed-details", element: <ChartDetailsPage /> },
          { path: "/events", element: <EventPage /> },
          { path: "/events/invitations", element: <EventInvitationsPage /> },
          { path: "/event-details", element: <EventDetailsPage /> },
          { path: "/employees", element: <EmployeePage /> },
          { path: "/employee-report", element: <EmployeeReportPage /> },
          { path: "/departments", element: <DepartmentPage /> },
          { path: "/designations", element: <DesignationPage /> },
          { path: "/module-list", element: <ModuleListPage /> },
          { path: "/module-analysis", element: <ModuleAnalysisPage /> },
          { path: "/states", element: <StatePage /> },
          { path: "/languages", element: <LanguagesPage /> },
          { path: "/certificates", element: <CertificatePage /> },
        ],
      },
    ],
  },
  { path: "/sign-in", element: <SignInPage /> },
  { path: "/auth-error", element: <AuthErrorPage /> },
  { path: "*", element: <NotFoundPage /> },
];
