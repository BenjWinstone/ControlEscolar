using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient; // antes: System.Data.SqlClient (mismas clases, paquete actual)
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace projMenuGeneral.Clases
{
    internal class clsConexion
    {
        private string _sentencia;
        private SqlConnection _conn = new SqlConnection();
        private SqlCommand _cmd;

        public clsConexion()
        {
        }
        public clsConexion(string sentencia)
        {
            _sentencia = sentencia;
        }
        public string Ejecutar()
        { //Guardar, Modificar y Eliminar
            _conn.ConnectionString = Clases.clsGlobal.conexion;
            if (_conn.State != ConnectionState.Open)
            {
                _conn.Close();
                _conn.Open();
            }
            _cmd = new SqlCommand();
            _cmd.Connection = _conn;
            _cmd.CommandText = _sentencia;
            _cmd.ExecuteNonQuery();
            _conn.Close();
            return "Operacion Exitosa";
        }
        public DataSet Consultar()
        { //Consultas
            DataSet datos = new DataSet();
            _conn.ConnectionString = Clases.clsGlobal.conexion;
            if (_conn.State != ConnectionState.Open)
            {
                _conn.Close();
                _conn.Open();
            }

            SqlDataAdapter resp = new SqlDataAdapter(_sentencia, _conn);
            resp.Fill(datos, "Tabla");
            _conn.Close();
            return datos;
        }
        
        internal bool Execute(string SQL, int ColumnNumberToRetrive)
        {
            DataSet ds = new DataSet();
            SqlDataAdapter da = new SqlDataAdapter(SQL, Clases.clsGlobal.conexion);
            da.Fill(ds, "Tabla");
        
            Escolar.SearchForm frmSearchForm = new Escolar.SearchForm();
            frmSearchForm.mColNumber = ColumnNumberToRetrive;
            frmSearchForm.mDS = ds;
            ds = null;
            frmSearchForm.ShowDialog();
            if (frmSearchForm.DialogResult == DialogResult.OK)
            {
                mFieldValue = frmSearchForm.ReturnValue;
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}
