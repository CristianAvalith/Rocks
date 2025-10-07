"use client";

import { useState, useEffect } from "react";
import { Box, Collapse, Typography, IconButton } from "@mui/material";
import ExpandMoreIcon from "@mui/icons-material/ExpandMore";
import { styled } from "@mui/material/styles";
import api from "@/lib/axios";

const initialUrl = process.env.NEXT_PUBLIC_URL_BACKEND;

const DropdownNotes = ({
  detailsData,
  setNoteToEdit,
  setError,
  setSuccess,
  isDeleteNoteModal,
  setIsDeleteNoteModal,
}: any) => {
  const [openId, setOpenId] = useState<string | null>(null);

  const handleToggle = (id: string) => {
    setOpenId((prev: any) => (prev === id ? null : id));
  };

  const ExpandMore = styled((props: any) => {
    const { expand, ...other } = props;
    return <IconButton {...other} />;
  })(({ theme, expand }: any) => ({
    transform: !expand ? "rotate(0deg)" : "rotate(180deg)",
    transition: theme.transitions.create("transform", {
      duration: theme.transitions.duration.shortest,
    }),
  }));

  const openDeleteNote = () => {
    setIsDeleteNoteModal(true);
  };

  const closeEditNote = () => {
    setIsDeleteNoteModal(false);
  };

  const openEditNote = (detail: any) => {
    setNoteToEdit(detail);
  };

  const deleteNote = (detail: any) => {
    api
      .delete(`/api/v1/rock/delete-detail?detailId=${detail.id}`)
      .then(() => {
        setSuccess("Nota borrada exitosamente.");
        setIsDeleteNoteModal(false);
      })
      .catch((err) => {
        if (err.status === 503) {
          setSuccess("Nota borrada exitosamente.");
        } else {
          setError("Error al borrar la nueva nota.");
        }
        setIsDeleteNoteModal(false);
      });
  };

  return (
    <Box width={"100%"}>
      {detailsData.map((detail: any) => {
        return (
          <Box key={detail.id} sx={{ mb: 1 }} justifyContent="start">
            <Box display="flex" alignItems="center">
              <ExpandMore
                expand={openId === detail.id}
                onClick={() => handleToggle(detail.id)}
              >
                <ExpandMoreIcon />
              </ExpandMore>
              <Typography
                onClick={() => handleToggle(detail.id)}
                sx={{ cursor: "pointer" }}
              >
                {detail.note.slice(0, 10)}
              </Typography>
            </Box>
            <Collapse in={openId === detail.id}>
              {!isDeleteNoteModal && (
                <Box sx={{ pl: 4, pt: 1 }}>
                  <Typography variant="body2">{detail.note}</Typography>
                  {detail.url && (
                    <div className=" !px-4 !my-2">
                      <img
                        src={initialUrl + detail.url}
                        alt={`id de la imagen: ${detail.id}`}
                      />
                    </div>
                  )}
                  <div className="flex justify-between gap-2">
                    <IconButton
                      onClick={() => {
                        openEditNote(detail);
                      }}
                      sx={{
                        color: "white",
                        backgroundColor: "var(--color-ytec-navy)",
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
                      <p>Editar nota</p>
                    </IconButton>
                    <IconButton
                      onClick={() => {
                        openDeleteNote();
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
                      <p>Borrar nota</p>
                    </IconButton>
                  </div>
                </Box>
              )}
              {isDeleteNoteModal && (
                <Box sx={{ pl: 4, pt: 1 }}>
                  <div className="flex justify-between">
                    <IconButton
                      onClick={() => {
                        closeEditNote();
                      }}
                      sx={{
                        color: "white",
                        backgroundColor: "var(--color-ytec-navy)",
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
                      <p>No, mantener</p>
                    </IconButton>
                    <IconButton
                      onClick={() => {
                        deleteNote(detail);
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
                      <p>Si, eliminar</p>
                    </IconButton>
                  </div>
                </Box>
              )}
            </Collapse>
          </Box>
        );
      })}
    </Box>
  );
};

export default DropdownNotes;
