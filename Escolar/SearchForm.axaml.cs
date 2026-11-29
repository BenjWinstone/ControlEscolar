using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using projMenuGeneral.Clases;
using Tmds.DBus.Protocol;

namespace projMenuGeneral.Escolar;

public partial class SearchForm : Window
{
    public SearchForm()
    {
        InitializeComponent();
    }

    private string mReturnValue;
    internal string ReturnValue
    {
        get
        {
            return mReturnValue;
        }
    }

    internal int mColNumber;
    
    internal DataSet mDS;

    // NUEVO (Nº 6): antes era clsConexion.Execute. Se usa desde cualquier formulario asi:
    //      string matricula = await SearchForm.Seleccionar("SELECT iMatricula, vNombre FROM tblAlumnos", 0, this);
    //      if (matricula != null)
    //          txtMatricula.Text = matricula;
    // Devuelve el dato elegido, o null si el usuario cancelo (un async no puede usar "out", por eso no es bool + variable)
    internal static async Task<string> Seleccionar(string sql, int columna, Window owner)
    {
        DataSet ds = new Clases.clsConexion(sql).Consultar();
        SearchForm frm = new SearchForm();
        frm.mColNumber = columna;
        frm.mDS = ds;
        bool aceptado = await frm.ShowDialog<bool>(owner);
        if (aceptado)
            return frm.ReturnValue;
        return null;
    }

    // NUEVO (Nº 4): convierte cualquier celda (texto, numero, fecha, null) a texto para comparar
    private static string TextoDe(object valor)
    {
        if (valor == null || valor == DBNull.Value)
            return "";
        if (valor is DateTime)
            return ((DateTime)valor).ToString("dd/MM/yyyy");
        return valor.ToString();
    }

    // NUEVO (Nº 4): reemplaza los 3 casos del switch del RowFilter
    private static bool Coincide(string campo, string buscado, int modo)
    {
        switch (modo)
        {
            case 1: //Campo Completo
                return campo.Equals(buscado, StringComparison.OrdinalIgnoreCase);
            case 2: //Al inicio del campo
                return campo.StartsWith(buscado, StringComparison.OrdinalIgnoreCase);
            default: //Cualquier parte del campo
                return campo.IndexOf(buscado, StringComparison.OrdinalIgnoreCase) >= 0;
        }
    }

    // CAMBIO (Nº 4): antes se armaba un RowFilter con texto (fallaba con ', * y %, y usaba #...# para numeros).
    // Ahora se recorre la tabla y se comparan los textos directamente: no hay ninguna cadena de filtro que pueda romperse.
    // Usa SelectedIndex de los combos en lugar de cmbLookIn.Text (que no es confiable en Avalonia).
    private void Filtrar()
    {
        int col = cmbLookIn.SelectedIndex;
        int modo = cmbMatch.SelectedIndex;
        string texto = txtFindWhat.Text == null ? "" : txtFindWhat.Text.Trim();

        List<DataRowView> filas = new List<DataRowView>();
        foreach (DataRowView fila in mDS.Tables[0].DefaultView)
        {
            if (texto == "" || Coincide(TextoDe(fila[col]), texto, modo))
                filas.Add(fila);
        }
        dg.ItemsSource = filas;
    }

    // CAMBIO (Nº 1 y 5): RoutedEventArgs en lugar de EventArgs, y async para poder usar await
    private async void btnSearch_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            Filtrar();
        }
        catch (Exception ex)
        {
            await MessageBox.Show(ex.Message);   // CAMBIO (Nº 5): antes MessageBox.Show(ex.Message);
        }
    }

    // NUEVO (Nº 1): borra el texto y vuelve a mostrar todas las filas
    private void btnClearSearch_Click(object sender, RoutedEventArgs e)
    {
        txtFindWhat.Text = "";
        Filtrar();
        txtFindWhat.Focus();
    }

    // NUEVO (Nº 2): en WinForms era "this.DialogResult = DialogResult.OK;"
    private async void btnOK_Click(object sender, RoutedEventArgs e)
    {
        DataRowView fila = dg.SelectedItem as DataRowView;   // en DataGridView: dg.CurrentRow
        if (fila == null)
        {
            await MessageBox.Show("Seleccione un registro");
            return;
        }
        mReturnValue = TextoDe(fila[mColNumber]);
        Close(true);
    }

    // NUEVO (Nº 1): en WinForms era "this.DialogResult = DialogResult.Cancel;"
    private void btnCancel_Click(object sender, RoutedEventArgs e)
    {
        Close(false);
    }

    private async void SearchForm_Load(object sender, EventArgs e)   // CAMBIO (Nº 5): async por el await del catch
    {
        try
        {
            // DataGridView creaba las columnas solo; el DataGrid de Avalonia no, asi que se crean aqui
            dg.Columns.Clear();
            foreach (DataColumn col in mDS.Tables[0].Columns)
            {
                DataGridTextColumn columna = new DataGridTextColumn();
                columna.Header = col.ColumnName;
                columna.Binding = new Binding("[" + col.ColumnName + "]");
                dg.Columns.Add(columna);
            }
            dg.ItemsSource = mDS.Tables[0].DefaultView;
        }
        catch (Exception ex)
        {
            await MessageBox.Show(ex.ToString());   // CAMBIO (Nº 5)
        }

        foreach (DataColumn dc in mDS.Tables[0].Columns)
        {
            cmbLookIn.Items.Add(dc.ColumnName);
        }

        cmbLookIn.SelectedIndex = 0;
        cmbMatch.SelectedIndex = 0;
    }
}