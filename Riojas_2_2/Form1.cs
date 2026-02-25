using System;
using System.Data;
using System.Windows.Forms;

namespace Riojas_2_2
{
	public partial class Form1 : Form
	{
		// DataTable para manejar la información en memoria
		private DataTable dataTable;

		public Form1()
		{
			InitializeComponent();

			// Es importante darle un nombre a la tabla para que el XML sepa cómo agrupar los datos
			dataTable = new DataTable("Registro");

			btnCargar.Click += BtnCargar_Click;
			btnGuardar.Click += BtnGuardar_Click;
		}

		private void BtnCargar_Click(object sender, EventArgs e)
		{
			using (OpenFileDialog openFileDialog = new OpenFileDialog())
			{
				openFileDialog.Filter = "Archivos XML (*.xml)|*.xml|Todos los archivos (*.*)|*.*";
				openFileDialog.Title = "Seleccionar archivo XML";

				if (openFileDialog.ShowDialog() == DialogResult.OK)
				{
					CargarXML(openFileDialog.FileName);
				}
			}
		}

		private void BtnGuardar_Click(object sender, EventArgs e)
		{
			if (dataTable.Columns.Count == 0 || dataTable.Rows.Count == 0)
			{
				MessageBox.Show("No hay datos para guardar.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			using (SaveFileDialog saveFileDialog = new SaveFileDialog())
			{
				saveFileDialog.Filter = "Archivos XML (*.xml)|*.xml";
				saveFileDialog.Title = "Guardar archivo XML";

				if (saveFileDialog.ShowDialog() == DialogResult.OK)
				{
					GuardarXML(saveFileDialog.FileName);
				}
			}
		}

		private void CargarXML(string rutaArchivo)
		{
			try
			{
				// Limpiamos datos y columnas anteriores
				dataTable.Clear();
				dataTable.Columns.Clear();

				// ¡La magia de .NET! Lee el esquema (columnas) y los datos automáticamente
				dataTable.ReadXml(rutaArchivo);

				// Enlazamos a la tabla visual
				dataGridView1.DataSource = dataTable;

				MessageBox.Show("Archivo XML cargado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Error al leer el XML. Asegúrate de que el formato sea correcto.\nDetalle: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void GuardarXML(string rutaArchivo)
		{
			try
			{
				// Guarda la estructura (columnas) y los datos en el archivo XML
				dataTable.WriteXml(rutaArchivo, XmlWriteMode.WriteSchema);

				MessageBox.Show("Archivo XML guardado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Ocurrió un error al guardar el XML: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}
	}
}