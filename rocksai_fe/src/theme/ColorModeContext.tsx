"use client";

import { createContext, useContext, useEffect, useMemo, useState } from "react";
import { ThemeProvider, createTheme } from "@mui/material/styles";
import CssBaseline from "@mui/material/CssBaseline";
import { PaletteMode } from "@mui/material";
import Image from "next/image";
import { Button, ButtonGroup } from "@mui/material";

interface Props {
  children: React.ReactNode;
}

interface ThemeContextType {
  toggleColorMode: () => void;
  toggleBackgroundType: () => void;
  mode: PaletteMode;
  backgroundType: 'color' | 'image';
}

const ColorModeContext = createContext<ThemeContextType | undefined>(undefined);

export const useColorMode = () => {
  const context = useContext(ColorModeContext);
  if (!context)
    throw new Error("useColorMode must be used within ColorModeProvider");
  return context;
};

export default function ColorModeProvider({ children }: Props) {
  const [mode, setMode] = useState<PaletteMode>("light");
  const [backgroundType, setBackgroundType] = useState<'color' | 'image'>('color');

  useEffect(() => {
    const storedMode = localStorage.getItem("themeMode") as PaletteMode | null;
    const storedBgType = localStorage.getItem("backgroundType") as 'color' | 'image' | null;
    
    if (storedMode) setMode(storedMode);
    if (storedBgType) setBackgroundType(storedBgType);
  }, []);

  const toggleColorMode = () => {
    setMode((prevMode) => {
      const newMode = prevMode === "light" ? "dark" : "light";
      localStorage.setItem("themeMode", newMode);
      return newMode;
    });
  };

  const toggleBackgroundType = () => {
    setBackgroundType((prevType) => {
      const newType = prevType === 'color' ? 'image' : 'color';
      localStorage.setItem("backgroundType", newType);
      return newType;
    });
  };

  const theme = useMemo(
    () =>
      createTheme({
        palette: {
          mode,
          background: {
            default: mode === 'dark' ? '#121212' : '#f5f5f5',
            paper: mode === 'dark' ? '#1e1e1e' : '#ffffff',
          },
          
          
        },
      
        
      }),
    [mode]
  );

  return (
    <ColorModeContext.Provider value={{ toggleColorMode, toggleBackgroundType, mode, backgroundType }}>
      <ThemeProvider theme={theme}>
        <CssBaseline />
        
   
        <div className="fixed bottom-4 right-4 z-50">
          <ButtonGroup variant="contained" orientation="vertical">
            <Button 
              onClick={toggleBackgroundType}
 
              sx={{
                backgroundColor: '#d3c9c7',
              
                color: '#8a215c',
                
              }}
            >
              {backgroundType === 'color' ? 'Fondo' : 'Sin fondo'}
            </Button>
          </ButtonGroup>
        </div>

   
        <div className="fixed inset-0 -z-10">
          {backgroundType === 'color' ? (
            <div className={`w-full h-full transition-colors duration-300 ${
              mode === 'dark' ? 'bg-neutral-800' : 'bg-gray-100'
            }`} />
          ) : (
            <Image
              src="/assets/bg.jpeg"
              alt="Fondo"
              fill
              className={`object-cover transition-all duration-300 ${
                mode === "dark"
                  ? "opacity-30 contrast-125 brightness-90"
                  : "opacity-50 contrast-125 brightness-100"
              }`}
              priority
              quality={50}
            />
          )}
        </div>


        <div className="relative min-h-screen w-full">
          <div className="relative">
            {children}
          </div>
        </div>
      </ThemeProvider>
    </ColorModeContext.Provider>
  );
}