"use client";

import { useState, useMemo, useEffect, useRef } from "react";
import { useTheme } from "@mui/material";
import ImageWithZoom from "@/components/ImageWithZoom";
import Toast from "@/components/Toast";
import LoadingOverlay from "@/components/LoadingOverlay";
import WellSelector from "@/components/WellSelector";
import api from "@/lib/axios";
import { motion, AnimatePresence } from "framer-motion";
import ArrowBackIosNewIcon from "@mui/icons-material/ArrowBackIosNew";
import ArrowForwardIosIcon from "@mui/icons-material/ArrowForwardIos";
import MarkDetails from "@/components/MarkDetails";
import { MeterRule } from "@/components/MeterRule";

interface RockData {
  id: number;
  well: {
    id: number;
    name: string;
  };
  name: string;
  depthStart: number;
  depthEnd: number;
}

interface WellData {
  id: number;
  name: string;
}

interface MarkSelected {
  id: number;
  title: string;
  x: number;
  y: number;
}

const IMAGES_PER_PAGE = 13;
const INITIAL_LOADING_TIMEOUT = 5000;

const Home = () => {
  const theme = useTheme();
  const [firstRockToView, setFirstRockToView] = useState(0);
  const [error, setError] = useState("");
  const [success, setSuccess] = useState("");
  const [loading, setLoading] = useState({
    initial: true,
    wells: false,
    rocks: false,
  });
  const [selectedWell, setSelectedWell] = useState("");
  const [wellsData, setWellsData] = useState<WellData[]>([]);
  const [rocksData, setRocksData] = useState<RockData[]>([]);
  const [markSelected, setMarkSelected] = useState<MarkSelected | null>(null);
  const [containerHeight, setContainerHeight] = useState(600);
  const containerRef = useRef<HTMLDivElement>(null);

  useEffect(() => {
    if (containerRef.current) {
      const resizeObserver = new ResizeObserver((entries) => {
        for (let entry of entries) {
          setContainerHeight(entry.contentRect.height);
        }
      });

      resizeObserver.observe(containerRef.current);
      return () => resizeObserver.disconnect();
    }
  }, []);

  useEffect(() => {
    const controller = new AbortController();
    const timeoutId = setTimeout(() => {
      controller.abort();
      setError("Tiempo de espera agotado. Por favor recargue la página.");
      setLoading((prev) => ({ ...prev, initial: false }));
    }, INITIAL_LOADING_TIMEOUT);

    const loadWells = async () => {
      try {
        setLoading((prev) => ({ ...prev, wells: true }));
        const response = await api.get("/api/v1/rock/list-wells", {
          signal: controller.signal,
        });

        if (response.data?.data?.wells) {
          setWellsData(response.data.data.wells);
        }
      } catch (err) {
        if (!controller.signal.aborted) {
          console.error("Error loading wells:", err);
          setError("Error al cargar los pozos disponibles");
        }
      } finally {
        clearTimeout(timeoutId);
        setLoading((prev) => ({ ...prev, initial: false, wells: false }));
      }
    };

    loadWells();

    return () => {
      controller.abort();
      clearTimeout(timeoutId);
    };
  }, []);

  useEffect(() => {
    if (!selectedWell) return;

    const controller = new AbortController();

    const loadRocks = async () => {
      try {
        setLoading((prev) => ({ ...prev, rocks: true }));
        setError("");

        const response = await api.get(
          `/api/v1/rock/list-rocks-by-well?wellId=${selectedWell}`,
          {
            signal: controller.signal,
          }
        );

        if (response.data?.data?.rocks) {
          setRocksData(response.data.data.rocks);
          setFirstRockToView(0);
        } else {
          setRocksData([]);
          setError("No se encontraron muestras para este pozo");
        }
      } catch (err) {
        if (!controller.signal.aborted) {
          console.error("Error loading rocks:", err);
          setError("Error al cargar las muestras del pozo");
          setRocksData([]);
        }
      } finally {
        setLoading((prev) => ({ ...prev, rocks: false }));
      }
    };

    loadRocks();

    return () => controller.abort();
  }, [selectedWell]);

  const imagesToView = useMemo(() => {
    return rocksData.slice(firstRockToView, firstRockToView + IMAGES_PER_PAGE);
  }, [firstRockToView, rocksData]);

  const handlePrev = () => {
    setFirstRockToView((prev) => Math.max(prev - 1, 0));
  };

  const handleNext = () => {
    if (rocksData.length <= IMAGES_PER_PAGE) return;
    setFirstRockToView((prev) =>
      Math.min(prev + 1, rocksData.length - IMAGES_PER_PAGE)
    );
  };

  const getRockType = (name: string): string => {
    const parts = name.split("-");
    return parts.length > 1
      ? parts[1].charAt(0).toUpperCase() + parts[1].slice(1)
      : name;
  };

  const buttonStyle = (disabled: boolean) =>
    `relative flex items-center justify-center w-[100px] h-[100px] bg-transparent overflow-hidden ${
      disabled
        ? "opacity-50 cursor-not-allowed"
        : "cursor-pointer hover:opacity-80"
    }`;

  const arrowStyle = `absolute w-0 h-0 border-t-[50px] border-t-transparent border-b-[50px] border-b-transparent transition-all duration-300 ease-in-out opacity-0 group-hover:opacity-100 group-hover:translate-x-0`;

  if (loading.initial) {
    return (
      <main className="flex flex-col items-center justify-center min-h-screen p-24">
        <h1 className="mb-4 text-4xl font-bold">Iniciando sistemas</h1>
        <h2 className="text-2xl">Por favor, espere...</h2>
        <Toast
          open={error !== ""}
          message={error}
          severity="error"
          onClose={() => setError("")}
        />
        <LoadingOverlay open={loading.initial} />
      </main>
    );
  }

  if (wellsData.length === 0 && !loading.wells) {
    return (
      <main className="flex flex-col items-center justify-center min-h-screen p-24">
        <h1 className="mb-4 text-4xl font-bold">
          {error || "No hay pozos disponibles"}
        </h1>
        <button
          onClick={() => window.location.reload()}
          className="px-4 py-2 mt-4 text-white bg-blue-600 rounded hover:bg-blue-700"
        >
          Recargar página
        </button>
        <Toast
          open={error !== ""}
          message={error}
          severity="error"
          onClose={() => setError("")}
        />
      </main>
    );
  }

  if (rocksData.length === 0 && selectedWell && !loading.rocks) {
    return (
      <main className="flex flex-col items-center justify-center min-h-screen p-24">
        <h1 className="mb-4 text-4xl font-bold">
          {error || "No se encontraron muestras"}
        </h1>
        <button
          onClick={() => setSelectedWell("")}
          className="px-4 py-2 mt-4 text-white bg-blue-600 rounded hover:bg-blue-700"
        >
          Volver a seleccionar pozo
        </button>
        <Toast
          open={error !== ""}
          message={error}
          severity="error"
          onClose={() => setError("")}
        />
      </main>
    );
  }

  return (
    <main className="p-4 md:p-24 space-y-8">
      <div className="flex flex-col !p-14">
        <WellSelector
          selectedWell={selectedWell}
          setSelectedWell={setSelectedWell}
          setRocksData={setRocksData}
          setError={setError}
          setLoading={setLoading}
          wellsData={wellsData}
          setMarkSelected={setMarkSelected}
        />
        <div >
          {loading.rocks ? (
            <div className="flex justify-center items-center h-64">
              <p>Cargando muestras...</p>
            </div>
          ) : (
            imagesToView.length > 0 && (
              <section className=" flex items-center justify-center w-full h-full  ">
                {rocksData.length > IMAGES_PER_PAGE && (
                  <button
                    disabled={firstRockToView === 0}
                    onClick={handlePrev}
                    className={`group ${buttonStyle(firstRockToView === 0)}`}
                    aria-label="Muestras anteriores"
                  >
                    <div
                      className={`${arrowStyle} border-r-[60px] left-[20px] translate-x-[20px] ${
                        theme.palette.mode === "dark"
                          ? "border-r-buttonDark"
                          : "border-r-buttonLight"
                      }`}
                    />
                    <ArrowBackIosNewIcon
                      fontSize="large"
                      className={`z-10 ${
                        theme.palette.mode === "dark"
                          ? "text-textButtonLight"
                          : "text-textButtonDark"
                      }`}
                    />
                  </button>
                )}

                <div className="flex  h-full " ref={containerRef}>
                  <MeterRule containerHeight={containerHeight} />
                  
                  <article
                  className="flex items-center justify-center overflow-hidden  gap-1 "
                    style={{
                      width:
                        imagesToView.length === IMAGES_PER_PAGE
                          ? "calc(100vw - 200px)"
                          : `${imagesToView.length * 100}px`,
                    }}
                    >
                      
                    <AnimatePresence initial={false} mode="popLayout">
                        {imagesToView.map((imageData) => (
                        
                        <motion.div
                          key={imageData.id}
                          className={`flex flex-col items-center justify-center h-full  ${
                            theme.palette.mode === "dark"
                              ? "text-white"
                              : "text-ytec-grey"
                          }`}
                          style={{
                            width:
                              imagesToView.length === IMAGES_PER_PAGE
                                ? "7.5%"
                                : "90px",
                          }}
                          initial={{ opacity: 0, scale: 0.95, y: 20 }}
                          animate={{ opacity: 1, scale: 1, y: 0 }}
                          exit={{ opacity: 0, scale: 0.95, y: -20 }}
                          transition={{ duration: 0.3, ease: "easeOut" }}
                          whileHover={{ scale: 1.03 }}
                        >
                            <div className={`  font-semibold capitalize mb-1 text-sm !pt-3 ${theme.palette.mode == "dark"
                                ? "text-white"
                                : "text-ytec-magenta"
                              }`}>
                              Cajón {getRockType(imageData.id.toString())}
                            </div>
                          <div
                            className={`  mb-1 text-sm font-medium ${
                              theme.palette.mode == "dark"
                                ? "text-white"
                                : "text-ytec-magenta"
                            }`}
                          >
                            {imageData.depthStart.toFixed(1)} m
                          </div>

                          <ImageWithZoom
                            imageName={imageData.name}
                            wellName={imageData.well.name}
                            setError={setError}
                            setMarkSelected={setMarkSelected}
                            markSelected={markSelected}
                            depthStart={imageData.depthStart}
                            depthEnd={imageData.depthEnd}
                          />

                          <div
                            className={`!mb-1 text-sm font-medium  ${
                              theme.palette.mode == "dark"
                                ? "text-white"
                                : "text-ytec-magenta"
                            }`}
                          >
                          
                            <div>{imageData.depthEnd.toFixed(1)} m</div>
                          </div>
                        </motion.div>
                      ))}
                    </AnimatePresence>
                  </article>
                </div>

                {rocksData.length > IMAGES_PER_PAGE && (
                  <button
                    disabled={
                      firstRockToView + IMAGES_PER_PAGE >= rocksData.length
                    }
                    onClick={handleNext}
                    className={`group ${buttonStyle(
                      firstRockToView + IMAGES_PER_PAGE >= rocksData.length
                    )}`}
                    aria-label="Muestras siguientes"
                  >
                    <div
                      className={`${arrowStyle} border-l-[60px] right-[20px] -translate-x-[20px] ${
                        theme.palette.mode === "dark"
                          ? "border-l-buttonDark"
                          : "border-l-ytec-sky-light"
                      }`}
                    />
                    <ArrowForwardIosIcon
                      fontSize="large"
                      className={`z-10 ${
                        theme.palette.mode === "dark"
                          ? "text-textButtonLight"
                          : "text-textButtonDark"
                      }`}
                    />
                  </button>
                )}
              </section>
            )
          )}
        </div>
      </div>
      <Toast
        open={error !== ""}
        message={error}
        severity="error"
        onClose={() => setError("")}
      />
      <Toast
        open={success !== ""}
        message={success}
        severity="success"
        onClose={() => {
          setSuccess("");
        }}
      />
      <LoadingOverlay open={loading.initial || loading.wells} />
      <MarkDetails
        markSelected={markSelected}
        setMarkSelected={setMarkSelected}
        setError={setError}
        setSuccess={setSuccess}
      />
    </main>
  );
};

export default Home;