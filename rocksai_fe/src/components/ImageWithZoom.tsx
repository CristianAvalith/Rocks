"use client";

import { useEffect, useRef } from "react";
import { useTheme } from "@mui/material";
import api from "@/lib/axios";

interface MarkSelected {
  id: number;
  title: string;
  x: number;
  y: number;
}

interface Props {
  imageName: string;
  wellName: string;
  setError: any;
  setMarkSelected: any;
  markSelected: MarkSelected | null;
  depthStart: number;
  depthEnd: number;
}

const ImageWithZoom = ({
  imageName,
  wellName,
  setError,
  setMarkSelected,
  markSelected,
  depthStart,
  depthEnd,
}: Props) => {
  const viewerRef = useRef<HTMLDivElement>(null);
  const osdViewer = useRef<any>(null);
  const theme = useTheme();

  useEffect(() => {
    let viewer: any;

    if (viewerRef.current) {
      import("openseadragon").then((OpenSeadragonData) => {
        const OpenSeadragon = OpenSeadragonData.default;

        viewer = OpenSeadragon({
          element: viewerRef.current!,
          prefixUrl: "https://openseadragon.github.io/openseadragon/images/",
          tileSources: `${process.env.NEXT_PUBLIC_URL_BACKEND}/api/v1/rock/get-dzi?wellName=${wellName}&fileName=${imageName}`,
          showNavigator: true,
          crossOriginPolicy: "Anonymous",
          gestureSettingsMouse: {
            scrollToZoom: true,
            clickToZoom: false,
          },
          zoomPerScroll: 1.2,
          showNavigationControl: false,
          showHomeControl: false,
          showZoomControl: false,
          showFullPageControl: false,
          drawer: "canvas",
        });

        viewer.addHandler("open", () => {
          api
            .get(`/api/v1/rock/list-marks?rockName=${imageName}`)
            .then((res) => {
              if (Array.isArray(res.data.data.marks)) {
                res.data.data.marks.forEach((mark: any) => {
                  const marker = document.createElement("div");
                  marker.style.width = "15px";
                  marker.style.height = "15px";
                  marker.style.background = "#C5CBBF";
                  marker.style.borderRadius = "50%";
                  marker.style.border = "3px solid #1F3D33";
                  marker.style.position = "absolute";
                  marker.style.cursor = "pointer";
                  marker.style.pointerEvents = "auto";
                  marker.style.zIndex = "49";
                  marker.title = mark.title || "";
                  marker.id = "idMark:" + mark.id;
                  marker.classList = "mark";

                  const innerDot = document.createElement("div");
                  innerDot.style.width = "6px";
                  innerDot.style.height = "6px";
                  innerDot.style.background = "#1F3D33";
                  innerDot.style.borderRadius = "50%";
                  innerDot.style.margin = "auto";
                  innerDot.style.position = "relative";
                  innerDot.style.top = "50%";
                  innerDot.style.transform = "translateY(-50%)";

                  marker.appendChild(innerDot);

                  viewer.addOverlay({
                    element: marker,
                    location: new OpenSeadragon.Point(mark.x, mark.y),
                    placement: OpenSeadragon.Placement.CENTER,
                    checkResize: false,
                  });

                  new OpenSeadragon.MouseTracker({
                    element: document.getElementById("idMark:" + mark.id),
                    clickHandler: () => {
                      setMarkSelected(mark);
                    },
                  });
                });
              }
            })
            .catch(() => {
              setError(
                "Error al cargar las marcas. Por favor reinicie el navegador."
              );
            });
        });

        viewer.addHandler("canvas-double-click", async (event: any) => {
          const point = viewer.viewport.pointFromPixel(event.position);
          const marker = document.createElement("div");
          marker.style.width = "15px";
          marker.style.height = "15px";
          marker.style.background = "#C5CBBF";
          marker.style.borderRadius = "50%";
          marker.style.border = "3px solid #1F3D33";
          marker.style.position = "absolute";
          marker.style.cursor = "pointer";
          marker.style.pointerEvents = "auto";
          marker.style.zIndex = "49";
          marker.title = `${(
            depthStart +
            (depthEnd - depthStart) * (point.y / 3.333)
          ).toFixed(2)} m`;
          marker.classList = "mark";

          const innerDot = document.createElement("div");
          innerDot.style.width = "6px";
          innerDot.style.height = "6px";
          innerDot.style.background = "#1F3D33";
          innerDot.style.borderRadius = "50%";
          innerDot.style.margin = "auto";
          innerDot.style.position = "relative";
          innerDot.style.top = "50%";
          innerDot.style.transform = "translateY(-50%)";

          marker.appendChild(innerDot);

          api
            .post(`/api/v1/rock/save-mark`, {
              x: point.x,
              y: point.y,
              rockName: imageName,
              title: `${(
                depthStart +
                (depthEnd - depthStart) * (point.y / 3.333)
              ).toFixed(2)} m`,
            })
            .then((res) => {
              marker.id = "idMark:" + res.data.data.mark.id;
              viewer.addOverlay({
                element: marker,
                location: point,
                checkResize: false,
              });
              new OpenSeadragon.MouseTracker({
                element: document.getElementById(
                  "idMark:" + res.data.data.mark.id
                ),
                clickHandler: (e: any) => {
                  setMarkSelected(res.data.data.mark);
                },
              });
              setMarkSelected(res.data.data.mark);
            })
            .catch(() => {
              setError("Error al crear la nueva marca.");
            });
        });

        viewer.addHandler("tile-drawn", () => {
          if (!osdViewer.current) {
            osdViewer.current = viewer;
          }
        });
      });
    }
  }, []);

  useEffect(() => {
    const allMarks = document.getElementsByClassName("mark");

    Array.from(allMarks).forEach((element: any) => {
      element.style.background = "#C5CBBF";
    });

    const theMark = document.getElementById("idMark:" + markSelected?.id);
    if (theMark) {
      theMark.style.background = "red";
    }
  }, [markSelected]);

  const zoomIn = () => {
    osdViewer.current?.viewport.zoomBy(1.2);
    osdViewer.current?.viewport.applyConstraints();
  };

  const zoomOut = () => {
    osdViewer.current?.viewport.zoomBy(0.8);
    osdViewer.current?.viewport.applyConstraints();
  };

  const resetView = () => {
    osdViewer.current?.viewport.goHome();
  };

  const toggleFullscreen2 = () => {
    setTimeout(() => {
      if (!osdViewer.current) return;

      const isFull = osdViewer.current.isFullPage();
      osdViewer.current.setFullScreen(!isFull);
    }, 0);
  };

  const toggleFullscreen = () => {
    setMarkSelected(null);
    toggleFullscreen2();
  };

  return (
    <div
      ref={viewerRef}
      className={`relative w-full h-full border-2 rounded-[20px] overflow-hidden `}
    >
      <div className="absolute top-3 left-3 flex flex-col gap-2.5 z-10">
        <button onClick={zoomIn} title="Mas zoom">
          <svg
            fill="none"
            stroke="currentColor"
            className={`w-[19px]  h-[19px] text-white rounded-3xl !p-1  ${
              theme.palette.mode === "dark"
                ? "bg-ytec-grey text-ytec-magenta"
                : "bg-ytec-magenta"
            }`}
            strokeWidth="2"
            viewBox="0 0 24 24"
          >
            <path d="M12 5v14m-7-7h14" />
          </svg>
        </button>
        <button onClick={zoomOut} title="Menos zoom">
          <svg
            fill="none"
            stroke="currentColor"
            className={`w-[19px]  h-[19px] text-white rounded-3xl !p-1 ${
              theme.palette.mode === "dark"
                ? "bg-ytec-grey text-ytec-magenta"
                : "bg-ytec-magenta"
            }`}
            strokeWidth="2"
            viewBox="0 0 24 24"
          >
            <path d="M5 12h14" />
          </svg>
        </button>
        <button onClick={resetView} title="Reiniciar vista">
          <svg
            fill="none"
            stroke="currentColor"
            className={`w-[19px]  h-[19px] text-white rounded-3xl !p-1 ${
              theme.palette.mode === "dark"
                ? "bg-ytec-grey text-ytec-magenta"
                : "bg-ytec-magenta"
            }`}
            strokeWidth="2"
            viewBox="0 0 24 24"
          >
            <path d="M3 12a9 9 0 1 0 9-9v2.5" />
          </svg>
        </button>
        <button onClick={toggleFullscreen} title="Pantalla completa">
          <svg
            fill="none"
            stroke="currentColor"
            className={`w-[19px]  h-[19px] text-white rounded-3xl !p-1 ${
              theme.palette.mode === "dark"
                ? "bg-ytec-grey text-ytec-magenta"
                : "bg-ytec-magenta "
            }`}
            strokeWidth="2"
            viewBox="0 0 24 24"
          >
            <path d="M8 3H5a2 2 0 0 0-2 2v3M16 3h3a2 2 0 0 1 2 2v3M8 21H5a2 2 0 0 1-2-2v-3M16 21h3a2 2 0 0 0 2-2v-3" />
          </svg>
        </button>
      </div>
    </div>
  );
};

export default ImageWithZoom;
