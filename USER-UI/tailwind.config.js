const plugin = require("tailwindcss/plugin");

/** @type {import('tailwindcss').Config} */
export default {
  content: ["./index.html", "./src/**/*.{js,ts,jsx,tsx}"],
  darkMode: "class",
  theme: {
    extend: {
      fontSize: {
        defaultSize: "0.813rem",
        xs: "0.75rem",
        sm: "0.875rem",
        base: "1rem",
        lg: "1.125rem",
        xl: "1.25rem",
        "2xl": "1.5rem",
        "3xl": "1.875rem",
        "4xl": "2.25rem",
        "5xl": "3rem",
        "6xl": "3.75rem",
        "7xl": "4.5rem",
        "8xl": "6rem",
        "9xl": "8rem",
      },
      colors: {
        primary: {
          50: "#f1fcf2",
          100: "#defae3",
          200: "#bff3c8",
          300: "#8ee79e",
          400: "#3dcd58",
          500: "#2eb948",
          600: "#209938",
          700: "#1d782f",
          800: "#1c5f29",
          900: "#194e25",
          950: "#082b11",
        },
        menuText: "#A3AED1",
        lightBody: "#F0F1F7",
      },
      fontFamily: {
        sans: ["CustomFont", "sans-serif"],
      },
    },
  },
  plugins: [
    plugin(function ({ addBase }) {
      addBase({
        form: {
          autoComplete: "off",
        },
      });
    }),
  ],
};
