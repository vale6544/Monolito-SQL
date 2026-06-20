using System;
using System.Collections.Generic;
using System.Linq;
using Capa_Datos;

namespace Capa_Negocio
{
    public class CN_Proveedor
    {
        // 1. LISTAR TODOS (Solo los activos para catálogos limpios)
        public static List<tbl_prov> ListarActivos()
        {
            try
            {
                using (var dc = new DataClasses1DataContext())
                {
                    return dc.tbl_prov.Where(x => x.prov_estado == 'A').OrderBy(x => x.prov_nombre).ToList();
                }
            }
            catch { return new List<tbl_prov>(); }
        }

        // 2. LISTAR POR FILTRO (Para el buscador del GridView de Proveedores)
        public static List<tbl_prov> ListarPorFiltro(string filtro)
        {
            try
            {
                using (var dc = new DataClasses1DataContext())
                {
                    return dc.tbl_prov
                        .Where(x => (x.prov_nombre.Contains(filtro) || x.prov_contacto.Contains(filtro))
                                    && x.prov_estado == 'A')
                        .OrderBy(x => x.prov_nombre).ToList();
                }
            }
            catch { return new List<tbl_prov>(); }
        }

        // 3. OBTENER POR ID
        public static tbl_prov ObtenerPorId(int id)
        {
            try
            {
                using (var dc = new DataClasses1DataContext())
                {
                    return dc.tbl_prov.FirstOrDefault(x => x.prov_id == id);
                }
            }
            catch { return null; }
        }

        // 4. CREAR NUEVO
        public static bool Crear(tbl_prov nuevo)
        {
            try
            {
                using (var dc = new DataClasses1DataContext())
                {
                    nuevo.prov_estado = 'A'; // Siempre nace activo
                    dc.tbl_prov.InsertOnSubmit(nuevo);
                    dc.SubmitChanges();
                    return true;
                }
            }
            catch { return false; }
        }

        // 5. ACTUALIZAR
        public static bool Editar(tbl_prov datos)
        {
            try
            {
                using (var dc = new DataClasses1DataContext())
                {
                    var prov = dc.tbl_prov.FirstOrDefault(x => x.prov_id == datos.prov_id);
                    if (prov != null)
                    {
                        prov.prov_nombre = datos.prov_nombre;
                        prov.prov_contacto = datos.prov_contacto;
                        prov.prov_estado = datos.prov_estado;
                        dc.SubmitChanges();
                        return true;
                    }
                    return false;
                }
            }
            catch { return false; }
        }

        // 6. ELIMINAR (Borrado Lógico)
        // No lo borramos físicamente para que los productos no se queden huérfanos sin necesidad.
        public static bool EliminarLogico(int id)
        {
            try
            {
                using (var dc = new DataClasses1DataContext())
                {
                    var prov = dc.tbl_prov.FirstOrDefault(x => x.prov_id == id);
                    if (prov != null)
                    {
                        prov.prov_estado = 'I'; // I de Inactivo
                        dc.SubmitChanges();
                        return true;
                    }
                    return false;
                }
            }
            catch { return false; }
        }



        // 1. Buscador con Filtros (Similar al de Productos)
        public static List<tbl_prov> BuscarProveedores(string filtro, char estado)
        {
            try
            {
                using (var dc = new DataClasses1DataContext())
                {
                    var query = dc.tbl_prov.AsQueryable();

                    if (!string.IsNullOrWhiteSpace(filtro))
                        query = query.Where(x => x.prov_nombre.Contains(filtro) || x.prov_contacto.Contains(filtro));

                    if (estado != 'T')
                        query = query.Where(x => x.prov_estado == estado);

                    return query.OrderBy(x => x.prov_nombre).ToList();
                }
            }
            catch { return new List<tbl_prov>(); }
        }

        // 2. Borrado Lógico (Cambiar Estado)
        public static bool CambiarEstado(int id, char estado)
        {
            try
            {
                using (var dc = new DataClasses1DataContext())
                {
                    var prov = dc.tbl_prov.FirstOrDefault(x => x.prov_id == id);
                    if (prov != null) { prov.prov_estado = estado; dc.SubmitChanges(); return true; }
                    return false;
                }
            }
            catch { return false; }
        }

        // 3. Borrado Físico (Eliminar de la BD)
        public static bool EliminarFisico(int id)
        {
            try
            {
                using (var dc = new DataClasses1DataContext())
                {
                    // 1. DESVINCULACIÓN: Buscamos todos los productos de este proveedor
                    var productosAsociados = dc.tbl_pro.Where(p => p.prov_id == id).ToList();

                    // A cada producto le quitamos el proveedor (lo volvevers null)
                    foreach (var p in productosAsociados)
                    {
                        p.prov_id = null;
                    }

                    // Guardamos los productos huérfanos primero
                    dc.SubmitChanges();

                    // 2. ELIMINACIÓN: Ahora sí, destruimos al proveedor de la base
                    var prov = dc.tbl_prov.FirstOrDefault(x => x.prov_id == id);
                    if (prov != null)
                    {
                        dc.tbl_prov.DeleteOnSubmit(prov);
                        dc.SubmitChanges();
                        return true;
                    }
                    return false;
                }
            }
            catch
            {
                return false;
            }
        }


    }
}
