using iText.IO.Font.Constants;
using iText.Kernel.Font;
using iText.Kernel.Geom;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using iText.Layout.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Taller_II_Final
{
    
    public partial class MostrarDetalle : Form
    {
        private int idDeVenta = 0;
        private DataTable detalleData;
        string pdfLocation = "";
        public MostrarDetalle()
        {
            InitializeComponent();
        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void MostrarDetalle_Load(object sender, EventArgs e)
        {
            label1.Text= GestionarVentas.instance.idSeleccionado.ToString();
            idDeVenta= GestionarVentas.instance.idSeleccionado;
            AccesoProceso accesoProceso = new AccesoProceso();
            accesoProceso.Abrir();
            SqlParameter parameter = accesoProceso.CrearParametro("ventaFK", idDeVenta);
            SqlCommand command = accesoProceso.CrearComando("seleccionarDetalleDeVenta", parameter);
            SqlDataAdapter sd = new SqlDataAdapter(command);
            DataTable dt = new DataTable();
            sd.Fill(dt);
            detalleData = dt;
            //dataGridView1.DataSource = detalleData;
            MostrarDataProductos();
            accesoProceso.Cerrar();
            clienteLabel.Text = "Cliente: "+ GestionarVentas.instance.clienteSeleccionado;
            fechaLabel.Text = "Fecha: " + GestionarVentas.instance.fechaSeleccionada;
            totalLabel.Text = "TOTAL: " + GestionarVentas.instance.totalSeleccionado;
            metodoDataLabel.Text = metodoDePago();
        }

        private void MostrarDataProductos()
        {
            string[] row1= new string[2];
           // string[] row1 = { "asd","asdas"};
            //foreach (DataRow dr in detalleData.Rows)
            //{
            //    row1.Append(dr.Field<string>("NombreProducto"));
            //    row1.Append(dr.Field<string>("PrecioVenta").ToString());
            //}
            for (int i = 0; i < detalleData.Rows.Count; i++) {
                DataRow dr = detalleData.Rows[i];
            ListViewItem listViewItem=new ListViewItem(dr["NombreProducto"].ToString());
                //ListViewItem listViewItem2 = new ListViewItem(dr["PrecioVenta"].ToString());
                listViewItem.SubItems.Add(dr["PrecioVenta"].ToString());
            lBDetalle.Items.Add(listViewItem);
                //lBDetalle.Items.Add(listViewItem2);
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void pdfButton_Click(object sender, EventArgs e)
        {
            try
            {
                if (sFDDetalle.ShowDialog() == DialogResult.OK)
                {
                    PdfWriter pdfWriter = new PdfWriter(sFDDetalle.FileName);
                    PdfDocument pdfDocument = new PdfDocument(pdfWriter);
                    Document documento = new Document(pdfDocument, PageSize.LETTER);

                    documento.SetMargins(60, 20, 55, 20);

                    var parrafo = new Paragraph(fechaLabel.Text);
                    documento.Add(parrafo);
                    parrafo = new Paragraph(clienteLabel.Text);
                    documento.Add(parrafo);
                    parrafo = new Paragraph("El pago fué efectuado a través de: " + metodoDataLabel.Text);
                    documento.Add(parrafo);

                    PdfFont fontColumnas = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
                    PdfFont FontContenido = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);

                    string[] columnas = { "Nombre Libro", "Precio" };

                    float[] tamaños = { 4, 4 };

                    Table tabla = new Table(UnitValue.CreatePercentArray(tamaños));
                    tabla.SetWidth(UnitValue.CreatePercentValue(100));

                    foreach (string columna in columnas)
                    {
                        tabla.AddHeaderCell(new Cell().Add(new Paragraph(columna).SetFont(fontColumnas)));
                    }

                    foreach (DataRow row in detalleData.Rows)
                    {
                        tabla.AddCell(new Cell().Add(new Paragraph(row["NombreProducto"].ToString()).SetFont(FontContenido)));
                        tabla.AddCell(new Cell().Add(new Paragraph(row["PrecioVenta"].ToString()).SetFont(FontContenido)));
                    }

                    documento.Add(tabla);

                    parrafo = new Paragraph(totalLabel.Text);
                    documento.Add(parrafo);

                    MessageBox.Show("La Factura ha sido guardada como PDF.");

                    documento.Close();
                }
            }
            catch (Exception ex)
            {

             MessageBox.Show("Hubo un error al cargar el PDF. Intente con otro nombre.");
            }
            //try
            //{
            //    if (sFDDetalle.ShowDialog() == DialogResult.OK)
            //    {
            //        PdfWriter pdfWriter = new PdfWriter(sFDDetalle.FileName);
            //        PdfDocument pdfDocument = new PdfDocument(pdfWriter);
            //        Document documento = new Document(pdfDocument, PageSize.LETTER);

            //        documento.SetMargins(60, 20, 55, 20);

            //        var parrafo = new Paragraph("Venta realizada en la fecha: "+ fechaLabel.Text);
            //        documento.Add(parrafo);
            //        parrafo = new Paragraph("Cliente: " + clienteLabel.Text);
            //        documento.Add(parrafo);
                    

            //        PdfFont fontColumnas = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
            //        PdfFont FontContenido = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);

            //        string[] columnas = { "Nombre Libro", "Precio" };

            //        float[] tamaños = { 4, 4 };

            //        Table tabla = new Table(UnitValue.CreatePercentArray(tamaños));
            //        tabla.SetWidth(UnitValue.CreatePercentValue(100));

            //        foreach (string columna in columnas)
            //        {
            //            tabla.AddHeaderCell(new Cell().Add(new Paragraph(columna).SetFont(fontColumnas)));
            //        }
            //        documento.Add(tabla);
            //        documento.Close();
            //    }
            //    else
            //    {
            //        return;
            //    }
            //}
            //catch (Exception ex)
            //{

            //    MessageBox.Show(ex.Message);
            //}
            


        }

        private string metodoDePago()
        {
            string descripcion = "";
            int metodoDePagoFK = GestionarVentas.instance.metodoDePagoSeleccionado;
            AccesoProceso accesoProceso = new AccesoProceso();
            accesoProceso.Abrir();
            SqlParameter parametro=accesoProceso.CrearParametro("@metodoDePagoID", metodoDePagoFK);
            SqlDataReader lector= accesoProceso.Leer("obtenerMetodoDePago", parametro);
            while (lector.Read()) {

                descripcion = lector["Descripcion"].ToString();
            }

            return descripcion;
        }
    }
}
