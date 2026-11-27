using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data;
using Avalonia;
using Avalonia.Controls;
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

    private int mReturnValue;
    internal string ReturnValue
    {
        get
        {
            return mReturnValue;
        }
    }

    internal int mColNumber;
    
    internal DataSet mDS;

    private void btnSearch_Click(object sender, EventArgs e)
    {
        try
        {
            if ((mDS.Tables[0].Columns[cmbLookIn.SelectedIndex].DataType.ToString()) == "System.String")
            {
                DataView dv = new DataView(mDS.Tables[0]);
                switch (cmbMatch.SelectedIndex)
                {
                    case 0: //Cualquier parte del campo
                        dv.RowFilter = cmbLookIn.Text + " LIKE '%" + txtFindWhat.Text + "%'";
                        break;
                    case 1: //Campo Completo
                        dv.RowFilter = cmbLookIn.Text + "='" + txtFindWhat.Text + "'";
                        break;
                    case 2: //Al inicio del campo
                        dv.RowFilter = cmbLookIn.Text + " LIKE '" + txtFindWhat.Text + "%'";
                        break;
                }
                //Aun no se donde se crea esto...
                dg.DataSource = dv;
            } else if ((mDS.Tables[0].Columns[cmbLookIn.SelectedIndex].DataType.ToString()) == "System.DateTime")
            {
                DataView dv = new DataView(mDS.Tables[0]);
                dv.RowFilter = cmbLookIn.Text + "=#" + txtFindWhat.Text + "#";
                dg.DataSource = dv;
            }
            else
            {
                DataView dv = new DataView(mDS.Tables[0]);
                dv.RowFilter = cmbLookIn.Text + "=#" + txtFindWhat.Text + "#";
                dg.DataSource = dv;
            }
            
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message);
        }
    }

    private void SearchForm_Load(object sender, EventArgs e)
    {
        try
        {
            dg.DataSource = mDS;
            dg.DataMember = "Table";
            // dg.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells;
            dg.Refresh();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.ToString());
        }

        foreach (DataColumn dc in mDS.Tables[0].Columns)
        {
            cmbLookIn.Items.Add(dc.ColumnName);
        }

        DataGridTableStyle ts1 = new DataGridTableStyle();
        ts1.MappingName = "table";
        cmbLookIn.SelectedIndex = 0;
        cmbMatch.SelectedIndex = 0;
    }
}