using System;
using System.Collections.Generic;
using System.Linq;
using Capa_Datos;

namespace Capa_Negocio
{
    public class CN_Producto
    {
        // 1. BUSCADOR GLOBAL CON FILTROS EN CASCADA (El estilo Facebook)
        public static List<tbl_pro> BuscarProductos(string texto, int provId, decimal precioMin, decimal precioMax, char estado,)
        {
            try
            {
                using (var dc = new DataClasses1DataContext())
                {
                    var query = dc.tbl_pro.AsQueryable();

                    // Filtro de texto global (Código, Nombre o Descripción)
                    if (!string.IsNullOrWhiteSpace(texto))
                    {
                        query = query.Where(p => p.pro_codigo.Contains(texto) ||
                                                 p.pro_nombre.Contains(texto) ||
                                                 p.pro_descripcion.Contains(texto));
                    }

                    // Filtro por Categoría/Proveedor Padre
                    if (provId > 0)
                        query = query.Where(p => p.prov_id == provId);



                    // Filtros de Rango de Precio
                    if (precioMin > 0)
                        query = query.Where(p => p.pro_precio >= precioMin);

                    if (precioMax > 0)
                        query = query.Where(p => p.pro_precio <= precioMax);

                    // Filtro de Estado (A = Activos, I = Inactivos, T = Todos)
                    if (estado != 'T')
                        query = query.Where(p => p.pro_estado == estado);

                    return query.OrderByDescending(p => p.pro_id).ToList();
                }
            }
            catch { return new List<tbl_pro>(); }
        }

        // 2. CREAR UN PRODUCTO (Manual)
        public static bool Crear(tbl_pro nuevo)
        {
            try
            {
                using (var dc = new DataClasses1DataContext())
                {
                    // Validar si el código ya existe
                    if (dc.tbl_pro.Any(x => x.pro_codigo == nuevo.pro_codigo))
                        throw new Exception("El código del producto ya existe.");

                    nuevo.pro_estado = 'A';
                    dc.tbl_pro.InsertOnSubmit(nuevo);
                    dc.SubmitChanges();
                    return true;
                }
            }
            catch (Exception ex) { throw ex; } // Lanzamos el error para que la UI lo muestre en un SweetAlert
        }

