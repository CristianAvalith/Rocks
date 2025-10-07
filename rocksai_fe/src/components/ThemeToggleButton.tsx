"use client";

import { IconButton, Tooltip } from "@mui/material";
import { useColorMode } from "@/theme/ColorModeContext";
import Brightness4Icon from "@mui/icons-material/Brightness4";
import Brightness7Icon from "@mui/icons-material/Brightness7";

export default function ThemeToggleButton() {
  const { toggleColorMode, mode } = useColorMode();

  return (
    <Tooltip title={`Cambiar a modo ${mode === "dark" ?"claro" : "oscuro" }`}>
      <IconButton onClick={toggleColorMode}>
        {mode === "dark" ?<Brightness7Icon />: <Brightness4Icon /> }
      </IconButton>
    </Tooltip>
  );
}
