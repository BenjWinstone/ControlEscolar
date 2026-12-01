using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Interactivity;
using projMenuGeneral.Clases;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace projMenuGeneral.Escolar
{
    public partial class frmAsignaciones : Window
    {
        public frmAsignaciones()
        {
            InitializeComponent();
            LlenarComboEstado();
            CrearColumnasLista();   // CAMBIO: las columnas no necesitan la base de datos
            if (!Design.IsDesignMode)   // la vista previa de Rider no debe conectarse a la base de datos
            {
                CargarMaestros();
                CargarMaterias();
                CargarLista();   // CAMBIO
            }
        }

        // ---------- Maestros ----------
        private void CargarMaestros()
        {
            DataSet ds = new DataSet();
            Clases.clsMaestros s = new Clases.clsMaestros();
            Clases.clsConexion cn = new Clases.clsConexion(s.ConsultaGeneral());
            ds = cn.Consultar();
            LlenarComboMaestros(ds.Tables[0]);
        }
        private List<clsOpcion> _maestros = new List<clsOpcion>();
        private void LlenarComboMaestros(DataTable dt)
        {
            _maestros = new List<clsOpcion>();
            foreach (DataRow fila in dt.Rows)
                _maestros.Add(new clsOpcion(Convert.ToInt32(fila["iNumeroEmpleado"]), fila["vNombre"].ToString()));
            comboMaestros.ItemsSource = _maestros;
        }
        private int ValorMaestro()
        {
            return ((clsOpcion)comboMaestros.SelectedItem).Valor;
        }
        private void SeleccionarMaestro(int numeroEmpleado)
        {
            comboMaestros.SelectedItem = _maestros.FirstOrDefault(o => o.Valor == numeroEmpleado);
        }

        // ---------- Materias ----------
        private void CargarMaterias()
        {
            DataSet ds = new DataSet();
            Clases.clsMaterias s = new Clases.clsMaterias();
            Clases.clsConexion cn = new Clases.clsConexion(s.ConsultaGeneral());
            ds = cn.Consultar();
            LlenarComboMaterias(ds.Tables[0]);
        }
        private List<clsOpcion> _materias = new List<clsOpcion>();
        private void LlenarComboMaterias(DataTable dt)
        {
            _materias = new List<clsOpcion>();
            foreach (DataRow fila in dt.Rows)
                _materias.Add(new clsOpcion(Convert.ToInt32(fila["iIdMateria"]), fila["vMateria"].ToString()));
            comboMaterias.ItemsSource = _materias;
        }
        private int ValorMateria()
        {
            return ((clsOpcion)comboMaterias.SelectedItem).Valor;
        }
        private void SeleccionarMateria(int idMateria)
        {
            comboMaterias.SelectedItem = _materias.FirstOrDefault(o => o.Valor == idMateria);
        }

        // ---------- Estado (1 = Vigente, 0 = Terminada) ----------
        private List<clsOpcion> _estados = new List<clsOpcion>();
        private void LlenarComboEstado()
        {
            _estados = new List<clsOpcion>();
            _estados.Add(new clsOpcion(1, "Vigente"));
            _estados.Add(new clsOpcion(0, "Terminada"));
            comboEstado.ItemsSource = _estados;
        }
        private bool ValorEstado()
        {
            return ((clsOpcion)comboEstado.SelectedItem).Valor == 1;
        }
        private void SeleccionarEstado(bool vigente)
        {
            comboEstado.SelectedItem = _estados.FirstOrDefault(o => o.Valor == (vigente ? 1 : 0));
        }
        
        // ---------- Lista de asignaciones ----------
// CAMBIO: cada fila ahora es un string[] y las columnas se enlazan por POSICION ([0], [1]...),
// que coincide con el orden de las columnas de clsAsignaciones.ConsultaLista():
// 0 iClave, 1 vMaestro, 2 vMateria, 3 vGrupo, 4 vSalon, 5 vInicio, 6 vFin, 7 vEstado
private void CrearColumnasLista()
{
    AgregarColumna("Clave", 0, new DataGridLength(70));
    AgregarColumna("Maestro", 1, new DataGridLength(2, DataGridLengthUnitType.Star));
    AgregarColumna("Materia", 2, new DataGridLength(2, DataGridLengthUnitType.Star));
    AgregarColumna("Grupo", 3, new DataGridLength(1, DataGridLengthUnitType.Star));
    AgregarColumna("Salon", 4, new DataGridLength(1, DataGridLengthUnitType.Star));
    AgregarColumna("Inicio", 5, new DataGridLength(1.3, DataGridLengthUnitType.Star));
    AgregarColumna("Fin", 6, new DataGridLength(1.3, DataGridLengthUnitType.Star));
    AgregarColumna("Estado", 7, new DataGridLength(1.2, DataGridLengthUnitType.Star));
}
private void AgregarColumna(string encabezado, int posicion, DataGridLength ancho)
{
    DataGridTextColumn col = new DataGridTextColumn();
    col.Header = encabezado;
    col.Binding = new Binding("[" + posicion + "]");
    col.Width = ancho;
    dgAsignaciones.Columns.Add(col);
}
private void CargarLista()
{
    DataSet ds = new DataSet();
    Clases.clsAsignaciones s = new Clases.clsAsignaciones();
    Clases.clsConexion cn = new Clases.clsConexion(s.ConsultaLista());
    ds = cn.Consultar();

    // CAMBIO: antes ds.Tables[0].DefaultView.Cast<DataRowView>().ToList()
    List<string[]> filas = new List<string[]>();
    foreach (DataRow fila in ds.Tables[0].Rows)
    {
        string[] celdas = new string[ds.Tables[0].Columns.Count];
        for (int i = 0; i < celdas.Length; i++)
            celdas[i] = Convert.ToString(fila[i]);
        filas.Add(celdas);
    }
    dgAsignaciones.ItemsSource = filas;
}
// Al elegir una fila: se pone su clave en txtClave y se busca igual que con el boton Buscar.
// Cuando CargarLista cambia el ItemsSource la seleccion se limpia: ahi SelectedItem es null y no se hace nada
private async void dgAsignaciones_SelectionChanged(object sender, SelectionChangedEventArgs e)
{
    string[] fila = dgAsignaciones.SelectedItem as string[];   // CAMBIO: antes as DataRowView
    if (fila == null)
        return;
    txtClave.Text = fila[0];                                   // CAMBIO: antes fila["iClave"]
    await Buscar();
}

        // ---------- Fecha de fin opcional (NUEVO) ----------
        // Sin la casilla marcada no hay fecha de fin (null = NULL en la base)
        private DateTime? FechaFin()
        {
            if (chkFechaFin.IsChecked == true)
                return dateFin.SelectedDate;
            return null;
        }
        // Para los mensajes de confirmacion: acepta un DateTime, un DateTime? o el valor de una fila (que puede ser DBNull)
        private string TextoFecha(object valor)
        {
            if (valor == null || valor == DBNull.Value)
                return "Sin fecha";
            return Convert.ToDateTime(valor).ToString("dd/MM/yyyy");
        }

        // ---------- Validaciones ----------
        private async Task<bool> ObtenerEntero(TextBox campo, string descripcion)
        {
            if (!int.TryParse(campo.Text, out int valor) || valor <= 0)
            {
                await MessageBox.Show(descripcion + " debe de ser un numero entero positivo");
                campo.Focus();
                return false;
            }
            return true;
        }
        private async Task<bool> CampoVacio(TextBox campo, string descripcion)
        {
            if (string.IsNullOrWhiteSpace(campo.Text))
            {
                await MessageBox.Show("Escriba " + descripcion);
                campo.Focus();
                return true;
            }
            return false;
        }
        private async Task<bool> ValidarAsignacion()
        {
            if (comboMaestros.SelectedItem == null)
            {
                await MessageBox.Show("Seleccione un maestro");
                comboMaestros.Focus();
                return false;
            }
            if (comboMaterias.SelectedItem == null)
            {
                await MessageBox.Show("Seleccione una materia");
                comboMaterias.Focus();
                return false;
            }
            if (await CampoVacio(txtGrupo, "el grupo")) return false;
            if (await CampoVacio(txtSalon, "el salon")) return false;
            if (dateInicio.SelectedDate == null)
            {
                await MessageBox.Show("Seleccione la fecha de inicio");
                dateInicio.Focus();
                return false;
            }
            // CAMBIO: la fecha de fin solo es obligatoria si la casilla "Tiene fecha de fin" esta marcada
            if (chkFechaFin.IsChecked == true)
            {
                if (dateFin.SelectedDate == null)
                {
                    await MessageBox.Show("Seleccione la fecha de fin (o desmarque la casilla)");
                    dateFin.Focus();
                    return false;
                }
                if (dateFin.SelectedDate.Value < dateInicio.SelectedDate.Value)
                {
                    await MessageBox.Show("La fecha de fin no puede ser anterior a la fecha de inicio");
                    dateFin.Focus();
                    return false;
                }
            }
            if (comboEstado.SelectedItem == null)
            {
                await MessageBox.Show("Seleccione el estado de la asignacion");
                comboEstado.Focus();
                return false;
            }
            return true;
        }

        // ---------- Buscar / Guardar / Eliminar / Cambiar estado ----------
        Clases.clsConexion c;
        private async Task Buscar()
        {
            if (!await ObtenerEntero(txtClave, "La clave"))
                return;

            DataSet ds = new DataSet();
            clsAsignaciones asignacion = new clsAsignaciones(int.Parse(txtClave.Text));
            c = new Clases.clsConexion(asignacion.Buscar());
            ds = c.Consultar();
            if (ds.Tables["Tabla"].Rows.Count > 0)
            {
                DataRow row = ds.Tables["Tabla"].Rows[0];
                SeleccionarMaestro(Convert.ToInt32(row["iNumeroEmpleado"]));
                SeleccionarMateria(Convert.ToInt32(row["iIdMateria"]));
                txtGrupo.Text = row["vGrupo"].ToString();
                txtSalon.Text = row["vSalon"].ToString();
                dateInicio.SelectedDate = Convert.ToDateTime(row["dFechaInicio"]);
                // CAMBIO: antes Convert.ToDateTime(row["dFechaFin"]), que falla si la fecha es NULL
                if (row["dFechaFin"] == DBNull.Value)
                {
                    chkFechaFin.IsChecked = false;
                    dateFin.SelectedDate = null;
                }
                else
                {
                    chkFechaFin.IsChecked = true;
                    dateFin.SelectedDate = Convert.ToDateTime(row["dFechaFin"]);
                }
                SeleccionarEstado(Convert.ToBoolean(row["bVigente"]));
            }
            else
            {
                await MessageBox.Show("No existe esa asignacion");
                txtGrupo.Text = "";
                txtSalon.Text = "";
            }
        }

        private async Task Guardar()
        {
            if (!await ObtenerEntero(txtClave, "La clave") || !await ValidarAsignacion())
                return;

            DataSet ds = new DataSet();
            clsAsignaciones asignacion = new clsAsignaciones(int.Parse(txtClave.Text));
            c = new Clases.clsConexion(asignacion.Buscar());
            ds = c.Consultar();
            if (ds.Tables["Tabla"].Rows.Count > 0)
            {
                DataRow row = ds.Tables["Tabla"].Rows[0];
                string mensaje = "¿Seguro que quiere actualizar el siguiente registro?" + Environment.NewLine + Environment.NewLine +
                                 "Clave: " + row["iIdAsignacion"] + Environment.NewLine +
                                 "Maestro: " + row["vMaestro"] + "  ->  " + comboMaestros.SelectedItem + Environment.NewLine +
                                 "Materia: " + row["vMateria"] + "  ->  " + comboMaterias.SelectedItem + Environment.NewLine +
                                 "Grupo: " + row["vGrupo"] + "  ->  " + txtGrupo.Text.Trim() + Environment.NewLine +
                                 "Salon: " + row["vSalon"] + "  ->  " + txtSalon.Text.Trim() + Environment.NewLine +
                                 "Inicio: " + Convert.ToDateTime(row["dFechaInicio"]).ToString("dd/MM/yyyy") + "  ->  " + dateInicio.SelectedDate.Value.ToString("dd/MM/yyyy") + Environment.NewLine +
                                 "Fin: " + TextoFecha(row["dFechaFin"]) + "  ->  " + TextoFecha(FechaFin()) + Environment.NewLine +   // CAMBIO
                                 "Estado: " + (Convert.ToBoolean(row["bVigente"]) ? "Vigente" : "Terminada") + "  ->  " + comboEstado.SelectedItem;
                DialogResult resultado = await MessageBox.Show(mensaje, "Confirmar modificacion", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
                if (resultado == DialogResult.OK)
                {
                    asignacion = new clsAsignaciones(int.Parse(txtClave.Text), ValorMaestro(), ValorMateria(), txtGrupo.Text.Trim(), txtSalon.Text.Trim(), dateInicio.SelectedDate.Value, FechaFin(), ValorEstado());
                    c = new Clases.clsConexion(asignacion.Modificar());
                    c.Ejecutar();
                    await MessageBox.Show("Registro Existente Modificado");
                    CargarLista();   // CAMBIO
                }
            }
            else
            {
                asignacion = new clsAsignaciones(int.Parse(txtClave.Text), ValorMaestro(), ValorMateria(), txtGrupo.Text.Trim(), txtSalon.Text.Trim(), dateInicio.SelectedDate.Value, FechaFin(), ValorEstado());
                c = new Clases.clsConexion(asignacion.Guardar());
                c.Ejecutar();
                await MessageBox.Show("Registro Realizado con exito");
                CargarLista();   // CAMBIO
            }
        }

        private async Task Eliminar()
        {
            if (!await ObtenerEntero(txtClave, "La clave"))
                return;

            DataSet ds = new DataSet();
            clsAsignaciones asignacion = new clsAsignaciones(int.Parse(txtClave.Text));
            c = new Clases.clsConexion(asignacion.Buscar());
            ds = c.Consultar();
            if (ds.Tables["Tabla"].Rows.Count > 0)
            {
                DataRow row = ds.Tables["Tabla"].Rows[0];
                string mensaje = "¿Seguro que quiere eliminar el siguiente registro?" + Environment.NewLine + Environment.NewLine +
                    "Clave: " + row["iIdAsignacion"] + Environment.NewLine +
                    "Maestro: " + row["vMaestro"] + Environment.NewLine +
                    "Materia: " + row["vMateria"] + Environment.NewLine +
                    "Grupo: " + row["vGrupo"];
                DialogResult resultado = await MessageBox.Show(mensaje, "Confirmar eliminacion", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);

                if (resultado == DialogResult.OK)
                {
                    c = new Clases.clsConexion(asignacion.Eliminar());
                    c.Ejecutar();
                    await MessageBox.Show("Registro Eliminado");
                    CargarLista();   // CAMBIO
                }
            }
            else
            {
                await MessageBox.Show("No existe esa asignacion");
            }
        }

        // NUEVO: alterna el estado (Vigente <-> Terminada) de la asignacion que indica txtClave.
        // Solo cambia bVigente en la base de datos; no guarda los demas campos que tengas editados en pantalla
        private async Task CambiarEstado()
        {
            if (!await ObtenerEntero(txtClave, "La clave"))
                return;

            DataSet ds = new DataSet();
            clsAsignaciones asignacion = new clsAsignaciones(int.Parse(txtClave.Text));
            c = new Clases.clsConexion(asignacion.Buscar());
            ds = c.Consultar();
            if (ds.Tables["Tabla"].Rows.Count > 0)
            {
                DataRow row = ds.Tables["Tabla"].Rows[0];
                bool vigente = Convert.ToBoolean(row["bVigente"]);
                string mensaje = "¿Seguro que quiere cambiar el estado de la siguiente asignacion?" + Environment.NewLine + Environment.NewLine +
                    "Clave: " + row["iIdAsignacion"] + Environment.NewLine +
                    "Maestro: " + row["vMaestro"] + Environment.NewLine +
                    "Materia: " + row["vMateria"] + Environment.NewLine +
                    "Grupo: " + row["vGrupo"] + Environment.NewLine +
                    "Estado: " + (vigente ? "Vigente" : "Terminada") + "  ->  " + (vigente ? "Terminada" : "Vigente");
                DialogResult resultado = await MessageBox.Show(mensaje, "Confirmar cambio de estado", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);

                if (resultado == DialogResult.OK)
                {
                    c = new Clases.clsConexion(asignacion.CambiarEstado(!vigente));
                    c.Ejecutar();
                    SeleccionarEstado(!vigente);
                    await MessageBox.Show("Estado modificado");
                    CargarLista();
                }
            }
            else
            {
                await MessageBox.Show("No existe esa asignacion");
            }
        }

        private async void msRegistrar_Click(object sender, RoutedEventArgs e)
        {
            await Guardar();
        }
        private async void tsRegistrar_Click(object sender, RoutedEventArgs e)
        {
            await Guardar();
        }

        private async void msBuscar_Click(object sender, RoutedEventArgs e)
        {
            await Buscar();
        }
        private async void tsBuscar_Click(object sender, RoutedEventArgs e)
        {
            await Buscar();
        }

        private async void msEliminar_Click(object sender, RoutedEventArgs e)
        {
            await Eliminar();
        }
        private async void tsEliminar_Click(object sender, RoutedEventArgs e)
        {
            await Eliminar();
        }

        private async void msCambiarEstado_Click(object sender, RoutedEventArgs e)
        {
            await CambiarEstado();
        }
        private async void tsCambiarEstado_Click(object sender, RoutedEventArgs e)
        {
            await CambiarEstado();
        }

        private void msSalir_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}