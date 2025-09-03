import {DetailedGraphContainer, EmployeeBarGraph, PageTitle} from "../../component";
import {useSearchParams} from "react-router-dom";
import {employeeBarChart} from "../../data/dashboard.tsx";
import {TbCalendar} from "react-icons/tb";

export const ChartDetailsPage = () => {
    const [get] = useSearchParams()
    const moduleName = get.get('moduleName')?.replace('-', ' ');
    return (
        <div className="space-y-10">
            <PageTitle title={`${moduleName} Chart Details`} rightActions={[
                {
                    action: () => null,
                    buttonTitle: "Date from",
                    Icon: TbCalendar
                },
                {
                    action: () => null,
                    buttonTitle: "Date to",
                    Icon: TbCalendar
                }
            ]}
            />
            <DetailedGraphContainer title="Total score of employees">
                <EmployeeBarGraph
                    barDataKey={[
                        {
                            dataKey: "score",
                            graphColor: "blue",
                        },
                    ]}
                    data={employeeBarChart}
                    xDataKey="employeeName"
                    yDataKey="score"
                />
            </DetailedGraphContainer>
        </div>
    )
}