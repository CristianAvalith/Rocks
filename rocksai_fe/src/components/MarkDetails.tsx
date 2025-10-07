"use client";

import CloseIcon from "@mui/icons-material/Close";
import CheckIcon from "@mui/icons-material/Check";
import ReactDOM from "react-dom";
import api from "@/lib/axios";
import { useState, useEffect } from "react";
import FormMarkDetails from "./FormMarkDetails";
import { IconButton, useTheme } from "@mui/material";
import DropdownNotes from "./DropdownNotes";

interface MarkSelected {
  id: number;
  title: string;
  x: number;
  y: number;
}

interface MarkDetailsProps {
  markSelected: MarkSelected | null;
  setMarkSelected: any;
  setError: any;
  setSuccess: any;
}

const MarkDetails = ({
  markSelected,
  setMarkSelected,
  setError,
  setSuccess,
}: MarkDetailsProps) => {
  const [isDeleteModalVisible, setIsDeleteModalVisible] = useState(false);
  const [isCreateNoteModalVisible, setIsCreateNoteModalVisible] =
    useState(false);
  const [noteToEdit, setNoteToEdit] = useState(null);
  const [detailsData, setDetailsData] = useState<any>([]);
  const [isDeleteNoteModal, setIsDeleteNoteModal] = useState(false);

  const theme = useTheme();
  const borderColor =
    theme.palette.mode === "dark" ? "text-ytec-magenta" : "text-ytec-magenta";

  const backgroundColor = theme.palette.mode === "dark" ? "black" : "white";

  const textColor =
    theme.palette.mode === "dark" ? "text-ytec-grey" : "text-ytec-magenta";

  const closeDrawer = () => {
    setMarkSelected(null);
    setIsDeleteModalVisible(false);
    setIsCreateNoteModalVisible(false);
    setNoteToEdit(null);
  };

  const openDeleteMark = () => {
    setIsDeleteModalVisible(true);
  };

  const closeDeleteMark = () => {
    setIsDeleteModalVisible(false);
  };

  const deleteMark = async () => {
    closeDrawer();
    api
      .delete(`/api/v1/rock/delete-mark?markId=${markSelected?.id}`)
      .then(() => {
        const elem = document.getElementById("idMark:" + markSelected?.id);
        if (elem) {
          elem.style.display = "none";
        }
        setSuccess("Marca borrada correctamente.");
      })
      .catch((err) => {
        if (err.status === 503) {
          const elem = document.getElementById("idMark:" + markSelected?.id);
          if (elem) {
            elem.style.display = "none";
          }
          setSuccess("Marca borrada correctamente.");
        } else {
          setError("Error al borrar la marca.");
        }
      });
  };

  const openCreateNote = () => {
    setIsCreateNoteModalVisible(true);
  };

  const closeCreateNote = () => {
    setIsCreateNoteModalVisible(false);
    setNoteToEdit(null);
  };

  useEffect(() => {
    const loadDetails = async () => {
      try {
        const response = await api.get(
          `/api/v1/rock/list-detail-by-mark?markId=${markSelected?.id}`
        );

        if (response.data?.data?.details.length > 0) {
          const details = response.data?.data?.details;

          const repairedDetails = details.map((det: any) => {
            if (det.url) {
              det.url = det.url.replace(/^https?:\/\/[^/]+/, "");
            }
            return det;
          });

          setDetailsData(repairedDetails);
        } else {
          setDetailsData([]);
        }
      } catch (err) {
        setError("Error al cargar los detalles de la marca");
      }
    };

    if (
      markSelected &&
      !isCreateNoteModalVisible &&
      noteToEdit === null &&
      !isDeleteNoteModal
    ) {
      loadDetails();
    }
  }, [markSelected, isCreateNoteModalVisible, noteToEdit, isDeleteNoteModal]);

  const content = (
    <div
      className={`fixed flex flex-col justify-between top-4 right-0 h-[95vh] w-[420px] rounded-l-2xl shadow-lg transition-transform duration-300 z-100 border-2 ${
        markSelected ? "translate-x-0" : "translate-x-full"
      } ${textColor}`}
      style={{
        borderColor: borderColor,
        backgroundColor: backgroundColor,
      }}
    >
      {!isDeleteModalVisible &&
        !isCreateNoteModalVisible &&
        noteToEdit === null && (
          <>
            <div className="flex justify-end">
              <IconButton
                onClick={() => {
                  closeDrawer();
                }}
                sx={{
                  color: theme.palette.mode === "dark" ? "white" : "#8a215c",
                }}
              >
                <CloseIcon />
              </IconButton>
            </div>
            <div className="flex flex-col items-center overflow-y-auto min-h-[70vh]">
              <h2 className="text-2xl font-bold mb-8!">
                Profundidad: {markSelected?.title}
              </h2>
              {detailsData.length === 0 && (
                <p className="text-xl">No hay notas</p>
              )}
              {detailsData.length > 0 && (
                <DropdownNotes
                  detailsData={detailsData}
                  setNoteToEdit={setNoteToEdit}
                  setError={setError}
                  setSuccess={setSuccess}
                  isDeleteNoteModal={isDeleteNoteModal}
                  setIsDeleteNoteModal={setIsDeleteNoteModal}
                />
              )}
            </div>
            <div className="flex justify-between">
              <IconButton
                onClick={() => {
                  openCreateNote();
                }}
                sx={{
                  color: "white",
                  backgroundColor: "var(--color-ytec-green)",
                  "&&:hover": {
                    backgroundColor: "var(--color-ytec-grey)",
                    color: "var(--color-ytec-purple)",
                  },
                  borderRadius: "6px",
                  marginBottom: "5px",
                  marginLeft: "5px",
                  fontSize: "0.8rem",
                }}
              >
                <p>Agregar nota</p>
              </IconButton>
              <IconButton
                onClick={() => {
                  openDeleteMark();
                }}
                sx={{
                  color: "white",
                  backgroundColor: "red",
                  "&&:hover": {
                    backgroundColor: "var(--color-ytec-grey)",
                    color: "var(--color-ytec-purple)",
                  },
                  borderRadius: "6px",
                  marginBottom: "5px",
                  marginRight: "5px",
                  fontSize: "0.8rem",
                }}
              >
                <p>Borrar marca</p>
              </IconButton>
            </div>
          </>
        )}

      {isDeleteModalVisible && (
        <>
          <div className="flex justify-end">
            <IconButton
              onClick={() => {
                closeDrawer();
              }}
              sx={{
                color: theme.palette.mode === "dark" ? "white" : "#8a215c",
              }}
            >
              <CloseIcon />
            </IconButton>
          </div>

          <div className="flex flex-col items-center h-[80vh] pl-5! pr-5!">
            <h2 className="text-2xl font-bold text-center mb-5!">
              ¿Estas seguro que queres borrar esta marca?
            </h2>
            <p className="text-center">
              Todas las imagenes y notas relacionadas a la marca seran
              eliminadas.
            </p>
            <div className="mt-5!">
              <IconButton
                onClick={() => {
                  closeDeleteMark();
                }}
                sx={{
                  color: "white",
                  backgroundColor: "var(--color-ytec-navy)",
                  "&&:hover": {
                    backgroundColor: "var(--color-ytec-grey)",
                    color: "var(--color-ytec-purple)",
                  },
                  borderRadius: "10px",
                  marginRight: "3px",
                  fontSize: "0.8rem",
                }}
              >
                No, mantener
                <CloseIcon />
              </IconButton>
              <IconButton
                onClick={() => {
                  deleteMark();
                }}
                sx={{
                  color: "white",
                  backgroundColor: "red",
                  "&&:hover": {
                    backgroundColor: "var(--color-ytec-grey)",
                    color: "var(--color-ytec-purple)",
                  },
                  borderRadius: "10px",
                  marginLeft: "3px",
                  fontSize: "0.8rem",
                }}
              >
                Si, eliminar
                <CheckIcon />
              </IconButton>
            </div>
          </div>
        </>
      )}

      {(isCreateNoteModalVisible || noteToEdit !== null) && (
        <>
          <div className="flex justify-between">
            <IconButton
              onClick={() => {
                closeCreateNote();
              }}
              sx={{
                color: theme.palette.mode === "dark" ? "white" : "#8a215c",
              }}
            >
              <p className="text-[1rem]">Volver</p>
            </IconButton>
            <IconButton
              onClick={() => {
                closeDrawer();
              }}
              sx={{
                color: theme.palette.mode === "dark" ? "white" : "#8a215c",
              }}
            >
              <CloseIcon />
            </IconButton>
          </div>
          <FormMarkDetails
            markSelected={markSelected}
            setError={setError}
            setSuccess={setSuccess}
            setIsCreateNoteModalVisible={setIsCreateNoteModalVisible}
            noteToEdit={noteToEdit}
            setNoteToEdit={setNoteToEdit}
          />
        </>
      )}
    </div>
  );

  return markSelected ? ReactDOM.createPortal(content, document.body) : null;
};

export default MarkDetails;
