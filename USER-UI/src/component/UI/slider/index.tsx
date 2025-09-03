import {Swiper, SwiperSlide} from "swiper/react";
import {Autoplay, Pagination} from "swiper/modules";
// @ts-ignore
import "swiper/css";
// @ts-ignore
import "swiper/css/autoplay";
// @ts-ignore
import "swiper/css/pagination";
import {FC} from "react";

export interface AppSliceProps {
    sliderContent: {
        image: string;
        title: string;
        desc: string;
    }[];
}

export const Slider: FC<AppSliceProps> = ({sliderContent}) => {
    return (
        <Swiper
            className="w-[70%] h-[60%] max-w-full"
            spaceBetween={50}
            slidesPerView={1}
            autoplay={{delay: 1500, disableOnInteraction: false}}
            modules={[Autoplay, Pagination]}
        >
            {sliderContent.map(({desc, image, title}, i) => (
                <SwiperSlide key={i}>
                    <div
                        className="swiper-bg flex gap-10 items-center justify-center py-20 flex-col px-20 h-full bg-opacity-100 rounded-lg">
                        <div className="w-[13rem] h-[13rem]">
                            <img
                                src={image}
                                className="w-full h-full"
                                alt={title}
                            />
                        </div>
                        <div className="text-center">
                            <h6 className="font-bold text-lg text-white">
                                {title}
                            </h6>
                            <p className="text-md font-normal text-white mt-5 opacity-70">
                                {desc}
                            </p>
                        </div>
                    </div>
                </SwiperSlide>
            ))}
        </Swiper>
    );
};
