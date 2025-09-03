import { useEffect } from "react";
import { useNavigate, useSearchParams } from "react-router-dom";
import { PageTitle } from "../../component";
import { TbArrowBack } from "react-icons/tb";

export const EmployeeReportPage = () => {
  const [params] = useSearchParams();
  const employeeId = params.get("employeeId");
  const employeeName = params.get("employeeName");
  const navigate = useNavigate();

  useEffect(() => {
    if (!employeeId) {
      navigate("/employee", { replace: true });
    }
  }, [employeeId, navigate]);

  const details = [
    {
      title: "Employee Name",
      value: employeeName,
    },
    {
      title: "Employee ID",
      value: employeeId,
    },
    {
      title: "Email",
      value: "employee1@chrp.com",
    },
    {
      title: "Phone",
      value: "+91 1234567890",
    },
    {
      title: "Type of Employee",
      value: "Payroll",
    },
    {
      title: "Designation",
      value: "Designation 1",
    },
    {
      title: "Department",
      value: "Department 1",
    },
    {
      title: "Location",
      value: "Location 1",
    },
  ];

  const performanceData: {
    moduleName: string;
    performance: {
      score: string;
      time: string;
      retake: number;
      rank: number;
      certificate: string;
      completed: "yes" | "no" | "not_attended";
      pass: "yes" | "no" | "not_attended";
    }[];
  }[] = [
    {
      moduleName: "Safety Training",
      performance: [
        {
          score: "85",
          time: "1h 30m",
          retake: 1,
          rank: 3,
          certificate: "cert_001.pdf",
          completed: "yes",
          pass: "yes",
        },
      ],
    },
    {
      moduleName: "Machine Operation",
      performance: [
        {
          score: "78",
          time: "1h 45m",
          retake: 2,
          rank: 5,
          certificate: "cert_002.pdf",
          completed: "yes",
          pass: "yes",
        },
      ],
    },
    {
      moduleName: "Quality Control",
      performance: [
        {
          score: "90",
          time: "1h 20m",
          retake: 0,
          rank: 1,
          certificate: "cert_003.pdf",
          completed: "yes",
          pass: "yes",
        },
      ],
    },
    {
      moduleName: "Equipment Maintenance",
      performance: [
        {
          score: "65",
          time: "2h",
          retake: 3,
          rank: 8,
          certificate: "cert_004.pdf",
          completed: "yes",
          pass: "no",
        },
      ],
    },
    {
      moduleName: "Workplace Efficiency",
      performance: [
        {
          score: "92",
          time: "1h 10m",
          retake: 0,
          rank: 1,
          certificate: "cert_005.pdf",
          completed: "yes",
          pass: "yes",
        },
      ],
    },
  ];

  return (
    <div className="space-y-5">
      <PageTitle
        title="Employee Dashboard"
        rightActions={[
          {
            action: () =>
              navigate("/employees?userType=EMPLOYEE", { replace: true }),
            buttonTitle: "Back to Employee List",
            Icon: TbArrowBack,
            primary: true,
          },
        ]}
      />
      <div className="p-6 bg-gray-50 ">
        <PageTitle title="Employee Details" />
        <div className="mt-5 grid grid-cols-1 sm:grid-cols-2 md:grid-cols-3 lg:grid-cols-4 gap-6">
          {details.map(({ title, value }) => (
            <div
              key={title}
              className="flex flex-col w-full p-4 border bg-white shadow-sm rounded-lg"
            >
              <p className="text-lg font-semibold text-gray-800">{title}</p>
              <span className="mt-1 text-md text-gray-600">{value}</span>
            </div>
          ))}
        </div>
      </div>

      <div>
        <PageTitle
          title="Overall Performance"
          filterable={[
            {
              filterLabel: "Module",
              option: performanceData.map(({ moduleName }) => ({
                title: moduleName,
                value: moduleName,
              })),
            },
          ]}
        />
        <div className="space-y-10">
          {performanceData.map(({ moduleName, performance }, i) => (
            <div key={i} className="p-5 bg-gray-50">
              <h6 className="text-md capitalize mb-2.5">{moduleName}</h6>
              <div>
                <table className="w-full border-collapse border border-gray-300">
                  <thead>
                    <tr className="bg-gray-100">
                      <th className="border p-2 font-normal">Latest Score</th>
                      <th className="border p-2 font-normal">Total Time</th>
                      <th className="border p-2 font-normal">Retake Count</th>
                      <th className="border p-2 font-normal">Rank</th>
                      <th className="border p-2 font-normal">Certificate</th>
                      <th className="border p-2 font-normal">Completed</th>
                      <th className="border p-2 font-normal">Pass</th>
                    </tr>
                  </thead>
                  <tbody>
                    {performance.map(
                      (
                        {
                          score,
                          certificate,
                          completed,
                          pass,
                          rank,
                          retake,
                          time,
                        },
                        i
                      ) => (
                        <tr key={i} className="text-center text-sm border-b">
                          <td className="text-gray-950 p-2">{score}%</td>
                          <td className="text-gray-500 uppercase p-2">
                            {time}
                          </td>
                          <td className="text-gray-500 p-2">{retake}</td>
                          <td className="text-gray-500 p-2">{rank}</td>
                          <td className="text-gray-500 p-2 underline">
                            {certificate}
                          </td>
                          <td className="text-gray-500 p-2">{completed}</td>
                          <td className="text-gray-500 uppercase p-2">
                            {pass}
                          </td>
                        </tr>
                      )
                    )}
                  </tbody>
                </table>
              </div>
            </div>
          ))}
        </div>
      </div>
    </div>
  );
};
