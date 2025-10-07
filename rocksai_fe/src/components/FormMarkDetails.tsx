import { useState } from "react";
import { Formik, Form, Field, ErrorMessage } from "formik";
import * as Yup from "yup";
import api from "@/lib/axios";
import axios from "axios";

const initialUrl = process.env.NEXT_PUBLIC_URL_BACKEND;

const validationSchema = Yup.object({
  text: Yup.string()
    .required("Este campo es obligatorio")
    .min(2, "Debe tener al menos 2 caracteres")
    .max(10000, "No puede superar los 10000 caracteres"),
  image: Yup.mixed().notRequired(),
});

interface MarkSelected {
  id: number;
  title: string;
  x: number;
  y: number;
}

interface MarkDetailsProps {
  markSelected: MarkSelected | null;
  setError: any;
  setSuccess: any;
  setIsCreateNoteModalVisible: any;
  noteToEdit: any;
  setNoteToEdit: any;
}

const FormMarkDetails = ({
  markSelected,
  setError,
  setSuccess,
  setIsCreateNoteModalVisible,
  noteToEdit,
  setNoteToEdit,
}: MarkDetailsProps) => {
  const [imagePreview, setImagePreview] = useState<string | null>(
    noteToEdit !== null ? initialUrl + noteToEdit.url : null
  );

  const saveNote = async (values: any) => {
    let body = {
      MarkId: markSelected?.id,
      Note: values.text,
      File: values.image,
    };

    if (!values.image) {
      delete body.File;
    }

    if (noteToEdit) {
      if (!(values.image instanceof File)) {
        try {
          const response = await axios.get(initialUrl + noteToEdit.url, {
            responseType: "blob",
          });

          const blob = response.data;
          const file = new File(
            [blob],
            noteToEdit.url.split("/").pop() || "imagen.png",
            {
              type: blob.type,
              lastModified: new Date().getTime(),
            }
          );

          body.File = file;
        } catch (error) {
          console.error("Error al cargar imagen del backend:", error);
        }
      }

      api
        .post(
          `/api/v1/rock/add-detail`,
          { ...body },
          {
            headers: {
              "Content-Type": "multipart/form-data",
            },
          }
        )
        .then(() => {
          api
            .delete(`/api/v1/rock/delete-detail?detailId=${noteToEdit.id}`)
            .then(() => {
              setSuccess("Nota editada exitosamente.");
              setIsCreateNoteModalVisible(false);
              setNoteToEdit(null);
            })
            .catch(() => {
              setError("Error al editar la nota.");
            });
        })
        .catch(() => {
          setError("Error al crear la nueva nota.");
        });
    } else {
      api
        .post(
          `/api/v1/rock/add-detail`,
          { ...body },
          {
            headers: {
              "Content-Type": "multipart/form-data",
            },
          }
        )
        .then(() => {
          setSuccess("Nueva nota guardada.");
          setIsCreateNoteModalVisible(false);
          setNoteToEdit(null);
        })
        .catch(() => {
          setError("Error al crear la nueva nota.");
        });
    }
  };

  const initValues = {
    text: noteToEdit !== null ? noteToEdit.note : "",
    image: noteToEdit !== null ? initialUrl + noteToEdit.url : null,
  };

  return (
    <Formik
      initialValues={initValues}
      validationSchema={validationSchema}
      onSubmit={(values) => {
        saveNote(values);
      }}
    >
      {({ setFieldValue }) => (
        <Form className="flex flex-col gap-4 p-4! m-2! border rounded-lg overflow-y-auto h-[100%]">
          <div>
            <label htmlFor="text">Ingrese la nota:</label>
            <Field
              name="text"
              as="textarea"
              rows={3}
              className="w-full border p-2 rounded"
            />
            <div className="h-[25px]!">
              <ErrorMessage
                name="text"
                component="div"
                className="text-red-500 text-sm"
              />
            </div>
          </div>

          <div>
            <label htmlFor="image">Subir imagen (opcional)</label>
            <input
              name="image"
              type="file"
              accept="image/*"
              onChange={(event) => {
                const file = event.currentTarget.files?.[0] || null;
                setFieldValue("image", file);
                if (file) {
                  const previewUrl = URL.createObjectURL(file);
                  setImagePreview(previewUrl);
                } else {
                  setImagePreview(null);
                }
              }}
              className="w-full border rounded"
            />
          </div>

          {imagePreview && (
            <div className="mt-2 flex flex-col">
              <p className="text-sm mb-1">Vista previa:</p>
              <img
                src={imagePreview}
                alt="Vista previa"
                className="max-w-full max-h-64 border rounded"
              />
            </div>
          )}

          <button
            type="submit"
            className="bg-ytec-green text-white py-2 px-4 rounded hover:bg-ytec-grey hover:text-ytec-purple cursor-pointer"
          >
            Enviar
          </button>
        </Form>
      )}
    </Formik>
  );
};

export default FormMarkDetails;
