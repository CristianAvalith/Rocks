"use client";

import { useTheme } from "@mui/material";
import api from "@/lib/axios";
import {
  FormControl,
  InputLabel,
  MenuItem,
  Select,
  SelectChangeEvent,
} from "@mui/material";

const WellSelector = ({
  selectedWell,
  setSelectedWell,
  setRocksData,
  setError,
  setLoading,
  wellsData,
  setMarkSelected,
}: any) => {
  const theme = useTheme();

  const getListRocks = async (wellId: string) => {
    api
      .get(`/api/v1/rock/list-rocks-by-well?wellId=${wellId}`)
      .then((res) => {
        setRocksData(res.data.data.rocks);
      })
      .catch(() => {
        setError("Error del sistema. Por favor reinicie el navegador.");
        setRocksData([]);
      })
      .finally(() => {
        setLoading(false);
      });
  };

  const handleChange = (event: SelectChangeEvent) => {
    setMarkSelected(null);
    setSelectedWell(event.target.value);
    setLoading(true);
    getListRocks(event.target.value);
  };

  return (
    <FormControl
      className={`relative w-52 mt-1 !mb-15 ml-12 rounded-lg ${
        theme.palette.mode === "dark" ? "bg-ytec-green" : "bg-ytec-grey "
      }`}
      sx={{
        "& .MuiInputLabel-root": {
          color: "white",
          "&.Mui-focused": {
            color: "white",
          },
        },
      }}
    >
      <div className={`absolute inset-0 rounded-lg pointer-events-none`} />
      <InputLabel
        id="well-selector-label"
        className={`${
          theme.palette.mode === "dark"
            ? "!text-ytec-grey"
            : "!text-ytec-purple"
        }`}
        sx={{
          position: "absolute",
          left: 10,
          justifyContent: "center",
   
          display: "flex",
          alignItems: "center",
          transformOrigin: "left center ",
          "&.Mui-focused, &.MuiInputLabel-shrink": {
            transform: "translateY(-22px) scale(0.75)",
            backgroundColor:
              theme.palette.mode === "dark"
                ? "rgb(30, 58, 50)"
                : "rgb(229, 231, 235)",
            padding: "0 4px",
            borderRadius: "4px",
            left: 10,
          },
        }}
      >
        Seleccionar Pozo
      </InputLabel>

      <Select
        labelId="well-selector-label"
        value={selectedWell}
        onChange={handleChange}
        className={`${
          theme.palette.mode === "dark" ? "!text-white" : "!text-ytec-magenta"
        }`}
        sx={{
          "& .MuiOutlinedInput-notchedOutline": { border: "none" },
          "& .MuiSelect-select": {
            padding: "12px 14px 14px 14px",
            borderRadius: "8px",
          },
          "& .MuiSvgIcon-root": {
            color: "white",
          },
        }}
        MenuProps={{
          PaperProps: {
            className:
              theme.palette.mode === "dark" ? "bg-ytec-purple" : "bg-ytec-grey",
          },
        }}
      >
        {wellsData.map((well: any) => (
          <MenuItem key={well.id} value={well.id}>
            {well.name}
          </MenuItem>
        ))}
      </Select>
    </FormControl>
  );
};

export default WellSelector;
