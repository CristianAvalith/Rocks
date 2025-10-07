"use client"

import { useTheme } from "@mui/material"

interface MeterRuleProps {
  containerHeight: number
  scale?: number 
}

export const MeterRule = ({ containerHeight, scale = 0.85 }: MeterRuleProps) => {
  const theme = useTheme()

  
  const ruleHeight = containerHeight * scale


  const marks = []
  for (let i = 0; i <= 100; i += 2) {
    marks.push(i / 100)
  }

  return (
    <div
      className="flex-shrink-0 !mr-1 flex flex-col items-center justify-center  !pt-8"
      style={{ height: `${containerHeight}px` }}
    >
      <div
        className={`w-8 relative ${theme.palette.mode === "dark" ? "bg-gray-800" : "bg-gray-200"}`}
        style={{ height: `${ruleHeight}px` }}
      >
        {marks.map((mark) => {
          const isHalfMeter = mark % 0.5 === 0
          const isDecimeter = mark % 0.1 === 0

          return (
            <div
              key={mark}
              className="absolute left-0 flex items-center w-full"
              style={{
                top: `${mark * 100}%`, 
                transform: "translateY(-50%)",
              }}
            >
              <div
                className={`${theme.palette.mode === "dark" ? "bg-gray-300" : "bg-gray-600"}`}
                style={{
                  width: isHalfMeter ? "12px" : isDecimeter ? "10px" : "6px",
                  height: isHalfMeter ? "2px" : isDecimeter ? "1.5px" : "1px",
                }}
              />
              {isHalfMeter && (
                <span className={`text-xs ml-1 ${theme.palette.mode === "dark" ? "text-white" : "text-black"}`}>
                  {mark}m
                </span>
              )}
            </div>
          )
        })}
      </div>
    </div>
  )
}
