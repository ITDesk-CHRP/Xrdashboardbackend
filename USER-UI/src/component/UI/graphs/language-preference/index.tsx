import { FC } from "react";
import { PageTitle } from "../../../common";
import { LanguagePreferencePieGraph } from "../language-distribution-pie";
import { GraphContainer } from "../container";
import { LanguagePreferenceBarGraph } from "../language-per-module-bar";

export interface LanguagePreferenceProps {
     languagePreference: { language: string; modules: number }[];
     languagePreferencePerModule: {
          language: string;
          modules: number;
     }[];
     moduleName: string;
}

export const LanguagePreference: FC<LanguagePreferenceProps> = ({
     languagePreference,
     languagePreferencePerModule,
}) => {
     return (
          <div className="my-10">
               <PageTitle title="Language Preference" />
               <div className="grid mt-5 grid-cols-12 md:grid-cols-12 gap-5 xl:lg:grid-cols-12">
                    <div className="col-span-12 md:col-span-4 xl:col-span-4">
                         <GraphContainer title="Language Preference Distribution">
                              <LanguagePreferencePieGraph
                                   graphData={languagePreference.map(
                                        (item) => ({
                                             name: item.language,
                                             value: item.modules,
                                        })
                                   )}
                              />
                         </GraphContainer>
                    </div>
                    <div className="col-span-12 md:col-span-8 xl:col-span-8">
                         <GraphContainer title="Preferred Languages Distribution">
                              <LanguagePreferenceBarGraph
                                   barDataKey={[
                                        {
                                             dataKey: "value",
                                             graphColor: "blue",
                                        },
                                   ]}
                                   graphData={languagePreferencePerModule.map(
                                        (item) => ({
                                             name: item.language as string,
                                             value: item.modules as number,
                                        })
                                   )}
                                   xAxisDataKey="name"
                              />
                         </GraphContainer>
                    </div>
               </div>
          </div>
     );
};
