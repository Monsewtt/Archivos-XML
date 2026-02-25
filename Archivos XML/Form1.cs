using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Archivos_XML
{
    public partial class Form1 : Form
    {
        ManejadorXML logicXML = new ManejadorXML();
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnCargarPrueba_Click(object sender, EventArgs e)
        {
            List<Registro> datosPrueba = new List<Registro>
            {
                new Registro { ID = "1", Nombre = "Laptop HP Victus", Categoria = "Computo", Precio = "15000" },
                new Registro { ID = "2", Nombre = "Memoria RAM 16GB", Categoria = "Componentes", Precio = "1200" }
            };
            dgvDatos.DataSource = datosPrueba;
        }

        private void btnExportarCSV_Click(object sender, EventArgs e)
        {
            logicXML.ExportarGridAXML(dgvDatos);
        }

        private void btnImportarCSV_Click(object sender, EventArgs e)
        {
            dgvDatos.DataSource = null;
            logicXML.ImportarXMLAGrid(dgvDatos);
        }
    }
}
