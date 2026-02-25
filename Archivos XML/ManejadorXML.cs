using System;
using System.Linq;
using System.Windows.Forms;
using System.Xml.Linq; // LIBRERÍA CLAVE PARA XML

namespace Archivos_XML
{
    public class ManejadorXML
    {

        public void ExportarGridAXML(DataGridView grid)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Archivo XML|*.xml";
            sfd.Title = "Guardar exportación XML";
            sfd.FileName = "MiReporte.xml";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                XElement raiz = new XElement("Registros");

                foreach (DataGridViewRow fila in grid.Rows)
                {
                    if (!fila.IsNewRow)
                    {
                        XElement nodoFila = new XElement("Registro");

                        for (int i = 0; i < grid.Columns.Count; i++)
                        {
                            string nombreColumna = grid.Columns[i].HeaderText.Replace(" ", "");
                            string valorCelda = fila.Cells[i].Value?.ToString() ?? "";
                            nodoFila.Add(new XElement(nombreColumna, valorCelda));
                        }
                        raiz.Add(nodoFila); 
                    }
                }
                XDocument documento = new XDocument(new XDeclaration("1.0", "utf-8", "yes"), raiz);
                documento.Save(sfd.FileName);

                MessageBox.Show("¡Archivo XML generado con éxito!", "Éxito");
            }
        }
        public void ImportarXMLAGrid(DataGridView grid)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Archivo XML|*.xml";
            ofd.Title = "Abrir archivo XML";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                grid.Rows.Clear();
                grid.Columns.Clear();
                XDocument documento = XDocument.Load(ofd.FileName);
                XElement primerRegistro = documento.Root.Elements("Registro").FirstOrDefault();
                if (primerRegistro != null)
                {
                    foreach (XElement elemento in primerRegistro.Elements())
                    {
                        grid.Columns.Add(elemento.Name.LocalName, elemento.Name.LocalName);
                    }
                }
                foreach (XElement nodoFila in documento.Root.Elements("Registro"))
                {
                    string[] datosFila = new string[grid.Columns.Count];
                    int i = 0;

                    foreach (XElement elemento in nodoFila.Elements())
                    {
                        if (i < grid.Columns.Count)
                        {
                            datosFila[i] = elemento.Value;
                            i++;
                        }
                    }
                    grid.Rows.Add(datosFila);
                }
                MessageBox.Show("¡Datos del XML cargados al Grid!", "Éxito");
            }
        }
    }
}