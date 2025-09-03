import { LuGamepad2 } from "react-icons/lu";
import { PageTitle } from "../../component";
import clsx from "clsx";
import { useNavigate } from "react-router-dom";

export const ModuleListPage = () => {
  const navigate = useNavigate();

  const modules = [
    {
      id: "Safety & Compliance",
      name: "Safety & Compliance",
    },
    {
      id: "Quality Control Procedures",
      name: "Quality Control Procedures",
    },
    {
      id: "Machine Operation & Maintenance",
      name: "Machine Operation & Maintenance",
    },
    {
      id: "Lean Manufacturing & 5S",
      name: "Lean Manufacturing & 5S",
    },
    {
      id: "Workplace Ergonomics",
      name: "Workplace Ergonomics",
    },
    {
      id: "Material Handling & Logistics",
      name: "Material Handling & Logistics",
    },
    {
      id: "Electrical & Mechanical Safety",
      name: "Electrical & Mechanical Safety",
    },
    {
      id: "Production Planning & Scheduling",
      name: "Production Planning & Scheduling",
    },
    {
      id: "Inventory Management",
      name: "Inventory Management",
    },
    {
      id: "First Aid & Emergency Response",
      name: "First Aid & Emergency Response",
    },
  ];
  return (
    <div className="space-y-5">
      <PageTitle title="Module List" />
      <div className="grid grid-cols-12 xl:grid-cols-3 md:grid-cols-3 gap-5">
        {modules.map((module, index) => (
          <div
            key={index}
            className={clsx(
              "relative cursor-pointer select-none rounded-lg bg-white dark:bg-gray-900 p-3.5 "
            )}
            onClick={() => navigate(`/module-analysis?module=${module.id}`)}
          >
            <div className="flex items-center gap-5">
              <div className={clsx("p-3 rounded-lg text-white bg-primary-500")}>
                <LuGamepad2 className="size-6" />
              </div>
              <div className="flex flex-col gap-0">
                <p className="text-slate-500 text-lg capitalize">
                  {module.name}
                </p>
                <p className="text-sm">94 Total Trained</p>
              </div>
            </div>
          </div>
        ))}
      </div>
    </div>
  );
};
