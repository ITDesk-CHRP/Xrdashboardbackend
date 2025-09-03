import {FC} from "react";
import {PageTitle} from "../../../common";
import {GraphContainer} from "../container";
import {InteractionTypeFrequencyHeatmap} from "../interaction-type-frequency";

export interface InteractionAssetsProps {
    interactionFrequency: {
        day: string;
        type: string;
        frequency: number;
    }[];
}

export const InteractionAssets: FC<InteractionAssetsProps> = () => {
    return (
        <div className="my-10">
            <PageTitle
                title="Interaction & Assets Used analysis"
                rightActions={[
                    {
                        action: () => null,
                        buttonTitle: "Overview",
                    },
                ]}
            />
            <div className="grid mt-5 grid-cols-12 gap-5">
                <div className="xl:col-span-6 lg:col-span-6 col-span-12 md:col-span-6">
                    <GraphContainer title="Interaction Type Frequency">
                        <InteractionTypeFrequencyHeatmap/>
                    </GraphContainer>
                </div>
                <div className="xl:col-span-6 lg:col-span-6 col-span-12 md:col-span-6">
                    <GraphContainer title="Usage of different Assets">
                        <div>Clustered bar chart</div>
                    </GraphContainer>
                </div>
            </div>
        </div>
    );
};