        // 3. CARGA MASIVA (El Reseteo Destructivo desde Excel)
        // Se ejecuta dentro de un TransactionScope para evitar datos a medias
        // 3. CARGA MASIVA CON EMPAREJAMIENTO DE IMÁGENES
        public static bool CargaMasivaExcel(List<ProductoExcelDTO> listaDTO, string rutaBaseFisica)
        {
            using (var dc = new DataClasses1DataContext())
            {
                dc.Connection.Open();
                using (var trans = dc.Connection.BeginTransaction())
                {
                    dc.Transaction = trans;
                    try
                    {
                        // PASO 1: Limpiar la casa (Borrar productos, las imágenes caen en cascada)
                        dc.ExecuteCommand("DELETE FROM tbl_pro");
                        dc.ExecuteCommand("DBCC CHECKIDENT ('tbl_pro', RESEED, 0)");

                        // PASO 2: Extraer solo los productos del DTO y guardarlos
                        var listaProductos = listaDTO.Select(dto => dto.Producto).ToList();
                        dc.tbl_pro.InsertAllOnSubmit(listaProductos);
                        dc.SubmitChanges(); // Al hacer esto, SQL Server les asigna el pro_id real a cada uno.

                        // PASO 3: El Emparejamiento de Imágenes
                        List<tbl_img> nuevasImagenes = new List<tbl_img>();

                        foreach (var dto in listaDTO)
                        {
                            if (!string.IsNullOrWhiteSpace(dto.NombresImagenes))
                            {
                                // Separamos los nombres por comas: "laptop1.jpg, laptop2.jpg"
                                string[] nombres = dto.NombresImagenes.Split(new char[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries);
                                bool esPrimera = true;

                                foreach (string nom in nombres)
                                {
                                    string nombreLimpio = nom.Trim();
                                    string rutaFisicaCompleta = System.IO.Path.Combine(rutaBaseFisica, nombreLimpio);

                                    // Si la foto fue subida previamente a la "bodega", la vinculamos
                                    if (System.IO.File.Exists(rutaFisicaCompleta))
                                    {
                                        nuevasImagenes.Add(new tbl_img
                                        {
                                            pro_id = dto.Producto.pro_id, // El ID que SQL acaba de generar
                                            imgpro_path = "~/ImagenesProductos/" + nombreLimpio,
                                            imgpro_principal = esPrimera // La primera de la lista será la principal
                                        });
                                        esPrimera = false;
                                    }
                                }
                            }
                        }

                        // Guardamos todas las relaciones de imágenes de un solo golpe
                        if (nuevasImagenes.Count > 0)
                        {
                            dc.tbl_img.InsertAllOnSubmit(nuevasImagenes);
                            dc.SubmitChanges();
                        }

                        trans.Commit();
                        return true;
                    }
                    catch (Exception ex)
                    {
                        trans.Rollback();
                        throw new Exception("Error en Carga Masiva: " + ex.Message);
                    }
                }
            }
        }

        // 4. GUARDAR RUTA DE IMAGEN (El requerimiento del Path)
        public static bool AgregarImagenPath(int prodId, string rutaRelativa, bool esPrincipal)
        {
            try
            {
                using (var dc = new DataClasses1DataContext())
                {
                    var nuevaImg = new tbl_img
                    {
                        pro_id = prodId,
                        imgpro_path = rutaRelativa,
                        imgpro_principal = esPrincipal
                    };
                    dc.tbl_img.InsertOnSubmit(nuevaImg);
                    dc.SubmitChanges();
                    return true;
                }
            }
            catch { return false; }
        }

        // 5. OBTENER IMAGEN PRINCIPAL (Para mostrar en el Grid)
        public static string ObtenerRutaImagenPrincipal(int prodId)
        {
            try
            {
                using (var dc = new DataClasses1DataContext())
                {
                    var img = dc.tbl_img.FirstOrDefault(x => x.pro_id == prodId && x.imgpro_principal == true);
                    return img != null ? img.imgpro_path : "~/ImagenesProductos/default.jpg";
                }
            }
            catch { return "~/ImagenesProductos/default.jpg"; }
        }


        // =====================================================
        // NUEVOS MÉTODOS PARA EDICIÓN Y FOTOS
        // =====================================================

        // 1. Generador de Código Automático
        public static string GenerarSiguienteCodigo()
        {
            try
            {
                using (var dc = new DataClasses1DataContext())
                {
                    // Buscamos el último producto insertado
                    var ultimo = dc.tbl_pro.OrderByDescending(x => x.pro_id).FirstOrDefault();
                    if (ultimo == null || string.IsNullOrEmpty(ultimo.pro_codigo))
                        return "PROD-001";

                    // Extraemos el número, le sumamos 1 y le volvemos a poner el formato
                    string numeroTexto = ultimo.pro_codigo.Replace("PROD-", "");
                    if (int.TryParse(numeroTexto, out int numero))
                        return $"PROD-{(numero + 1).ToString("D3")}"; // D3 formatea con ceros: 001, 002...

                    return "PROD-001";
                }
            }
            catch { return "PROD-001"; }
        }

        // 2. Obtener un producto para editarlo
        public static tbl_pro ObtenerPorId(int id)
        {
            try
            {
                using (var dc = new DataClasses1DataContext())
                {
                    return dc.tbl_pro.FirstOrDefault(x => x.pro_id == id);
                }
            }
            catch { return null; }
        }

        // 3. Guardar cambios de edición
        public static bool Editar(tbl_pro datos)
        {
            try
            {
                using (var dc = new DataClasses1DataContext())
                {
                    var pro = dc.tbl_pro.FirstOrDefault(x => x.pro_id == datos.pro_id);
                    if (pro != null)
                    {
                        pro.pro_nombre = datos.pro_nombre;
                        pro.pro_descripcion = datos.pro_descripcion;
                        pro.pro_precio = datos.pro_precio;
                        pro.pro_stock = datos.pro_stock;
                        pro.prov_id = datos.prov_id;
                        pro.pro_estado = datos.pro_estado;
                        dc.SubmitChanges();
                        return true;
                    }
                    return false;
                }
            }
            catch { return false; }
        }

        // 4. Listar las imágenes de un producto específico (1 a N)
        public static List<tbl_img> ListarImagenes(int prodId)
        {
            try
            {
                using (var dc = new DataClasses1DataContext())
                {
                    return dc.tbl_img.Where(x => x.pro_id == prodId).ToList();
                }
            }
            catch { return new List<tbl_img>(); }
        }

        // 5. Eliminar imagen de la BD y devolver la ruta para borrarla del disco duro
        public static bool EliminarImagen(int imgId, out string rutaFisicaRelativa)
        {
            rutaFisicaRelativa = "";
            try
            {
                using (var dc = new DataClasses1DataContext())
                {
                    var img = dc.tbl_img.FirstOrDefault(x => x.imgpro_id == imgId);
                    if (img != null)
                    {
                        rutaFisicaRelativa = img.imgpro_path;
                        dc.tbl_img.DeleteOnSubmit(img);
                        dc.SubmitChanges();
                        return true;
                    }
                    return false;
                }
            }
            catch { return false; }
        }

        // Añadir en CN_Producto.cs
        public static bool CambiarEstado(int id, char estado)
        {
            try
            {
                using (var dc = new DataClasses1DataContext())
                {
                    var pro = dc.tbl_pro.FirstOrDefault(x => x.pro_id == id);
                    if (pro != null) { pro.pro_estado = estado; dc.SubmitChanges(); return true; }
                    return false;
                }
            }
            catch { return false; }
        }

        public static bool EliminarFisico(int id)
        {
            try
            {
                using (var dc = new DataClasses1DataContext())
                {
                    var pro = dc.tbl_pro.FirstOrDefault(x => x.pro_id == id);
                    if (pro != null) { dc.tbl_pro.DeleteOnSubmit(pro); dc.SubmitChanges(); return true; }
                    return false;
                }
            }
            catch { return false; }
        }


        // =====================================================
        // CLASE DTO PARA LA CARGA MASIVA
        // =====================================================
        public class ProductoExcelDTO
        {
            public tbl_pro Producto { get; set; }
            public string NombresImagenes { get; set; }
        }

    }
}