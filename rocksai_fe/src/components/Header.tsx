"use client";
import React from "react";
import ThemeToggleButton from "./ThemeToggleButton";
import Image from "next/image";
import { useTheme } from "@mui/material";
const Header = () => {
  const theme = useTheme();
  return (
    <div className="flex  w-full border-ytec-magenta border-b-2  text-white">
      <div className="flex w-full ">
        <Image
          src="/assets/y_tec_logo.jpg"
          alt="Logo"
          width={100}
          height={50}
          className=" "
        />
        <p
          className={`flex w-full justify-center items-center  text-xl ${
            theme.palette.mode === "dark"
              ? "text-ytec-grey"
              : "text-ytec-magenta"
          }`}
        >
          Visualizador de Muestras Geológicas
        </p>
      </div>

      <ThemeToggleButton />
    </div>
  );
};

export default Header;
