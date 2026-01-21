using System;
using System.ComponentModel;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using ModuloAdicional.My;
using MySql.Data.MySqlClient;

namespace ModuloAdicional
{
	// Token: 0x02000026 RID: 38
	[DesignerGenerated]
	public partial class main : Form
	{
		// Token: 0x0600112E RID: 4398 RVA: 0x0010CEC4 File Offset: 0x0010B0C4
		public main()
		{
			base.Load += this.main_Load;
			base.FormClosing += this.main_FormClosing;
			base.KeyUp += this.main_KeyUp;
			this.keyPressAltF4 = false;
			this.InitializeComponent();
		}

		// Token: 0x0600112F RID: 4399 RVA: 0x0010CF20 File Offset: 0x0010B120
		[MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
		private bool KillFileWithAttributes(string StrFile)
		{
			int num;
			bool result;
			int num4;
			object obj;
			try
			{
				IL_02:
				ProjectData.ClearProjectError();
				num = -2;
				IL_0B:
				int num2 = 2;
				FileSystem.SetAttr(StrFile, FileAttribute.Normal);
				IL_15:
				num2 = 3;
				FileSystem.Kill(StrFile);
				IL_1E:
				num2 = 4;
				result = (Information.Err().Number == 0);
				IL_2E:
				goto IL_99;
				IL_30:
				int num3 = num4 + 1;
				num4 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_52:
				goto IL_8E;
				IL_54:
				num4 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], (num > -2) ? num : 1);
				IL_6C:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num4 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_54;
			}
			IL_8E:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_99:
			if (num4 != 0)
			{
				ProjectData.ClearProjectError();
			}
			return result;
		}

		// Token: 0x06001130 RID: 4400 RVA: 0x0010CFE0 File Offset: 0x0010B1E0
		private void main_Load(object sender, EventArgs e)
		{
			this.lblNombreUsuario.Text = "";
			object obj = new CultureInfo("es-MX");
			CultureInfo.DefaultThreadCurrentCulture = (CultureInfo)obj;
			CultureInfo.DefaultThreadCurrentUICulture = (CultureInfo)obj;
			SqlQuery sqlQuery = new SqlQuery();
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			this.PanelMenuModulo.Visible = false;
			this.PanelConfiguracion.Visible = false;
			this.ToolTip_EliminarFolios.SetToolTip(this.btnEliminacionMasiva, "Elimina folios y re numera los consecutivos de folios.");
			this.ToolTip_EliminarProductos.SetToolTip(this.btnEliminarProductos, "Elimina productos de las folios de manera aleatoria y elije cuantos productos dejar por folio.");
			this.ToolTip_SustituirProd.SetToolTip(this.btnRemplazarProductos, "Sustituye productos en espefico de los folios.");
			this.ToolTip_EliminaRempllaza.SetToolTip(this.btnEliminaYRemplaza, "Reemplaza un producto en espefico a todos los folios.");
			this.ToolTip_ModificarTikcet.SetToolTip(this.BtnModificar1Ticket, "Carga y elimina productos o edita la forma de pago de un folio es especifico.");
			this.lblIdrevision.Text = "2.0.2.6";
			bool flag = MyProject.Computer.FileSystem.FileExists(Tools.ArchivoEjecutar);
			checked
			{
				if (flag)
				{
					StreamReader streamReader = MyProject.Computer.FileSystem.OpenTextFileReader(Tools.ArchivoEjecutar);
					this.stringReader = streamReader.ReadLine();
					bool flag2 = FileSystem.FileLen(Tools.ArchivoEjecutar) > 0L;
					if (flag2)
					{
						this.lblCadenaModulo.Text = MyProject.Computer.FileSystem.ReadAllText(Tools.ArchivoEjecutar);
						this.lblCadenaModulo.Text = Tools.Desencriptar(this.stringReader.ToString().Trim());
						Conn_Local.strFile_conn = this.lblCadenaModulo.Text;
						bool flag3 = Conversions.ToBoolean(Conn_Local.ConexionLocal_Modulo_DBO());
						if (flag3)
						{
							Tools.Ventanita = 0;
							Conn_Local.strConexionServerLocal_Local_Modulo_DBO = Conn_Local.strFile_conn.Substring(Conn_Local.strFile_conn.IndexOf(";#####;") + 7, Conn_Local.strFile_conn.IndexOf(";######;") - Conn_Local.strFile_conn.IndexOf(";#####;") - 6);
							this.lbldatasource.Text = Conn_Local.strConexionServerLocal_Local_Modulo_DBO;
							Tools.strCte = Conn_Local.strFile_conn.Substring(0, Conn_Local.strFile_conn.IndexOf(";#####;"));
							string text = "IF not exists(\r\n                                        SELECT *\r\n                                        FROM INFORMATION_SCHEMA.COLUMNS\r\n                                        WHERE COLUMN_NAME = 'am' AND TABLE_NAME = 'h'\r\n                                        )\r\n                                        BEGIN\r\n                                         ALTER TABLE H ADD am varchar(200) NOT NULL DEFAULT ((''))\r\n                                        END";
							sqlQuery_Conn.execQuery_conn(text);
							text = "SELECT AM from H";
							SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text);
							bool flag4 = sqlDataReader.Read();
							if (flag4)
							{
								string left = Conversions.ToString(sqlDataReader[0]);
								bool flag5 = Operators.CompareString(left, "", false) == 0;
								if (flag5)
								{
									text = " Update H set am ='" + Tools.Encriptar(Tools.strCte.ToString().Trim()) + "'";
									sqlQuery_Conn.execQuery_conn(text);
								}
							}
							bool flag6 = File.Exists(Tools.ArchivoEjecutar);
							if (flag6)
							{
								string[] array = File.ReadAllLines(Tools.ArchivoEjecutar);
								try
								{
									string text2 = array[1];
									string texto = text2;
									Tools.strFile = Tools.Desencriptar(texto).ToString().Trim();
								}
								catch (Exception ex)
								{
									Interaction.MsgBox("Para esta actualizacion es necesario eliminar el archivo d.txt y volver a genear la conexion como estacion y eligir la base de datos utilizada para el  Modulo Adicional.\r\n                                    Se actualizo la llave de registro!", MsgBoxStyle.OkOnly, null);
									base.Close();
								}
							}
						}
						else
						{
							bool flag7 = Conversions.ToBoolean(Operators.NotObject(Conn_Local.ConexionLocal_Modulo_DBO()));
							if (flag7)
							{
								Interaction.MsgBox("No existe conexion con el Servidor , verifique que este encendido y conectado a la Red , verifique que este seleccinando la empresa correcta o contacte a su administrador de sistemas , para intertar de nuevo haga clic en Aceptar!", MsgBoxStyle.OkOnly, null);
								Tools.Ventanita = 1;
								return;
							}
						}
						bool flag8 = Conversions.ToBoolean(Tools.ConexionLocal());
						if (flag8)
						{
							string text = "Update Cheques set Facturado=0 where Facturado is null";
							sqlQuery.execQuery(text);
							SqlDataReader sqlDataReader;
							try
							{
								text = "select t from H";
								sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text);
								bool hasRows = sqlDataReader.HasRows;
								if (hasRows)
								{
									sqlDataReader.Read();
									this.lblidlic.Text = Conversions.ToString(sqlDataReader[0]);
									this.lblidlic.Text = Tools.Desencriptar(this.lblidlic.Text.Trim());
								}
								sqlDataReader.Close();
							}
							catch (Exception ex2)
							{
								Interaction.MsgBox("Opsss...Algo salio mal con el Registro ... Contacta a tu Administrador del sistema!", MsgBoxStyle.OkOnly, null);
								text = "Delete from Usuarioperfil";
								sqlQuery_Conn.execQuery_conn(text);
								base.Close();
							}
							try
							{
								text = "SELECT aj from H";
								sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text);
								bool flag9 = sqlDataReader.Read();
								if (flag9)
								{
									string text3 = Conversions.ToString(sqlDataReader[0]);
									this.lblMainModulo.Text = Tools.Desencriptar(text3.ToString().Trim());
								}
								sqlDataReader.Close();
							}
							catch (Exception ex3)
							{
							}
							try
							{
								text = "SELECT nombre from Empresas";
								sqlDataReader = (SqlDataReader)sqlQuery.execReader(text);
								bool flag10 = sqlDataReader.Read();
								if (flag10)
								{
									string text4 = Conversions.ToString(sqlDataReader[0]);
									this.lblMainSR.Text = text4.ToString();
								}
								sqlDataReader.Close();
							}
							catch (Exception ex4)
							{
							}
							try
							{
								text = "UPDATE Cheqdet set idMeseroProducto='' where idmeseroproducto  is null";
								sqlQuery.execQuery(text);
							}
							catch (Exception ex5)
							{
							}
							bool flag11 = Operators.CompareString(this.lblMainSR.Text, this.lblMainModulo.Text, false) != 0;
							if (flag11)
							{
								Interaction.MsgBox("Opsss...Algo salio... Cambio un parametro de la licencia del Software para Restaurante... Contacta al Administrador del sistema!", MsgBoxStyle.OkOnly, null);
								text = "Delete from G";
								sqlQuery_Conn.execQuery_conn(text);
								base.Close();
							}
							try
							{
								text = "SELECT rfc from Empresas";
								sqlDataReader = (SqlDataReader)sqlQuery.execReader(text);
								bool flag12 = sqlDataReader.Read();
								if (flag12)
								{
									string text5 = Conversions.ToString(sqlDataReader[0]);
									this.lblrfcSR.Text = text5.ToString();
								}
								sqlDataReader.Close();
							}
							catch (Exception ex6)
							{
							}
							try
							{
								text = "SELECT ak from H";
								sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text);
								bool flag13 = sqlDataReader.Read();
								if (flag13)
								{
									string text6 = Conversions.ToString(sqlDataReader[0]);
									this.lblRFIDMOD.Text = Tools.Desencriptar(text6.ToString().Trim());
								}
								sqlDataReader.Close();
							}
							catch (Exception ex7)
							{
							}
							bool flag14 = Operators.CompareString(this.lblrfcSR.Text, this.lblRFIDMOD.Text, false) != 0;
							if (flag14)
							{
								Interaction.MsgBox("Opsss...Algo salio... Cambio un parametro de la licencia del Software para Restaurante... Contacta al Administrador del sistema!", MsgBoxStyle.OkOnly, null);
								text = "Delete from G";
								sqlQuery_Conn.execQuery_conn(text);
								base.Close();
							}
							text = "Select ai from H";
							sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text);
							bool hasRows2 = sqlDataReader.HasRows;
							if (hasRows2)
							{
								sqlDataReader.Read();
								this.lblCodigo_Empresa.Text = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
							}
							sqlDataReader.Close();
							text = "select s from H";
							sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text);
							bool hasRows3 = sqlDataReader.HasRows;
							if (hasRows3)
							{
								sqlDataReader.Read();
								Tools.strServ = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
							}
							sqlDataReader.Close();
							string right = "2026";
							text = "Select ad from H";
							sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text);
							bool flag15 = sqlDataReader.Read();
							if (flag15)
							{
								string left2 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
								bool flag16 = Operators.CompareString(left2, right, false) == 0;
								if (flag16)
								{
								}
								bool flag17 = Operators.CompareString(left2, right, false) != 0;
								if (flag17)
								{
									string text7 = "2006";
									text = "Select ad from H";
									sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text);
									bool hasRows4 = sqlDataReader.HasRows;
									if (hasRows4)
									{
										while (sqlDataReader.Read())
										{
											left2 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
											bool flag18 = Operators.CompareString(left2, "2001", false) == 0;
											if (flag18)
											{
												text = "If OBJECT_ID('L', 'U') IS NOT NULL  \r\n                                            Select * from L   \r\n\t\t\r\n\r\n\t\r\n                                            IF OBJECT_ID('L', 'U') IS NULL \r\n\r\n                                          CREATE TABLE [dbo].[L](\r\n\t                                      [a] [varchar](200) NULL,\r\n\t                                      [b] [varchar](200) NULL)";
												sqlQuery_Conn.execQuery_conn(text);
												text = "IF not exists(\r\n                                        SELECT *\r\n                                        FROM INFORMATION_SCHEMA.COLUMNS\r\n                                        WHERE COLUMN_NAME = 'al' AND TABLE_NAME = 'h'\r\n                                        )\r\n                                        BEGIN\r\n\r\n                                            ALTER TABLE [dbo].[H]\r\n                                            ADD al varchar(200) NOT NULL DEFAULT ((''))\r\n                        \r\n                                             \r\n                                       \r\n                                        END";
												sqlQuery_Conn.execQuery_conn(text);
												text = "Update H set ad = '" + Tools.Encriptar(text7.ToString().Trim()) + "'";
												sqlQuery_Conn.execQuery_conn(text);
												Interaction.MsgBox("Version actualizada 2.0.0.6, Ahora en el proceso de Eliminacion Masiva de Folios se despliega una ventana para mostrar el Folio inicial para comenzar a renumerar los tickets!,\r\nAdd : Se modifica la pantalla ELIMINAR PRODUCTOS ,  para respetar la cantidad de productos ingresados en el detalle del ticket y no convertirlo a 1.", MsgBoxStyle.OkOnly, null);
											}
										}
										sqlDataReader.Close();
									}
									text = "Select ad from H";
									sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text);
									bool hasRows5 = sqlDataReader.HasRows;
									if (hasRows5)
									{
										while (sqlDataReader.Read())
										{
											left2 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
											bool flag19 = Operators.CompareString(left2, "1016", false) == 0;
											if (flag19)
											{
												text = "If OBJECT_ID('L', 'U') IS NOT NULL  \r\n                                            Select * from L   \r\n\t\t\r\n\r\n\t\r\n                                            IF OBJECT_ID('L', 'U') IS NULL \r\n\r\n                                          CREATE TABLE [dbo].[L](\r\n\t                                      [a] [varchar](200) NULL,\r\n\t                                      [b] [varchar](200) NULL)";
												sqlQuery_Conn.execQuery_conn(text);
												text = "IF not exists(\r\n                                        SELECT *\r\n                                        FROM INFORMATION_SCHEMA.COLUMNS\r\n                                        WHERE COLUMN_NAME = 'al' AND TABLE_NAME = 'h'\r\n                                        )\r\n                                        BEGIN\r\n\r\n                                            ALTER TABLE [dbo].[H]\r\n                                            \r\n                                            ADD al varchar(200) NOT NULL DEFAULT ((''))\r\n                                                                  \r\n                                       \r\n                                        END";
												sqlQuery_Conn.execQuery_conn(text);
												text = "Update H set ad = '" + Tools.Encriptar(text7.ToString().Trim()) + "'";
												sqlQuery_Conn.execQuery_conn(text);
												Interaction.MsgBox("Version actualizada 2.0.0.6, Ahora en el proceso de Eliminacion Masiva de Folios se despliega una ventana para mostrar el Folio inicial para comenzar a renumerar los tickets!,\r\nAdd : Se modifica la pantalla ELIMINAR PRODUCTOS ,  para respetar la cantidad de productos ingresados en el detalle del ticket y no convertirlo a 1.", MsgBoxStyle.OkOnly, null);
											}
										}
										sqlDataReader.Close();
									}
									string text8 = "2008";
									text = "Select ad from H";
									sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text);
									bool hasRows6 = sqlDataReader.HasRows;
									if (hasRows6)
									{
										while (sqlDataReader.Read())
										{
											left2 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
											bool flag20 = Operators.CompareString(left2, "2006", false) == 0;
											if (flag20)
											{
												text = "If OBJECT_ID('M', 'U') IS NOT NULL  \r\n                                            Select * from M   \r\n\t\t\r\n\r\n\t\r\n                                            IF OBJECT_ID('M', 'U') IS NULL \r\n\r\n                                         CREATE TABLE [dbo].[M](\r\n\t                                        [a] [varchar](100) NULL,\r\n\t                                        [b] [varchar](100) NULL,\r\n\t                                        [c] [varchar](100) NULL,\r\n\t                                        [d] [varchar](100) NULL,\r\n\t                                        [e] [varchar](100) NULL,\r\n\t                                        [f] [varchar](100) NULL,\r\n\t                                        [g] [varchar](100) NULL,\r\n\t                                        [h] [varchar](100) NULL,\r\n\t                                        [i] [varchar](100) NULL,\r\n\t                                        [j] [varchar](100) NULL,\r\n\t                                        [k] [varchar](100) NULL,\r\n\t                                        [l] [varchar](100) NULL,\r\n\t                                        [m] [varchar](100) NULL,\r\n\t                                        [n] [varchar](100) NULL,\r\n\t                                        [o] [varchar](100) NULL,\r\n\t                                        [p] [varchar](100) NULL,\r\n\t                                        [q] [varchar](100) NULL,\r\n\t                                        [r] [varchar](100) NULL,\r\n\t                                        [s] [varchar](100) NULL,\r\n\t                                        [t] [varchar](100) NULL,\r\n\t                                        [u] [varchar](100) NULL,\r\n\t                                        [v] [varchar](100) NULL,\r\n\t                                        [w] [varchar](100) NULL,\r\n\t                                        [x] [varchar](100) NULL,\r\n\t                                        [y] [varchar](100) NULL,\r\n\t                                        [z] [varchar](100) NULL,\r\n\t                                        [aa] [varchar](100) NULL)";
												sqlQuery_Conn.execQuery_conn(text);
												text = "IF not exists(\r\n                                        SELECT *\r\n                                        FROM INFORMATION_SCHEMA.COLUMNS\r\n                                        WHERE COLUMN_NAME = 'x' AND TABLE_NAME = 'I'\r\n                                        )\r\n                                        BEGIN\r\n\r\n                                          ALTER TABLE I \r\n                                          ADD x varchar (50) NOT NULL DEFAULT ((''))\r\n                                                                   \r\n                                       \r\n                                        END";
												sqlQuery_Conn.execQuery_conn(text);
												text = "Update I set X = ''";
												sqlQuery_Conn.execQuery_conn(text);
												text = "Update H set ad = '" + Tools.Encriptar(text8.ToString().Trim()) + "'";
												sqlQuery_Conn.execQuery_conn(text);
												Interaction.MsgBox("Version actualizada 2.0.0.8, Ahora en la Bitacora es posible ver el corte anterior y corte nuevo del periodo procesado.", MsgBoxStyle.OkOnly, null);
											}
										}
										sqlDataReader.Close();
									}
									string text9 = "2009";
									text = "Select ad from H";
									sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text);
									bool hasRows7 = sqlDataReader.HasRows;
									if (hasRows7)
									{
										while (sqlDataReader.Read())
										{
											left2 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
											bool flag21 = Operators.CompareString(left2, "2008", false) == 0;
											if (flag21)
											{
												Interaction.MsgBox("Version actualizada 2.0.0.9, Actualizacion de seguridad!", MsgBoxStyle.OkOnly, null);
												text = "Update H set ad = '" + Tools.Encriptar(text9.ToString().Trim()) + "'";
												sqlQuery_Conn.execQuery_conn(text);
											}
										}
										sqlDataReader.Close();
									}
									string text10 = "2010";
									text = "Select ad from H";
									sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text);
									bool hasRows8 = sqlDataReader.HasRows;
									if (hasRows8)
									{
										while (sqlDataReader.Read())
										{
											left2 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
											bool flag22 = Operators.CompareString(left2, "2009", false) == 0;
											if (flag22)
											{
												text = "If OBJECT_ID('FF', 'U') IS NOT NULL  \r\n                                            Select * from FF\r\n\t\t\r\n\r\n\t\r\n                                            IF OBJECT_ID('FF', 'U') IS NULL \r\n\r\n\r\n\r\n                                                CREATE TABLE [dbo].[FF](\r\n\t                                            [a] [bigint] NULL,\r\n\t                                            [b] [numeric](5, 0) NULL,\r\n\t                                            [c] [varchar](8) NULL,\r\n\t                                            [d] [numeric](14, 6) NULL,\r\n\t                                            [e] [varchar](15) NULL,\r\n\t                                            [f] [numeric](6, 2) NULL,\r\n\t                                            [g] [money] NULL,\r\n\t                                            [h] [numeric](5, 2) NULL,\r\n\t                                            [i] [numeric](5, 2) NULL,\r\n\t                                            [j] [numeric](5, 2) NULL,\r\n\t                                            [k] [money] NULL,\r\n\t                                            [l] [varchar](20) NULL,\r\n\t                                            [m] [datetime] NULL,\r\n\t                                            [n] [bit] NULL DEFAULT ((0)),\r\n\t                                            [o] [numeric](1, 0) NULL,\r\n\t                                            [p] [varchar](254) NULL,\r\n\t                                            [q] [varchar](40) NULL,\r\n\t                                            [r] [varchar](15) NULL,\r\n\t                                            [s] [varchar](60) NULL,\r\n\t                                            [t] [varchar](5) NULL,\r\n\t                                            [u] [datetime] NULL,\r\n\t                                            [w] [varchar](15) NULL,\r\n\t                                            [x] [bit] NULL  DEFAULT ((0)),\r\n\t                                            [y] [money] NULL,\r\n\t                                            [z] [bit] NULL DEFAULT ((0)),\r\n\t                                            [aa] [varchar](4) NULL,\r\n\t                                            [bb] [varchar](1) NULL,\r\n\t                                            [cc] [numeric](1, 0)   DEFAULT ((0)),\r\n\t                                            [dd] [varchar](5) NULL,\r\n\t                                            [ee] [varchar](16) NULL,\r\n\t                                            [ff] [numeric](1, 0)  DEFAULT ((0)),\r\n\t                                            [gg] [varchar](100) NULL,\r\n\t                                            [hh] [datetime] NULL,\r\n\t                                            [ii] [varchar](4) NULL,\r\n\t                                            [jj] [int] NOT NULL DEFAULT ((1)),\r\n\t                                            [kk] [bigint] NULL,\r\n\t                                            [ll] [bit] NULL,\r\n\t                                            [mm] [bit] NOT NULL DEFAULT ((0)),\r\n\t                                            [nn] [int] NOT NULL DEFAULT ((-1)),\r\n\t                                            [oo] [int] NOT NULL DEFAULT ('-1'),\r\n\t                                            [pp] [numeric](7, 5) NOT NULL DEFAULT ('-1'),\r\n\t                                            [qq] [numeric](7, 5) NOT NULL DEFAULT ('-1'),\r\n\t                                            [rr] [bigint] NOT NULL DEFAULT ((0)),\r\n\t                                            [ss] [int] NULL,\r\n\t                                            [tt] [money] NULL,\r\n\t                                            [uu] [money] NOT NULL DEFAULT ((0)),\r\n\t                                            [ww] [varchar](50) NOT NULL DEFAULT (''),\r\n\t                                            [xx] [varchar](50) NOT NULL DEFAULT (''),\r\n\t                                            [yy] [money] NOT NULL DEFAULT ((0)),\r\n\t                                            [zz] [varchar](250) NULL)";
												sqlQuery_Conn.execQuery_conn(text);
												Interaction.MsgBox("Version actualizada 2.0.1.0, 1.- Eliminar Productos -  Se modifica el proceso para el calculo de los descuentos base al detalle de los cuentas por productos y de los descuentos a cuentas!\r\n2.-En el proceso de Eliminar Productos los productos de las cuentas que son mayores a uno ahora se separan en Cantidad 1.0 para lograr un mejor importe objetivo , en el caso de querer revertir el cambio es necesario cambiar el estado del ticket como no Eliminar y Cancelar el proceso!", MsgBoxStyle.OkOnly, null);
												text = "Update H set ad = '" + Tools.Encriptar(text10.ToString().Trim()) + "'";
												sqlQuery_Conn.execQuery_conn(text);
											}
										}
										sqlDataReader.Close();
									}
									string text11 = "2011";
									text = "Select ad from H";
									sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text);
									bool hasRows9 = sqlDataReader.HasRows;
									if (hasRows9)
									{
										while (sqlDataReader.Read())
										{
											left2 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
											bool flag23 = Operators.CompareString(left2, "2010", false) == 0;
											if (flag23)
											{
												Interaction.MsgBox("Version actualizada 2.0.1.1, Reemplazar 1 Producto - Se modifica el proceso para el calculo de los descuentos base al detalle de los cuentas por productos y de los descuentos a cuentas!", MsgBoxStyle.OkOnly, null);
												text = "Update H set ad = '" + Tools.Encriptar(text11.ToString().Trim()) + "'";
												sqlQuery_Conn.execQuery_conn(text);
											}
										}
										sqlDataReader.Close();
									}
									string text12 = "2012";
									text = "Select ad from H";
									sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text);
									bool hasRows10 = sqlDataReader.HasRows;
									if (hasRows10)
									{
										while (sqlDataReader.Read())
										{
											left2 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
											bool flag24 = Operators.CompareString(left2, "2011", false) == 0;
											if (flag24)
											{
												Interaction.MsgBox("Version actualizada 2.0.1.2, Actualización de seguridad!", MsgBoxStyle.OkOnly, null);
												text = "Update H set ad = '" + Tools.Encriptar(text12.ToString().Trim()) + "'";
												sqlQuery_Conn.execQuery_conn(text);
												text = "IF not exists(\r\n                                        SELECT *\r\n                                        FROM INFORMATION_SCHEMA.COLUMNS\r\n                                        WHERE COLUMN_NAME = 'h' AND TABLE_NAME = 'F'\r\n                                        )\r\n                                        BEGIN\r\n\r\n                                            ALTER TABLE F \r\n                                            ADD h money null\r\n                        \r\n                                                                               \r\n                                        END";
												sqlQuery_Conn.execQuery_conn(text);
												text = "IF not exists(\r\n                                        SELECT *\r\n                                        FROM INFORMATION_SCHEMA.COLUMNS\r\n                                        WHERE COLUMN_NAME = 'i' AND TABLE_NAME = 'F'\r\n                                        )\r\n                                        BEGIN\r\n\r\n                                            ALTER TABLE F \r\n                                            ADD i money null\r\n                        \r\n                                                                               \r\n                                        END";
												sqlQuery_Conn.execQuery_conn(text);
											}
										}
										sqlDataReader.Close();
									}
									string text13 = "2013";
									text = "Select ad from H";
									sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text);
									bool hasRows11 = sqlDataReader.HasRows;
									if (hasRows11)
									{
										while (sqlDataReader.Read())
										{
											left2 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
											bool flag25 = Operators.CompareString(left2, "2012", false) == 0;
											if (flag25)
											{
												Interaction.MsgBox("Version actualizada 2.0.1.3, Sustituir Productos - Ahora se almacenan los productos que se asignaron para ser reemplazados en el listado!", MsgBoxStyle.OkOnly, null);
												text = "Update H set ad = '" + Tools.Encriptar(text13.ToString().Trim()) + "'";
												sqlQuery_Conn.execQuery_conn(text);
												try
												{
													text = "If OBJECT_ID('N', 'U') IS NOT NULL  \r\n                                            Select * from N  \r\n\t\t\r\n\r\n                                            IF OBJECT_ID('N', 'U') IS NULL \r\n\r\n                                                CREATE TABLE [dbo].[N](\r\n\t                                            [a] [varchar](50) NULL,\r\n\t                                            [b] [varchar](50) NULL)";
													sqlQuery_Conn.execQuery_conn(text);
												}
												catch (Exception ex8)
												{
												}
											}
										}
										sqlDataReader.Close();
									}
									string text14 = "2014";
									text = "Select ad from H";
									sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text);
									bool hasRows12 = sqlDataReader.HasRows;
									if (hasRows12)
									{
										while (sqlDataReader.Read())
										{
											left2 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
											bool flag26 = Operators.CompareString(left2, "2013", false) == 0;
											if (flag26)
											{
												Interaction.MsgBox("Version actualizada 2.0.1.4, Se modifica el archivo d.txt con las cadenas de conexion para permitir accesos en Area Local o VPN y elige si es Servidor o Estacion al configurar el modulo!", MsgBoxStyle.OkOnly, null);
												text = "Update H set ad = '" + Tools.Encriptar(text14.ToString().Trim()) + "'";
												sqlQuery_Conn.execQuery_conn(text);
											}
										}
										sqlDataReader.Close();
									}
									string text15 = "2015";
									text = "Select ad from H";
									sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text);
									bool hasRows13 = sqlDataReader.HasRows;
									if (hasRows13)
									{
										while (sqlDataReader.Read())
										{
											left2 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
											bool flag27 = Operators.CompareString(left2, "2014", false) == 0;
											if (flag27)
											{
												Interaction.MsgBox("Version actualizada 2.0.1.5, Actualización de seguridad!", MsgBoxStyle.OkOnly, null);
												text = "Update H set ad = '" + Tools.Encriptar(text15.ToString().Trim()) + "'";
												sqlQuery_Conn.execQuery_conn(text);
											}
										}
										sqlDataReader.Close();
									}
									string text16 = "2016";
									text = "Select ad from H";
									sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text);
									bool hasRows14 = sqlDataReader.HasRows;
									if (hasRows14)
									{
										while (sqlDataReader.Read())
										{
											left2 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
											bool flag28 = Operators.CompareString(left2, "2015", false) == 0;
											if (flag28)
											{
												Interaction.MsgBox("Version actualizada 2.0.1.6, Actualización de seguridad!", MsgBoxStyle.OkOnly, null);
												text = "Update H set ad = '" + Tools.Encriptar(text16.ToString().Trim()) + "'";
												sqlQuery_Conn.execQuery_conn(text);
											}
										}
										sqlDataReader.Close();
									}
									string text17 = "2017";
									text = "Select ad from H";
									sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text);
									bool hasRows15 = sqlDataReader.HasRows;
									if (hasRows15)
									{
										while (sqlDataReader.Read())
										{
											left2 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
											bool flag29 = Operators.CompareString(left2, "2016", false) == 0;
											if (flag29)
											{
												Interaction.MsgBox("Version actualizada 2.0.1.7, Se corrige un detalle visual en el listado de Eliminar Productos", MsgBoxStyle.OkOnly, null);
												text = "Update H set ad = '" + Tools.Encriptar(text17.ToString().Trim()) + "'";
												sqlQuery_Conn.execQuery_conn(text);
											}
										}
										sqlDataReader.Close();
									}
									string text18 = "2018";
									text = "Select ad from H";
									sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text);
									bool hasRows16 = sqlDataReader.HasRows;
									if (hasRows16)
									{
										while (sqlDataReader.Read())
										{
											left2 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
											bool flag30 = Operators.CompareString(left2, "2017", false) == 0;
											if (flag30)
											{
												Interaction.MsgBox("Version actualizada 2.0.1.8,Se agrega la opcion MultiEmpresas", MsgBoxStyle.OkOnly, null);
												text = "Update H set ad = '" + Tools.Encriptar(text18.ToString().Trim()) + "'";
												sqlQuery_Conn.execQuery_conn(text);
											}
										}
										sqlDataReader.Close();
									}
									string text19 = "2019";
									text = "Select ad from H";
									sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text);
									bool hasRows17 = sqlDataReader.HasRows;
									if (hasRows17)
									{
										while (sqlDataReader.Read())
										{
											left2 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
											bool flag31 = Operators.CompareString(left2, "2018", false) == 0;
											if (flag31)
											{
												Interaction.MsgBox("Version actualizada 2.0.1.9,Se Modifica la pantalla de Modificar Ticket", MsgBoxStyle.OkOnly, null);
												text = "Update H set ad = '" + Tools.Encriptar(text19.ToString().Trim()) + "'";
												sqlQuery_Conn.execQuery_conn(text);
											}
										}
										sqlDataReader.Close();
									}
									string text20 = "2020";
									text = "Select ad from H";
									sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text);
									bool hasRows18 = sqlDataReader.HasRows;
									if (hasRows18)
									{
										while (sqlDataReader.Read())
										{
											left2 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
											bool flag32 = Operators.CompareString(left2, "2019", false) == 0;
											if (flag32)
											{
												Interaction.MsgBox("Version actualizada 2.0.2.0,Se modifica el proceso para el calculo de los descuentos en Elimnar Productos!", MsgBoxStyle.OkOnly, null);
												text = "Update H set ad = '" + Tools.Encriptar(text20.ToString().Trim()) + "'";
												sqlQuery_Conn.execQuery_conn(text);
											}
										}
										sqlDataReader.Close();
									}
									string text21 = "2021";
									string text22 = "0";
									text = "Select ad from H";
									sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text);
									bool hasRows19 = sqlDataReader.HasRows;
									if (hasRows19)
									{
										while (sqlDataReader.Read())
										{
											left2 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
											bool flag33 = Operators.CompareString(left2, "2020", false) == 0;
											if (flag33)
											{
												text = "IF not exists(\r\n                                        SELECT *\r\n                                        FROM INFORMATION_SCHEMA.COLUMNS\r\n                                        WHERE COLUMN_NAME = 'an' AND TABLE_NAME = 'H'\r\n                                        )\r\n                                        BEGIN\r\n\r\n                                            ALTER TABLE H \r\n                                            ADD an varchar (300)  NOT NULL DEFAULT ((''))\r\n                        \r\n                                                                               \r\n                                        END";
												sqlQuery_Conn.execQuery_conn(text);
												text = "Update H set an = '" + Tools.Encriptar(text22.ToString().Trim()) + "'";
												sqlQuery_Conn.execQuery_conn(text);
												Interaction.MsgBox("Version actualizada 2.0.2.1,Ahora el usuario puede eligir si separar los productos de las cuentas mayores a 1 o no hacerlo durante los procesos.!", MsgBoxStyle.OkOnly, null);
												text = "Update H set ad = '" + Tools.Encriptar(text21.ToString().Trim()) + "'";
												sqlQuery_Conn.execQuery_conn(text);
											}
										}
										sqlDataReader.Close();
									}
									string text23 = "2022";
									text = "Select ad from H";
									sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text);
									bool hasRows20 = sqlDataReader.HasRows;
									if (hasRows20)
									{
										while (sqlDataReader.Read())
										{
											left2 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
											bool flag34 = Operators.CompareString(left2, "2021", false) == 0;
											if (flag34)
											{
												text = "IF not exists(\r\n                                        SELECT *\r\n                                        FROM INFORMATION_SCHEMA.COLUMNS\r\n                                        WHERE COLUMN_NAME = 'an' AND TABLE_NAME = 'H'\r\n                                        )\r\n                                        BEGIN\r\n\r\n                                        ALTER TABLE F \r\n                                        ADD j int Not NULL DEFAULT ((0))\r\n                        \r\n                                                                               \r\n                                        END";
												sqlQuery_Conn.execQuery_conn(text);
												Interaction.MsgBox("Version actualizada 2.0.2.2,Ahora el usuario puede agregar productos en las cuentas de Eliminar Productos!", MsgBoxStyle.OkOnly, null);
												text = "Update H set ad = '" + Tools.Encriptar(text23.ToString().Trim()) + "'";
												sqlQuery_Conn.execQuery_conn(text);
											}
										}
										sqlDataReader.Close();
									}
									string text24 = "2023";
									text = "Select ad from H";
									sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text);
									bool hasRows21 = sqlDataReader.HasRows;
									if (hasRows21)
									{
										while (sqlDataReader.Read())
										{
											left2 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
											bool flag35 = Operators.CompareString(left2, "2022", false) == 0;
											if (flag35)
											{
												text = "IF not exists(\r\n                                        SELECT *\r\n                                        FROM INFORMATION_SCHEMA.COLUMNS\r\n                                        WHERE COLUMN_NAME = 'an' AND TABLE_NAME = 'H'\r\n                                        )\r\n                                        BEGIN\r\n\r\n                                        Alter Table F \r\n                                        Add k int not null default ((0))\r\n                        \r\n                                                                               \r\n                                        END";
												sqlQuery_Conn.execQuery_conn(text);
												Interaction.MsgBox("Version actualizada 2.0.2.3,Ahora el usuario puede agregar productos en las cuentas de Eliminar Productos!", MsgBoxStyle.OkOnly, null);
												text = "Update H set ad = '" + Tools.Encriptar(text24.ToString().Trim()) + "'";
												sqlQuery_Conn.execQuery_conn(text);
											}
										}
										sqlDataReader.Close();
									}
									string text25 = "2024";
									text = "Select ad from H";
									sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text);
									bool hasRows22 = sqlDataReader.HasRows;
									if (hasRows22)
									{
										while (sqlDataReader.Read())
										{
											left2 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
											bool flag36 = Operators.CompareString(left2, "2023", false) == 0;
											if (flag36)
											{
												Interaction.MsgBox("Version actualizada 2.0.2.4,Se Modifica la lectura de la Fecha y Hora el envio de los correos electronicos!", MsgBoxStyle.OkOnly, null);
												text = "Update H set ad = '" + Tools.Encriptar(text25.ToString().Trim()) + "'";
												sqlQuery_Conn.execQuery_conn(text);
											}
										}
										sqlDataReader.Close();
									}
								}
								string text26 = "2025";
								text = "Select ad from H";
								sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text);
								bool hasRows23 = sqlDataReader.HasRows;
								if (hasRows23)
								{
									while (sqlDataReader.Read())
									{
										left2 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
										bool flag37 = Operators.CompareString(left2, "2024", false) == 0;
										if (flag37)
										{
											text = "DROP TABLE F\r\n\r\n                                                CREATE TABLE [dbo].[F](\r\n\t                                            [a] [varchar](50) NULL,\r\n\t                                            [b] [varchar](50) NULL,\r\n\t                                            [c] [varchar](50) NULL,\r\n\t                                            [d] [varchar](50) NULL,\r\n\t                                            [e] [money] NULL,\r\n\t                                            [f] [varchar](50) NULL,\r\n\t                                            [g] [money] NULL,\r\n\t                                            [h] [money] NULL,\r\n\t                                            [i] [money] NULL,\r\n\t                                            [j] [int] NOT NULL DEFAULT (('0')),\r\n\t                                            [K] [int] NOT NULL DEFAULT (('0')))";
											sqlQuery_Conn.execQuery_conn(text);
											Interaction.MsgBox("Version actualizada 2.0.2.5,Actualizacion de seguridad!", MsgBoxStyle.OkOnly, null);
											text = "Update H set ad = '" + Tools.Encriptar(text26.ToString().Trim()) + "'";
											sqlQuery_Conn.execQuery_conn(text);
										}
									}
									sqlDataReader.Close();
								}
								string text27 = "2026";
								text = "Select ad from H";
								sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text);
								bool hasRows24 = sqlDataReader.HasRows;
								if (hasRows24)
								{
									while (sqlDataReader.Read())
									{
										left2 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
										bool flag38 = Operators.CompareString(left2, "2025", false) == 0;
										if (flag38)
										{
											Interaction.MsgBox("Version actualizada 2.0.2.6,Se modifica la clase para el calculo de las cuentas con descuento sobre descuentos en la Pantalla de ELIMINAR PRODUCTOS!", MsgBoxStyle.OkOnly, null);
											text = "Update H set ad = '" + Tools.Encriptar(text27.ToString().Trim()) + "'";
											sqlQuery_Conn.execQuery_conn(text);
										}
									}
									sqlDataReader.Close();
								}
							}
							Tools.strConexionServerLocal = Tools.strFile;
							Tools.strInstancia = Tools.strConexionServerLocal.Substring(Tools.strConexionServerLocal.IndexOf("\\") + 1, Tools.strConexionServerLocal.IndexOf(";") + 0 - (Tools.strConexionServerLocal.IndexOf("\\") + 1));
							Tools.strUsuariosql = Tools.strConexionServerLocal.Substring(Tools.strConexionServerLocal.IndexOf("Id=") + 3, Tools.strConexionServerLocal.IndexOf(";Password=") + 0 - (Tools.strConexionServerLocal.IndexOf("Id=") + 3));
							Tools.Conn_BaseDeDatos_SoftRestaurant = Tools.strConexionServerLocal.Substring(Tools.strConexionServerLocal.IndexOf(";Database=") + 10, Tools.strConexionServerLocal.IndexOf(";User") + 0 - (Tools.strConexionServerLocal.IndexOf(";Database=") + 10));
							this.lblnombreconn_basedatos.Text = Tools.Conn_BaseDeDatos_SoftRestaurant;
							Tools.BaseDatos_Modulo = Conn_Local.strConexionServerLocal_Local_Modulo_DBO.Substring(Conn_Local.strConexionServerLocal_Local_Modulo_DBO.IndexOf(";Database=") + 10, Conn_Local.strConexionServerLocal_Local_Modulo_DBO.IndexOf(";User") + 0 - (Conn_Local.strConexionServerLocal_Local_Modulo_DBO.IndexOf(";Database=") + 10));
							this.lblnombre_dbo_modulo.Text = Tools.BaseDatos_Modulo;
							Tools.strpasswordsql = Tools.strConexionServerLocal.Substring(Tools.strConexionServerLocal.IndexOf("Password=") + 9, Tools.strConexionServerLocal.IndexOf(";Connect") + 0 - (Tools.strConexionServerLocal.IndexOf("Password=") + 9));
							this.lblpasswordsql.Text = Tools.strpasswordsql;
							this.Label1.Text = Tools.strServ;
							this.lblInstancia.Text = Tools.strInstancia;
							this.lblUsuariosql.Text = Tools.strUsuariosql;
							Tools.strId = this.lblidlic.Text;
							this.Empresa.Text = Tools.strCte;
							base.KeyPreview = true;
							text = "DELETE FROM F";
							sqlQuery_Conn.execQuery_conn(text);
							base.Icon = MyProject.Forms.gIco.Icon;
							Tools.EnableMenu();
							MyProject.Forms.frmLogin.ShowDialog();
							this.FondoPantalla.Visible = false;
							this.PanelConfiguracion.Visible = false;
							this.PanelMenuModulo.Visible = true;
							this.ConfiguracionToolStripMenuItem.Visible = false;
						}
						else
						{
							bool flag39 = Conversions.ToBoolean(Operators.NotObject(Tools.ConexionLocal()));
							if (flag39)
							{
								Interaction.MsgBox("No existe conexion con el Servidor , verifique que este encendido y conectado a la Red o contacte a su administrador de sistemas , para intertar de nuevo haga clic en Aceptar", MsgBoxStyle.OkOnly, null);
							}
						}
					}
					else
					{
						FileStream fileStream = File.Create(Tools.ArchivoEjecutar);
						fileStream.Close();
						base.Icon = MyProject.Forms.rIco.Icon;
					}
				}
			}
		}

		// Token: 0x17000703 RID: 1795
		// (get) Token: 0x06001131 RID: 4401 RVA: 0x0010E92C File Offset: 0x0010CB2C
		protected override CreateParams CreateParams
		{
			get
			{
				CreateParams createParams = base.CreateParams;
				createParams.ClassStyle |= 512;
				return createParams;
			}
		}

		// Token: 0x06001132 RID: 4402 RVA: 0x000036D5 File Offset: 0x000018D5
		private void ProductosYFoliosMasivoToolStripMenuItem_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x06001133 RID: 4403 RVA: 0x0010E959 File Offset: 0x0010CB59
		private void ServidorToolStripMenuItem_Click(object sender, EventArgs e)
		{
			MyProject.Forms.frmServConfig.MdiParent = this;
			MyProject.Forms.frmServConfig.Show();
			this.PanelContenedorForms.Visible = false;
			this.Panel1.Visible = false;
		}

		// Token: 0x06001134 RID: 4404 RVA: 0x000036D5 File Offset: 0x000018D5
		private void LicenciaToolStripMenuItem_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x06001135 RID: 4405 RVA: 0x000036D5 File Offset: 0x000018D5
		private void ModificarFolioToolStripMenuItem_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x06001136 RID: 4406 RVA: 0x000036D5 File Offset: 0x000018D5
		private void LognToolStripMenuItem_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x06001137 RID: 4407 RVA: 0x000036D5 File Offset: 0x000018D5
		private void UsuariosToolStripMenuItem_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x06001138 RID: 4408 RVA: 0x000036D5 File Offset: 0x000018D5
		private void ConfiguracionToolStripMenuItem_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x06001139 RID: 4409 RVA: 0x000036D5 File Offset: 0x000018D5
		private void RespaldoToolStripMenuItem_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x0600113A RID: 4410 RVA: 0x000036D5 File Offset: 0x000018D5
		private void HerramientasToolStripMenuItem_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x0600113B RID: 4411 RVA: 0x000036D5 File Offset: 0x000018D5
		private void RespaldoToolStripMenuItem1_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x0600113C RID: 4412 RVA: 0x000036D5 File Offset: 0x000018D5
		private void BtnModificar1Ticket_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x0600113D RID: 4413 RVA: 0x000036D5 File Offset: 0x000018D5
		private void btnEliminacionMasiva_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x0600113E RID: 4414 RVA: 0x0010E998 File Offset: 0x0010CB98
		private void btnSalir_Click(object sender, EventArgs e)
		{
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			SqlQuery sqlQuery = new SqlQuery();
			string text = "Delete from K where a is null and b is null and c is null";
			sqlQuery_Conn.execQuery_conn(text);
			text = "delete from chequespagos where folio in ( select folio from cheques where numcheque=0)";
			sqlQuery.execQuery(text);
			text = "delete from cheqdet where foliodet in ( select folio from cheques where numcheque=0)";
			sqlQuery.execQuery(text);
			text = "delete from cheques where numcheque=0";
			sqlQuery.execQuery(text);
			text = "Update Movtoscaja set pagodepropina=0 where pagodepropina is null";
			sqlQuery.execQuery(text);
			text = "delete from F";
			sqlQuery_Conn.execQuery_conn(text);
			text = "delete from FF";
			sqlQuery_Conn.execQuery_conn(text);
			MyProject.Forms.frmElegirEmpresa.Show();
			base.Close();
			MyProject.Forms.frmLogin.Close();
		}

		// Token: 0x0600113F RID: 4415 RVA: 0x000036D5 File Offset: 0x000018D5
		private void Button3_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x06001140 RID: 4416 RVA: 0x0010EA3C File Offset: 0x0010CC3C
		private void BtnServerConfig_Click(object sender, EventArgs e)
		{
			this.btnEmail.BackColor = SystemColors.InactiveCaption;
			this.btnUsuariosyPerfiles.BackColor = SystemColors.InactiveCaption;
			this.Parametros.BackColor = SystemColors.InactiveCaption;
			this.BtnServerConfig.BackColor = SystemColors.ActiveCaption;
			this.BtnAutoFactura.BackColor = SystemColors.InactiveCaption;
			this.btnTablas.BackColor = SystemColors.InactiveCaption;
			this.BtnLicencia.BackColor = SystemColors.InactiveCaption;
			this.btnEmpresa.BackColor = SystemColors.InactiveCaption;
			this.PanelContenedorForms.Visible = false;
			this.Panel1.Visible = false;
			MyProject.Forms.frmServConfig.MdiParent = this;
			MyProject.Forms.frmServConfig.Show();
		}

		// Token: 0x06001141 RID: 4417 RVA: 0x0010EB10 File Offset: 0x0010CD10
		private void BtnLicencia_Click(object sender, EventArgs e)
		{
			this.btnUsuariosyPerfiles.BackColor = SystemColors.InactiveCaption;
			this.Parametros.BackColor = SystemColors.InactiveCaption;
			this.BtnServerConfig.BackColor = SystemColors.InactiveCaption;
			this.BtnAutoFactura.BackColor = SystemColors.InactiveCaption;
			this.btnTablas.BackColor = SystemColors.InactiveCaption;
			this.BtnLicencia.BackColor = SystemColors.ActiveCaption;
			this.btnEmail.BackColor = SystemColors.InactiveCaption;
			this.btnEmpresa.BackColor = SystemColors.InactiveCaption;
			MyProject.Forms.frmLicencias.MdiParent = this;
			MyProject.Forms.frmLicencias.Show();
			this.PanelContenedorForms.Visible = false;
			this.Panel1.Visible = false;
		}

		// Token: 0x06001142 RID: 4418 RVA: 0x0010EBE4 File Offset: 0x0010CDE4
		private void btnTablas_Click(object sender, EventArgs e)
		{
			this.btnUsuariosyPerfiles.BackColor = SystemColors.InactiveCaption;
			this.Parametros.BackColor = SystemColors.InactiveCaption;
			this.BtnServerConfig.BackColor = SystemColors.InactiveCaption;
			this.BtnAutoFactura.BackColor = SystemColors.InactiveCaption;
			this.btnTablas.BackColor = SystemColors.ActiveCaption;
			this.BtnLicencia.BackColor = SystemColors.InactiveCaption;
			this.btnEmail.BackColor = SystemColors.InactiveCaption;
			this.btnEmpresa.BackColor = SystemColors.InactiveCaption;
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			string query_conn = "Select a from H";
			SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(query_conn);
			bool flag = sqlDataReader.Read();
			if (flag)
			{
				string left = Conversions.ToString(sqlDataReader[0]);
				bool flag2 = Operators.CompareString(left, "0", false) == 0;
				if (flag2)
				{
					MyProject.Forms.frmProductos.Show();
				}
				bool flag3 = Operators.CompareString(left, "", false) == 0;
				if (flag3)
				{
					MyProject.Forms.frmProductos.Show();
				}
				bool flag4 = Operators.CompareString(left, "0", false) != 0 & Operators.CompareString(left, "", false) != 0;
				if (flag4)
				{
					object obj = "SE ELIMINARÁ EL PRODUCTO ALMACENADO UTLIZADO PARA REMPLAZAR EN CUENTAS Tendras que  almacenar una nuevo, Deseas continuar?";
					object value = 276;
					object obj2 = "ATENCIÓN!!!";
					object left2 = Interaction.MsgBox(RuntimeHelpers.GetObjectValue(obj), (MsgBoxStyle)Conversions.ToInteger(value), RuntimeHelpers.GetObjectValue(obj2));
					bool flag5 = Operators.ConditionalCompareObjectEqual(left2, MsgBoxResult.Yes, false);
					if (flag5)
					{
						this.PanelConfiguracion.Enabled = false;
						query_conn = "Update H Set a='' , b='' , c='', d='' , e=''";
						sqlQuery_Conn.execQuery_conn(query_conn);
						MyProject.Forms.frmProductos.Show();
					}
					else
					{
						bool flag6 = Operators.ConditionalCompareObjectEqual(left2, MsgBoxResult.No, false);
						if (flag6)
						{
							this.PanelConfiguracion.Enabled = true;
							MyProject.Forms.frmProductos.Close();
						}
					}
				}
			}
			sqlDataReader.Close();
		}

		// Token: 0x06001143 RID: 4419 RVA: 0x0010EDEC File Offset: 0x0010CFEC
		private void btnConfiguracion_Click(object sender, EventArgs e)
		{
			this.btnEliminarProductos.BackColor = SystemColors.ActiveCaption;
			this.btnEliminacionMasiva.BackColor = SystemColors.ActiveCaption;
			this.BtnModificar1Ticket.BackColor = SystemColors.ActiveCaption;
			this.BtnModificarTurnos.BackColor = SystemColors.ActiveCaption;
			this.BtnReportes.BackColor = SystemColors.ActiveCaption;
			this.btnPanico.BackColor = SystemColors.ActiveCaption;
			this.BtnBitacora.BackColor = SystemColors.ActiveCaption;
			this.btnConfiguracion.BackColor = SystemColors.InactiveCaption;
			this.BtnRespaldar.BackColor = SystemColors.ActiveCaption;
			this.btnEliminaYRemplaza.BackColor = SystemColors.ActiveCaption;
			this.btnRemplazarProductos.BackColor = SystemColors.ActiveCaption;
			this.btnReImprimirTickets.BackColor = SystemColors.ActiveCaption;
			this.PanelConfiguracion.Visible = true;
			this.PanelMenuModulo.Visible = false;
			this.PanelContenedorForms.Visible = false;
			this.Panel1.Visible = false;
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			SqlQuery sqlQuery = new SqlQuery();
			string text = "Delete from K where a is null and b is null and c is null";
			sqlQuery_Conn.execQuery_conn(text);
			text = "delete from chequespagos where folio in ( select folio from cheques where numcheque=0)";
			sqlQuery.execQuery(text);
			text = "delete from cheqdet where foliodet in ( select folio from cheques where numcheque=0)";
			sqlQuery.execQuery(text);
			text = "delete from cheques where numcheque=0";
			sqlQuery.execQuery(text);
			text = "Update Movtoscaja set pagodepropina=0 where pagodepropina is null";
			sqlQuery.execQuery(text);
			text = "delete from F";
			sqlQuery_Conn.execQuery_conn(text);
			text = "delete from FF";
			sqlQuery_Conn.execQuery_conn(text);
		}

		// Token: 0x06001144 RID: 4420 RVA: 0x0010EF68 File Offset: 0x0010D168
		private void AbrirFormEnPanel(object Formhijo)
		{
			bool flag = this.PanelContenedorForms.Controls.Count > 0;
			if (flag)
			{
				this.PanelContenedorForms.Controls.RemoveAt(0);
			}
			Form form = Formhijo as Form;
			form.TopLevel = false;
			form.FormBorderStyle = FormBorderStyle.None;
			form.Dock = DockStyle.Fill;
			this.PanelContenedorForms.Controls.Add(form);
			this.PanelContenedorForms.Tag = form;
			form.Show();
		}

		// Token: 0x06001145 RID: 4421 RVA: 0x0010EFE4 File Offset: 0x0010D1E4
		private void Button1_Click(object sender, EventArgs e)
		{
			this.PanelContenedorForms.Controls.Clear();
			this.btnEliminarProductos.BackColor = SystemColors.ActiveCaption;
			this.btnEliminacionMasiva.BackColor = SystemColors.ActiveCaption;
			this.BtnModificar1Ticket.BackColor = SystemColors.ActiveCaption;
			this.BtnModificarTurnos.BackColor = SystemColors.ActiveCaption;
			this.BtnReportes.BackColor = SystemColors.ActiveCaption;
			this.btnPanico.BackColor = SystemColors.ActiveCaption;
			this.BtnBitacora.BackColor = SystemColors.ActiveCaption;
			this.btnConfiguracion.BackColor = SystemColors.ActiveCaption;
			this.BtnRespaldar.BackColor = SystemColors.ActiveCaption;
			this.btnEliminaYRemplaza.BackColor = SystemColors.ActiveCaption;
			this.btnReImprimirTickets.BackColor = SystemColors.ActiveCaption;
			this.btnEmpresa.BackColor = SystemColors.ActiveCaption;
			this.PanelConfiguracion.Visible = false;
			this.PanelContenedorForms.Visible = true;
			this.PanelMenuModulo.Visible = true;
		}

		// Token: 0x06001146 RID: 4422 RVA: 0x0010F0F8 File Offset: 0x0010D2F8
		private void BtnRespaldar_Click(object sender, EventArgs e)
		{
			this.btnEliminarProductos.BackColor = SystemColors.ActiveCaption;
			this.btnEliminacionMasiva.BackColor = SystemColors.ActiveCaption;
			this.BtnModificar1Ticket.BackColor = SystemColors.ActiveCaption;
			this.BtnModificarTurnos.BackColor = SystemColors.ActiveCaption;
			this.BtnReportes.BackColor = SystemColors.ActiveCaption;
			this.btnPanico.BackColor = SystemColors.ActiveCaption;
			this.BtnBitacora.BackColor = SystemColors.ActiveCaption;
			this.btnConfiguracion.BackColor = SystemColors.ActiveCaption;
			this.BtnRespaldar.BackColor = SystemColors.InactiveCaption;
			this.btnEliminaYRemplaza.BackColor = SystemColors.ActiveCaption;
			this.btnRemplazarProductos.BackColor = SystemColors.ActiveCaption;
			this.btnReImprimirTickets.BackColor = SystemColors.ActiveCaption;
			this.PanelContenedorForms.Visible = false;
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			SqlQuery sqlQuery = new SqlQuery();
			string text = "Delete from K where a is null and b is null and c is null";
			sqlQuery_Conn.execQuery_conn(text);
			text = "delete from chequespagos where folio in ( select folio from cheques where numcheque=0)";
			sqlQuery.execQuery(text);
			text = "delete from cheqdet where foliodet in ( select folio from cheques where numcheque=0)";
			sqlQuery.execQuery(text);
			text = "delete from cheques where numcheque=0";
			sqlQuery.execQuery(text);
			text = "Update Movtoscaja set pagodepropina=0 where pagodepropina is null";
			sqlQuery.execQuery(text);
			text = "delete from F";
			sqlQuery_Conn.execQuery_conn(text);
			text = "delete from FF";
			sqlQuery_Conn.execQuery_conn(text);
			this.Panel1.Visible = false;
			MyProject.Forms.FormRespaldoSQL.MdiParent = this;
			MyProject.Forms.FormRespaldoSQL.Show();
		}

		// Token: 0x06001147 RID: 4423 RVA: 0x000036D5 File Offset: 0x000018D5
		private void btnEliminarProductos_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x06001148 RID: 4424 RVA: 0x000036D5 File Offset: 0x000018D5
		private void BtnCargarEventos_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x06001149 RID: 4425 RVA: 0x0010F27B File Offset: 0x0010D47B
		private void BtnCambiarPassword_Click(object sender, EventArgs e)
		{
			this.PanelContenedorForms.Visible = false;
			this.Panel1.Visible = false;
		}

		// Token: 0x0600114A RID: 4426 RVA: 0x000036D5 File Offset: 0x000018D5
		private void BtnModificarTurnos_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x0600114B RID: 4427 RVA: 0x000036D5 File Offset: 0x000018D5
		private void BtnBitacora_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x0600114C RID: 4428 RVA: 0x0010F298 File Offset: 0x0010D498
		private void BtnBitacora_Click_1(object sender, EventArgs e)
		{
			this.PanelContenedorForms.Controls.Clear();
			this.btnEliminarProductos.BackColor = SystemColors.ActiveCaption;
			this.btnEliminacionMasiva.BackColor = SystemColors.ActiveCaption;
			this.BtnModificar1Ticket.BackColor = SystemColors.ActiveCaption;
			this.BtnModificarTurnos.BackColor = SystemColors.ActiveCaption;
			this.BtnReportes.BackColor = SystemColors.ActiveCaption;
			this.btnPanico.BackColor = SystemColors.ActiveCaption;
			this.BtnBitacora.BackColor = SystemColors.InactiveCaption;
			this.btnConfiguracion.BackColor = SystemColors.ActiveCaption;
			this.BtnRespaldar.BackColor = SystemColors.ActiveCaption;
			this.btnEliminaYRemplaza.BackColor = SystemColors.ActiveCaption;
			this.btnRemplazarProductos.BackColor = SystemColors.ActiveCaption;
			this.btnReImprimirTickets.BackColor = SystemColors.ActiveCaption;
			this.PanelContenedorForms.Visible = true;
			this.Panel1.Visible = true;
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			SqlQuery sqlQuery = new SqlQuery();
			string text = "Delete from K where a is null and b is null and c is null";
			sqlQuery_Conn.execQuery_conn(text);
			text = "delete from chequespagos where folio in ( select folio from cheques where numcheque=0)";
			sqlQuery.execQuery(text);
			text = "delete from cheqdet where foliodet in ( select folio from cheques where numcheque=0)";
			sqlQuery.execQuery(text);
			text = "delete from cheques where numcheque=0";
			sqlQuery.execQuery(text);
			text = "Update Movtoscaja set pagodepropina=0 where pagodepropina is null";
			sqlQuery.execQuery(text);
			text = "delete from F";
			sqlQuery_Conn.execQuery_conn(text);
			text = "delete from FF";
			sqlQuery_Conn.execQuery_conn(text);
			this.AbrirFormEnPanel(new FrmBitacora());
		}

		// Token: 0x0600114D RID: 4429 RVA: 0x0010F418 File Offset: 0x0010D618
		private void BtnAutoFactura_Click(object sender, EventArgs e)
		{
			this.btnUsuariosyPerfiles.BackColor = SystemColors.InactiveCaption;
			this.Parametros.BackColor = SystemColors.InactiveCaption;
			this.BtnServerConfig.BackColor = SystemColors.InactiveCaption;
			this.BtnAutoFactura.BackColor = SystemColors.ActiveCaption;
			this.btnTablas.BackColor = SystemColors.InactiveCaption;
			this.BtnLicencia.BackColor = SystemColors.InactiveCaption;
			this.btnEmail.BackColor = SystemColors.InactiveCaption;
			this.btnEmpresa.BackColor = SystemColors.InactiveCaption;
			this.PanelContenedorForms.Visible = false;
			this.Panel1.Visible = false;
			MyProject.Forms.frmAutoFactura.MdiParent = this;
			MyProject.Forms.frmAutoFactura.Show();
		}

		// Token: 0x0600114E RID: 4430 RVA: 0x0010F4EC File Offset: 0x0010D6EC
		private void btnPanico_Click(object sender, EventArgs e)
		{
			this.btnEliminarProductos.BackColor = SystemColors.ActiveCaption;
			this.btnEliminacionMasiva.BackColor = SystemColors.ActiveCaption;
			this.BtnModificar1Ticket.BackColor = SystemColors.ActiveCaption;
			this.BtnModificarTurnos.BackColor = SystemColors.ActiveCaption;
			this.BtnReportes.BackColor = SystemColors.ActiveCaption;
			this.btnPanico.BackColor = SystemColors.InactiveCaption;
			this.BtnBitacora.BackColor = SystemColors.ActiveCaption;
			this.btnConfiguracion.BackColor = SystemColors.ActiveCaption;
			this.BtnRespaldar.BackColor = SystemColors.ActiveCaption;
			this.btnEliminaYRemplaza.BackColor = SystemColors.ActiveCaption;
			this.btnRemplazarProductos.BackColor = SystemColors.ActiveCaption;
			this.btnReImprimirTickets.BackColor = SystemColors.ActiveCaption;
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			SqlQuery sqlQuery = new SqlQuery();
			string text = "Delete from K where a is null and b is null and c is null";
			sqlQuery_Conn.execQuery_conn(text);
			text = "Update Movtoscaja set pagodepropina=0 where pagodepropina is null";
			sqlQuery.execQuery(text);
			text = "delete from chequespagos where folio in ( select folio from cheques where numcheque=0)";
			sqlQuery.execQuery(text);
			text = "delete from cheqdet where foliodet in ( select folio from cheques where numcheque=0)";
			sqlQuery.execQuery(text);
			text = "delete from cheques where numcheque=0";
			sqlQuery.execQuery(text);
			text = "delete from F";
			sqlQuery_Conn.execQuery_conn(text);
			text = "delete from FF";
			sqlQuery_Conn.execQuery_conn(text);
			this.PanelContenedorForms.Visible = false;
			this.Panel1.Visible = false;
			MyProject.Forms.FrmAlertaDePanico.MdiParent = this;
			MyProject.Forms.FrmAlertaDePanico.Show();
		}

		// Token: 0x0600114F RID: 4431 RVA: 0x0010F670 File Offset: 0x0010D870
		private void BtnReportes_Click(object sender, EventArgs e)
		{
			this.PanelContenedorForms.Controls.Clear();
			this.btnEliminarProductos.BackColor = SystemColors.ActiveCaption;
			this.btnEliminacionMasiva.BackColor = SystemColors.ActiveCaption;
			this.BtnModificar1Ticket.BackColor = SystemColors.ActiveCaption;
			this.BtnModificarTurnos.BackColor = SystemColors.ActiveCaption;
			this.BtnReportes.BackColor = SystemColors.InactiveCaption;
			this.btnPanico.BackColor = SystemColors.ActiveCaption;
			this.BtnBitacora.BackColor = SystemColors.ActiveCaption;
			this.btnConfiguracion.BackColor = SystemColors.ActiveCaption;
			this.BtnRespaldar.BackColor = SystemColors.ActiveCaption;
			this.btnEliminaYRemplaza.BackColor = SystemColors.ActiveCaption;
			this.btnRemplazarProductos.BackColor = SystemColors.ActiveCaption;
			this.btnReImprimirTickets.BackColor = SystemColors.ActiveCaption;
			this.PanelContenedorForms.Visible = true;
			this.Panel1.Visible = true;
			this.AbrirFormEnPanel(new frmReportes());
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			SqlQuery sqlQuery = new SqlQuery();
			string text = "Delete from K where a is null and b is null and c is null";
			sqlQuery_Conn.execQuery_conn(text);
			text = "delete from chequespagos where folio in ( select folio from cheques where numcheque=0)";
			sqlQuery.execQuery(text);
			text = "delete from cheqdet where foliodet in ( select folio from cheques where numcheque=0)";
			sqlQuery.execQuery(text);
			text = "delete from cheques where numcheque=0";
			sqlQuery.execQuery(text);
			text = "Update Movtoscaja set pagodepropina=0 where pagodepropina is null";
			sqlQuery.execQuery(text);
			text = "delete from F";
			sqlQuery_Conn.execQuery_conn(text);
		}

		// Token: 0x06001150 RID: 4432 RVA: 0x0010F7E4 File Offset: 0x0010D9E4
		private void Parametros_Click(object sender, EventArgs e)
		{
			this.btnUsuariosyPerfiles.BackColor = SystemColors.InactiveCaption;
			this.Parametros.BackColor = SystemColors.ActiveCaption;
			this.BtnServerConfig.BackColor = SystemColors.InactiveCaption;
			this.BtnAutoFactura.BackColor = SystemColors.InactiveCaption;
			this.btnTablas.BackColor = SystemColors.InactiveCaption;
			this.BtnLicencia.BackColor = SystemColors.InactiveCaption;
			this.btnEmail.BackColor = SystemColors.InactiveCaption;
			this.btnEmpresa.BackColor = SystemColors.InactiveCaption;
			this.PanelContenedorForms.Visible = false;
			this.Panel1.Visible = false;
			MyProject.Forms.frmParametros.MdiParent = this;
			MyProject.Forms.frmParametros.Show();
		}

		// Token: 0x06001151 RID: 4433 RVA: 0x0010F8B8 File Offset: 0x0010DAB8
		private void btnUsuariosyPerfiles_Click(object sender, EventArgs e)
		{
			this.btnUsuariosyPerfiles.BackColor = SystemColors.ActiveCaption;
			this.Parametros.BackColor = SystemColors.InactiveCaption;
			this.BtnServerConfig.BackColor = SystemColors.InactiveCaption;
			this.BtnAutoFactura.BackColor = SystemColors.InactiveCaption;
			this.btnTablas.BackColor = SystemColors.InactiveCaption;
			this.BtnLicencia.BackColor = SystemColors.InactiveCaption;
			this.btnEmail.BackColor = SystemColors.InactiveCaption;
			this.btnEmpresa.BackColor = SystemColors.InactiveCaption;
			this.PanelContenedorForms.Visible = false;
			this.Panel1.Visible = false;
			MyProject.Forms.FrmUsuariosPerfiles.MdiParent = this;
			MyProject.Forms.FrmUsuariosPerfiles.Show();
		}

		// Token: 0x06001152 RID: 4434 RVA: 0x0010F98C File Offset: 0x0010DB8C
		private void btnRemplazarProductos_Click(object sender, EventArgs e)
		{
			this.PanelContenedorForms.Controls.Clear();
			this.AbrirFormEnPanel(new FrmRemplazarProductos());
			this.btnEliminarProductos.BackColor = SystemColors.ActiveCaption;
			this.btnEliminacionMasiva.BackColor = SystemColors.ActiveCaption;
			this.BtnModificar1Ticket.BackColor = SystemColors.ActiveCaption;
			this.BtnModificarTurnos.BackColor = SystemColors.ActiveCaption;
			this.BtnReportes.BackColor = SystemColors.ActiveCaption;
			this.btnPanico.BackColor = SystemColors.ActiveCaption;
			this.BtnBitacora.BackColor = SystemColors.ActiveCaption;
			this.btnConfiguracion.BackColor = SystemColors.ActiveCaption;
			this.BtnRespaldar.BackColor = SystemColors.ActiveCaption;
			this.btnEliminaYRemplaza.BackColor = SystemColors.ActiveCaption;
			this.btnRemplazarProductos.BackColor = SystemColors.InactiveCaption;
			this.btnReImprimirTickets.BackColor = SystemColors.ActiveCaption;
			this.PanelContenedorForms.Visible = true;
			this.Panel1.Visible = true;
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			SqlQuery sqlQuery = new SqlQuery();
			string text = "delete from F";
			sqlQuery_Conn.execQuery_conn(text);
			text = "delete from FF";
			sqlQuery_Conn.execQuery_conn(text);
			text = "Update Movtoscaja Set pagodepropina=0 where pagodepropina Is null";
			sqlQuery.execQuery(text);
			text = "delete from chequespagos where folio in ( select folio from cheques where numcheque=0)";
			sqlQuery.execQuery(text);
			text = "delete from cheqdet where foliodet in ( select folio from cheques where numcheque=0)";
			sqlQuery.execQuery(text);
			text = "delete from cheques where numcheque=0";
			sqlQuery.execQuery(text);
		}

		// Token: 0x06001153 RID: 4435 RVA: 0x0010FB00 File Offset: 0x0010DD00
		private void BtnModificar1Ticket_Click_1(object sender, EventArgs e)
		{
			this.PanelContenedorForms.Controls.Clear();
			this.btnEliminarProductos.BackColor = SystemColors.ActiveCaption;
			this.btnEliminacionMasiva.BackColor = SystemColors.ActiveCaption;
			this.BtnModificar1Ticket.BackColor = SystemColors.InactiveCaption;
			this.BtnModificarTurnos.BackColor = SystemColors.ActiveCaption;
			this.BtnReportes.BackColor = SystemColors.ActiveCaption;
			this.btnPanico.BackColor = SystemColors.ActiveCaption;
			this.BtnBitacora.BackColor = SystemColors.ActiveCaption;
			this.btnConfiguracion.BackColor = SystemColors.ActiveCaption;
			this.BtnRespaldar.BackColor = SystemColors.ActiveCaption;
			this.btnEliminaYRemplaza.BackColor = SystemColors.ActiveCaption;
			this.btnRemplazarProductos.BackColor = SystemColors.ActiveCaption;
			this.btnReImprimirTickets.BackColor = SystemColors.ActiveCaption;
			this.AbrirFormEnPanel(new FormModificarTicket());
			this.PanelContenedorForms.Visible = true;
			this.Panel1.Visible = true;
			SqlQuery sqlQuery = new SqlQuery();
			string text = "Update Movtoscaja Set pagodepropina=0 where pagodepropina Is null";
			sqlQuery.execQuery(text);
			text = "delete from chequespagos where folio in ( select folio from cheques where numcheque=0)";
			sqlQuery.execQuery(text);
			text = "delete from cheqdet where foliodet in ( select folio from cheques where numcheque=0)";
			sqlQuery.execQuery(text);
			text = "delete from cheques where numcheque=0";
			sqlQuery.execQuery(text);
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			text = "delete from F";
			sqlQuery_Conn.execQuery_conn(text);
		}

		// Token: 0x06001154 RID: 4436 RVA: 0x0010FC64 File Offset: 0x0010DE64
		private void btnEliminacionMasiva_Click_1(object sender, EventArgs e)
		{
			SqlQuery sqlQuery = new SqlQuery();
			this.PanelContenedorForms.Controls.Clear();
			this.btnEliminarProductos.BackColor = SystemColors.ActiveCaption;
			this.btnEliminacionMasiva.BackColor = SystemColors.InactiveCaption;
			this.BtnModificar1Ticket.BackColor = SystemColors.ActiveCaption;
			this.BtnModificarTurnos.BackColor = SystemColors.ActiveCaption;
			this.BtnReportes.BackColor = SystemColors.ActiveCaption;
			this.btnPanico.BackColor = SystemColors.ActiveCaption;
			this.BtnBitacora.BackColor = SystemColors.ActiveCaption;
			this.btnConfiguracion.BackColor = SystemColors.ActiveCaption;
			this.BtnRespaldar.BackColor = SystemColors.ActiveCaption;
			this.btnEliminaYRemplaza.BackColor = SystemColors.ActiveCaption;
			this.btnRemplazarProductos.BackColor = SystemColors.ActiveCaption;
			this.btnReImprimirTickets.BackColor = SystemColors.ActiveCaption;
			this.AbrirFormEnPanel(new frmEMPF());
			this.PanelContenedorForms.Visible = true;
			this.Panel1.Visible = true;
			string text = "Update Movtoscaja Set pagodepropina=0 where pagodepropina Is null";
			sqlQuery.execQuery(text);
			text = "delete from chequespagos where folio in ( select folio from cheques where numcheque=0)";
			sqlQuery.execQuery(text);
			text = "delete from cheqdet where foliodet in ( select folio from cheques where numcheque=0)";
			sqlQuery.execQuery(text);
			text = "delete from cheques where numcheque=0";
			sqlQuery.execQuery(text);
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			text = "delete from F";
			sqlQuery_Conn.execQuery_conn(text);
			text = "delete from FF";
			sqlQuery_Conn.execQuery_conn(text);
		}

		// Token: 0x06001155 RID: 4437 RVA: 0x0010FDD8 File Offset: 0x0010DFD8
		private void btnEliminarProductos_Click_1(object sender, EventArgs e)
		{
			this.PanelContenedorForms.Controls.Clear();
			this.btnEliminarProductos.BackColor = SystemColors.InactiveCaption;
			this.btnEliminacionMasiva.BackColor = SystemColors.ActiveCaption;
			this.BtnModificar1Ticket.BackColor = SystemColors.ActiveCaption;
			this.BtnModificarTurnos.BackColor = SystemColors.ActiveCaption;
			this.BtnReportes.BackColor = SystemColors.ActiveCaption;
			this.btnPanico.BackColor = SystemColors.ActiveCaption;
			this.BtnBitacora.BackColor = SystemColors.ActiveCaption;
			this.btnConfiguracion.BackColor = SystemColors.ActiveCaption;
			this.BtnRespaldar.BackColor = SystemColors.ActiveCaption;
			this.btnEliminaYRemplaza.BackColor = SystemColors.ActiveCaption;
			this.btnRemplazarProductos.BackColor = SystemColors.ActiveCaption;
			this.btnReImprimirTickets.BackColor = SystemColors.ActiveCaption;
			this.PanelContenedorForms.Visible = true;
			this.Panel1.Visible = true;
			SqlQuery sqlQuery = new SqlQuery();
			string text = "Update Movtoscaja set pagodepropina=0 where pagodepropina is null";
			sqlQuery.execQuery(text);
			text = "delete from chequespagos where folio in ( select folio from cheques where numcheque=0)";
			sqlQuery.execQuery(text);
			text = "delete from cheqdet where foliodet in ( select folio from cheques where numcheque=0)";
			sqlQuery.execQuery(text);
			text = "delete from cheques where numcheque=0";
			sqlQuery.execQuery(text);
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			text = "Select Top 1 a from FF";
			SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text);
			bool hasRows = sqlDataReader.HasRows;
			if (hasRows)
			{
				text = "delete from FF";
				sqlQuery_Conn.execQuery_conn(text);
			}
			text = "Select Top 1 a from F";
			sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text);
			bool hasRows2 = sqlDataReader.HasRows;
			if (hasRows2)
			{
				text = "delete from F";
				sqlQuery_Conn.execQuery_conn(text);
			}
			this.AbrirFormEnPanel(new frmEliminarProducto());
		}

		// Token: 0x06001156 RID: 4438 RVA: 0x0010FF8C File Offset: 0x0010E18C
		private void BtnModificarTurnos_Click_1(object sender, EventArgs e)
		{
			this.PanelContenedorForms.Controls.Clear();
			this.btnEliminarProductos.BackColor = SystemColors.ActiveCaption;
			this.btnEliminacionMasiva.BackColor = SystemColors.ActiveCaption;
			this.BtnModificar1Ticket.BackColor = SystemColors.ActiveCaption;
			this.BtnModificarTurnos.BackColor = SystemColors.InactiveCaption;
			this.BtnReportes.BackColor = SystemColors.ActiveCaption;
			this.btnPanico.BackColor = SystemColors.ActiveCaption;
			this.BtnBitacora.BackColor = SystemColors.ActiveCaption;
			this.btnConfiguracion.BackColor = SystemColors.ActiveCaption;
			this.BtnRespaldar.BackColor = SystemColors.ActiveCaption;
			this.btnEliminaYRemplaza.BackColor = SystemColors.ActiveCaption;
			this.btnRemplazarProductos.BackColor = SystemColors.ActiveCaption;
			this.btnReImprimirTickets.BackColor = SystemColors.ActiveCaption;
			this.PanelContenedorForms.Visible = true;
			this.Panel1.Visible = true;
			SqlQuery sqlQuery = new SqlQuery();
			string text = "Update Movtoscaja set pagodepropina=0 where pagodepropina is null";
			sqlQuery.execQuery(text);
			text = "delete from chequespagos where folio in ( select folio from cheques where numcheque=0)";
			sqlQuery.execQuery(text);
			text = "delete from cheqdet where foliodet in ( select folio from cheques where numcheque=0)";
			sqlQuery.execQuery(text);
			text = "delete from cheques where numcheque=0";
			sqlQuery.execQuery(text);
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			text = "delete from F";
			sqlQuery_Conn.execQuery_conn(text);
			text = "delete from FF";
			sqlQuery_Conn.execQuery_conn(text);
			this.AbrirFormEnPanel(new frmEditarTurnos());
		}

		// Token: 0x06001157 RID: 4439 RVA: 0x00110100 File Offset: 0x0010E300
		private void btnEliminaYRemplaza_Click(object sender, EventArgs e)
		{
			this.PanelContenedorForms.Controls.Clear();
			this.btnEliminarProductos.BackColor = SystemColors.ActiveCaption;
			this.btnEliminacionMasiva.BackColor = SystemColors.ActiveCaption;
			this.BtnModificar1Ticket.BackColor = SystemColors.ActiveCaption;
			this.BtnModificarTurnos.BackColor = SystemColors.ActiveCaption;
			this.BtnReportes.BackColor = SystemColors.ActiveCaption;
			this.btnPanico.BackColor = SystemColors.ActiveCaption;
			this.BtnBitacora.BackColor = SystemColors.ActiveCaption;
			this.btnConfiguracion.BackColor = SystemColors.ActiveCaption;
			this.BtnRespaldar.BackColor = SystemColors.ActiveCaption;
			this.btnEliminaYRemplaza.BackColor = SystemColors.InactiveCaption;
			this.btnRemplazarProductos.BackColor = SystemColors.ActiveCaption;
			this.btnReImprimirTickets.BackColor = SystemColors.ActiveCaption;
			this.PanelContenedorForms.Visible = true;
			this.Panel1.Visible = true;
			SqlQuery sqlQuery = new SqlQuery();
			string text = "Update Movtoscaja set pagodepropina=0 where pagodepropina is null";
			sqlQuery.execQuery(text);
			text = "delete from chequespagos where folio in ( select folio from cheques where numcheque=0)";
			sqlQuery.execQuery(text);
			text = "delete from cheqdet where foliodet in ( select folio from cheques where numcheque=0)";
			sqlQuery.execQuery(text);
			text = "delete from cheques where numcheque=0";
			sqlQuery.execQuery(text);
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			text = "delete from F";
			sqlQuery_Conn.execQuery_conn(text);
			text = "delete from FF";
			sqlQuery_Conn.execQuery_conn(text);
			this.AbrirFormEnPanel(new frmEliminar1Producto());
		}

		// Token: 0x06001158 RID: 4440 RVA: 0x00110274 File Offset: 0x0010E474
		private void Button2_Click(object sender, EventArgs e)
		{
			this.btnUsuariosyPerfiles.BackColor = SystemColors.InactiveCaption;
			this.Parametros.BackColor = SystemColors.InactiveCaption;
			this.BtnServerConfig.BackColor = SystemColors.InactiveCaption;
			this.BtnAutoFactura.BackColor = SystemColors.InactiveCaption;
			this.btnTablas.BackColor = SystemColors.InactiveCaption;
			this.BtnLicencia.BackColor = SystemColors.InactiveCaption;
			this.btnEmail.BackColor = SystemColors.ActiveCaption;
			this.btnEmpresa.BackColor = SystemColors.InactiveCaption;
			this.PanelContenedorForms.Visible = false;
			this.Panel1.Visible = false;
			MyProject.Forms.frmEmail.MdiParent = this;
			MyProject.Forms.frmEmail.Show();
		}

		// Token: 0x06001159 RID: 4441 RVA: 0x00110348 File Offset: 0x0010E548
		private void btnUpdater_Click(object sender, EventArgs e)
		{
			this.btnUsuariosyPerfiles.BackColor = SystemColors.InactiveCaption;
			this.Parametros.BackColor = SystemColors.InactiveCaption;
			this.BtnServerConfig.BackColor = SystemColors.InactiveCaption;
			this.BtnAutoFactura.BackColor = SystemColors.InactiveCaption;
			this.btnTablas.BackColor = SystemColors.InactiveCaption;
			this.BtnLicencia.BackColor = SystemColors.InactiveCaption;
			this.btnEmail.BackColor = SystemColors.ActiveCaption;
			this.PanelContenedorForms.Visible = false;
			this.Panel1.Visible = false;
			MyProject.Forms.frmAutoUpdate.MdiParent = this;
			MyProject.Forms.frmAutoUpdate.Show();
		}

		// Token: 0x0600115A RID: 4442 RVA: 0x00110408 File Offset: 0x0010E608
		private void btnReImprimirTickets_Click(object sender, EventArgs e)
		{
			this.PanelContenedorForms.Controls.Clear();
			this.btnEliminarProductos.BackColor = SystemColors.ActiveCaption;
			this.btnEliminacionMasiva.BackColor = SystemColors.ActiveCaption;
			this.BtnModificar1Ticket.BackColor = SystemColors.ActiveCaption;
			this.BtnModificarTurnos.BackColor = SystemColors.ActiveCaption;
			this.BtnReportes.BackColor = SystemColors.ActiveCaption;
			this.btnPanico.BackColor = SystemColors.ActiveCaption;
			this.BtnBitacora.BackColor = SystemColors.ActiveCaption;
			this.btnConfiguracion.BackColor = SystemColors.ActiveCaption;
			this.BtnRespaldar.BackColor = SystemColors.ActiveCaption;
			this.btnEliminaYRemplaza.BackColor = SystemColors.ActiveCaption;
			this.btnRemplazarProductos.BackColor = SystemColors.ActiveCaption;
			this.btnReImprimirTickets.BackColor = SystemColors.InactiveCaption;
			this.PanelContenedorForms.Visible = true;
			this.Panel1.Visible = true;
			SqlQuery sqlQuery = new SqlQuery();
			string text = "Update Movtoscaja set pagodepropina=0 where pagodepropina is null";
			sqlQuery.execQuery(text);
			text = "delete from chequespagos where folio in ( select folio from cheques where numcheque=0)";
			sqlQuery.execQuery(text);
			text = "delete from cheqdet where foliodet in ( select folio from cheques where numcheque=0)";
			sqlQuery.execQuery(text);
			text = "delete from cheques where numcheque=0";
			sqlQuery.execQuery(text);
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			text = "delete from F";
			sqlQuery_Conn.execQuery_conn(text);
			text = "delete from FF";
			sqlQuery_Conn.execQuery_conn(text);
			this.AbrirFormEnPanel(new frmImprimir_Tickets());
		}

		// Token: 0x0600115B RID: 4443 RVA: 0x0011057C File Offset: 0x0010E77C
		private void btnEmpresa_Click(object sender, EventArgs e)
		{
			this.btnUsuariosyPerfiles.BackColor = SystemColors.InactiveCaption;
			this.Parametros.BackColor = SystemColors.InactiveCaption;
			this.BtnServerConfig.BackColor = SystemColors.InactiveCaption;
			this.BtnAutoFactura.BackColor = SystemColors.InactiveCaption;
			this.btnTablas.BackColor = SystemColors.InactiveCaption;
			this.BtnLicencia.BackColor = SystemColors.InactiveCaption;
			this.btnEmail.BackColor = SystemColors.InactiveCaption;
			this.btnEmpresa.BackColor = SystemColors.ActiveCaption;
			this.PanelContenedorForms.Visible = false;
			this.Panel1.Visible = false;
			MyProject.Forms.frmDatosEmpresa.MdiParent = this;
			MyProject.Forms.frmDatosEmpresa.Show();
		}

		// Token: 0x0600115C RID: 4444 RVA: 0x00110650 File Offset: 0x0010E850
		private void main_FormClosing(object sender, FormClosingEventArgs e)
		{
			bool flag = this.keyPressAltF4;
			if (flag)
			{
				this.keyPressAltF4 = false;
				e.Cancel = true;
			}
		}

		// Token: 0x0600115D RID: 4445 RVA: 0x0011067C File Offset: 0x0010E87C
		private void main_KeyUp(object sender, KeyEventArgs e)
		{
			this.keyPressAltF4 = false;
			bool alt = e.Alt;
			if (alt)
			{
				bool flag = e.KeyCode == Keys.F4;
				if (flag)
				{
					e.Handled = true;
					e = null;
					this.keyPressAltF4 = true;
				}
			}
		}

		// Token: 0x0600115E RID: 4446 RVA: 0x000036D5 File Offset: 0x000018D5
		private void ToolTip1_Popup(object sender, PopupEventArgs e)
		{
		}

		// Token: 0x0600115F RID: 4447 RVA: 0x000036D5 File Offset: 0x000018D5
		private void BtnCambiarPassword_Click_1(object sender, EventArgs e)
		{
		}

		// Token: 0x17000704 RID: 1796
		// (get) Token: 0x06001162 RID: 4450 RVA: 0x0011431B File Offset: 0x0011251B
		// (set) Token: 0x06001163 RID: 4451 RVA: 0x00114325 File Offset: 0x00112525
		internal virtual MenuStrip mainMenu { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000705 RID: 1797
		// (get) Token: 0x06001164 RID: 4452 RVA: 0x0011432E File Offset: 0x0011252E
		// (set) Token: 0x06001165 RID: 4453 RVA: 0x00114338 File Offset: 0x00112538
		internal virtual ToolStripMenuItem ConfiguracionToolStripMenuItem
		{
			[CompilerGenerated]
			get
			{
				return this._ConfiguracionToolStripMenuItem;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.ConfiguracionToolStripMenuItem_Click);
				ToolStripMenuItem configuracionToolStripMenuItem = this._ConfiguracionToolStripMenuItem;
				if (configuracionToolStripMenuItem != null)
				{
					configuracionToolStripMenuItem.Click -= value2;
				}
				this._ConfiguracionToolStripMenuItem = value;
				configuracionToolStripMenuItem = this._ConfiguracionToolStripMenuItem;
				if (configuracionToolStripMenuItem != null)
				{
					configuracionToolStripMenuItem.Click += value2;
				}
			}
		}

		// Token: 0x17000706 RID: 1798
		// (get) Token: 0x06001166 RID: 4454 RVA: 0x0011437B File Offset: 0x0011257B
		// (set) Token: 0x06001167 RID: 4455 RVA: 0x00114388 File Offset: 0x00112588
		internal virtual ToolStripMenuItem ServidorToolStripMenuItem
		{
			[CompilerGenerated]
			get
			{
				return this._ServidorToolStripMenuItem;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.ServidorToolStripMenuItem_Click);
				ToolStripMenuItem servidorToolStripMenuItem = this._ServidorToolStripMenuItem;
				if (servidorToolStripMenuItem != null)
				{
					servidorToolStripMenuItem.Click -= value2;
				}
				this._ServidorToolStripMenuItem = value;
				servidorToolStripMenuItem = this._ServidorToolStripMenuItem;
				if (servidorToolStripMenuItem != null)
				{
					servidorToolStripMenuItem.Click += value2;
				}
			}
		}

		// Token: 0x17000707 RID: 1799
		// (get) Token: 0x06001168 RID: 4456 RVA: 0x001143CB File Offset: 0x001125CB
		// (set) Token: 0x06001169 RID: 4457 RVA: 0x001143D5 File Offset: 0x001125D5
		internal virtual Panel PanelMenuModulo { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000708 RID: 1800
		// (get) Token: 0x0600116A RID: 4458 RVA: 0x001143DE File Offset: 0x001125DE
		// (set) Token: 0x0600116B RID: 4459 RVA: 0x001143E8 File Offset: 0x001125E8
		internal virtual Button BtnRespaldar
		{
			[CompilerGenerated]
			get
			{
				return this._BtnRespaldar;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.BtnRespaldar_Click);
				Button btnRespaldar = this._BtnRespaldar;
				if (btnRespaldar != null)
				{
					btnRespaldar.Click -= value2;
				}
				this._BtnRespaldar = value;
				btnRespaldar = this._BtnRespaldar;
				if (btnRespaldar != null)
				{
					btnRespaldar.Click += value2;
				}
			}
		}

		// Token: 0x17000709 RID: 1801
		// (get) Token: 0x0600116C RID: 4460 RVA: 0x0011442B File Offset: 0x0011262B
		// (set) Token: 0x0600116D RID: 4461 RVA: 0x00114438 File Offset: 0x00112638
		internal virtual Button btnSalir
		{
			[CompilerGenerated]
			get
			{
				return this._btnSalir;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.btnSalir_Click);
				Button btnSalir = this._btnSalir;
				if (btnSalir != null)
				{
					btnSalir.Click -= value2;
				}
				this._btnSalir = value;
				btnSalir = this._btnSalir;
				if (btnSalir != null)
				{
					btnSalir.Click += value2;
				}
			}
		}

		// Token: 0x1700070A RID: 1802
		// (get) Token: 0x0600116E RID: 4462 RVA: 0x0011447B File Offset: 0x0011267B
		// (set) Token: 0x0600116F RID: 4463 RVA: 0x00114485 File Offset: 0x00112685
		internal virtual Panel PanelConfiguracion { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700070B RID: 1803
		// (get) Token: 0x06001170 RID: 4464 RVA: 0x0011448E File Offset: 0x0011268E
		// (set) Token: 0x06001171 RID: 4465 RVA: 0x00114498 File Offset: 0x00112698
		internal virtual Button btnConfiguracion
		{
			[CompilerGenerated]
			get
			{
				return this._btnConfiguracion;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.btnConfiguracion_Click);
				Button btnConfiguracion = this._btnConfiguracion;
				if (btnConfiguracion != null)
				{
					btnConfiguracion.Click -= value2;
				}
				this._btnConfiguracion = value;
				btnConfiguracion = this._btnConfiguracion;
				if (btnConfiguracion != null)
				{
					btnConfiguracion.Click += value2;
				}
			}
		}

		// Token: 0x1700070C RID: 1804
		// (get) Token: 0x06001172 RID: 4466 RVA: 0x001144DB File Offset: 0x001126DB
		// (set) Token: 0x06001173 RID: 4467 RVA: 0x001144E8 File Offset: 0x001126E8
		internal virtual Button BtnServerConfig
		{
			[CompilerGenerated]
			get
			{
				return this._BtnServerConfig;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.BtnServerConfig_Click);
				Button btnServerConfig = this._BtnServerConfig;
				if (btnServerConfig != null)
				{
					btnServerConfig.Click -= value2;
				}
				this._BtnServerConfig = value;
				btnServerConfig = this._BtnServerConfig;
				if (btnServerConfig != null)
				{
					btnServerConfig.Click += value2;
				}
			}
		}

		// Token: 0x1700070D RID: 1805
		// (get) Token: 0x06001174 RID: 4468 RVA: 0x0011452B File Offset: 0x0011272B
		// (set) Token: 0x06001175 RID: 4469 RVA: 0x00114538 File Offset: 0x00112738
		internal virtual Button btnTablas
		{
			[CompilerGenerated]
			get
			{
				return this._btnTablas;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.btnTablas_Click);
				Button btnTablas = this._btnTablas;
				if (btnTablas != null)
				{
					btnTablas.Click -= value2;
				}
				this._btnTablas = value;
				btnTablas = this._btnTablas;
				if (btnTablas != null)
				{
					btnTablas.Click += value2;
				}
			}
		}

		// Token: 0x1700070E RID: 1806
		// (get) Token: 0x06001176 RID: 4470 RVA: 0x0011457B File Offset: 0x0011277B
		// (set) Token: 0x06001177 RID: 4471 RVA: 0x00114588 File Offset: 0x00112788
		internal virtual Button BtnLicencia
		{
			[CompilerGenerated]
			get
			{
				return this._BtnLicencia;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.BtnLicencia_Click);
				Button btnLicencia = this._BtnLicencia;
				if (btnLicencia != null)
				{
					btnLicencia.Click -= value2;
				}
				this._BtnLicencia = value;
				btnLicencia = this._BtnLicencia;
				if (btnLicencia != null)
				{
					btnLicencia.Click += value2;
				}
			}
		}

		// Token: 0x1700070F RID: 1807
		// (get) Token: 0x06001178 RID: 4472 RVA: 0x001145CB File Offset: 0x001127CB
		// (set) Token: 0x06001179 RID: 4473 RVA: 0x001145D8 File Offset: 0x001127D8
		internal virtual Button Button1
		{
			[CompilerGenerated]
			get
			{
				return this._Button1;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Button1_Click);
				Button button = this._Button1;
				if (button != null)
				{
					button.Click -= value2;
				}
				this._Button1 = value;
				button = this._Button1;
				if (button != null)
				{
					button.Click += value2;
				}
			}
		}

		// Token: 0x17000710 RID: 1808
		// (get) Token: 0x0600117A RID: 4474 RVA: 0x0011461B File Offset: 0x0011281B
		// (set) Token: 0x0600117B RID: 4475 RVA: 0x00114625 File Offset: 0x00112825
		internal virtual Panel Panel1 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000711 RID: 1809
		// (get) Token: 0x0600117C RID: 4476 RVA: 0x0011462E File Offset: 0x0011282E
		// (set) Token: 0x0600117D RID: 4477 RVA: 0x00114638 File Offset: 0x00112838
		internal virtual Panel PanelContenedorForms { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000712 RID: 1810
		// (get) Token: 0x0600117E RID: 4478 RVA: 0x00114641 File Offset: 0x00112841
		// (set) Token: 0x0600117F RID: 4479 RVA: 0x0011464C File Offset: 0x0011284C
		internal virtual Button BtnBitacora
		{
			[CompilerGenerated]
			get
			{
				return this._BtnBitacora;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.BtnBitacora_Click_1);
				Button btnBitacora = this._BtnBitacora;
				if (btnBitacora != null)
				{
					btnBitacora.Click -= value2;
				}
				this._BtnBitacora = value;
				btnBitacora = this._BtnBitacora;
				if (btnBitacora != null)
				{
					btnBitacora.Click += value2;
				}
			}
		}

		// Token: 0x17000713 RID: 1811
		// (get) Token: 0x06001180 RID: 4480 RVA: 0x0011468F File Offset: 0x0011288F
		// (set) Token: 0x06001181 RID: 4481 RVA: 0x0011469C File Offset: 0x0011289C
		internal virtual Button BtnAutoFactura
		{
			[CompilerGenerated]
			get
			{
				return this._BtnAutoFactura;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.BtnAutoFactura_Click);
				Button btnAutoFactura = this._BtnAutoFactura;
				if (btnAutoFactura != null)
				{
					btnAutoFactura.Click -= value2;
				}
				this._BtnAutoFactura = value;
				btnAutoFactura = this._BtnAutoFactura;
				if (btnAutoFactura != null)
				{
					btnAutoFactura.Click += value2;
				}
			}
		}

		// Token: 0x17000714 RID: 1812
		// (get) Token: 0x06001182 RID: 4482 RVA: 0x001146DF File Offset: 0x001128DF
		// (set) Token: 0x06001183 RID: 4483 RVA: 0x001146EC File Offset: 0x001128EC
		internal virtual Button btnPanico
		{
			[CompilerGenerated]
			get
			{
				return this._btnPanico;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.btnPanico_Click);
				Button btnPanico = this._btnPanico;
				if (btnPanico != null)
				{
					btnPanico.Click -= value2;
				}
				this._btnPanico = value;
				btnPanico = this._btnPanico;
				if (btnPanico != null)
				{
					btnPanico.Click += value2;
				}
			}
		}

		// Token: 0x17000715 RID: 1813
		// (get) Token: 0x06001184 RID: 4484 RVA: 0x0011472F File Offset: 0x0011292F
		// (set) Token: 0x06001185 RID: 4485 RVA: 0x0011473C File Offset: 0x0011293C
		internal virtual Button BtnReportes
		{
			[CompilerGenerated]
			get
			{
				return this._BtnReportes;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.BtnReportes_Click);
				Button btnReportes = this._BtnReportes;
				if (btnReportes != null)
				{
					btnReportes.Click -= value2;
				}
				this._BtnReportes = value;
				btnReportes = this._BtnReportes;
				if (btnReportes != null)
				{
					btnReportes.Click += value2;
				}
			}
		}

		// Token: 0x17000716 RID: 1814
		// (get) Token: 0x06001186 RID: 4486 RVA: 0x0011477F File Offset: 0x0011297F
		// (set) Token: 0x06001187 RID: 4487 RVA: 0x0011478C File Offset: 0x0011298C
		internal virtual Button Parametros
		{
			[CompilerGenerated]
			get
			{
				return this._Parametros;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Parametros_Click);
				Button parametros = this._Parametros;
				if (parametros != null)
				{
					parametros.Click -= value2;
				}
				this._Parametros = value;
				parametros = this._Parametros;
				if (parametros != null)
				{
					parametros.Click += value2;
				}
			}
		}

		// Token: 0x17000717 RID: 1815
		// (get) Token: 0x06001188 RID: 4488 RVA: 0x001147CF File Offset: 0x001129CF
		// (set) Token: 0x06001189 RID: 4489 RVA: 0x001147DC File Offset: 0x001129DC
		internal virtual Button btnUsuariosyPerfiles
		{
			[CompilerGenerated]
			get
			{
				return this._btnUsuariosyPerfiles;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.btnUsuariosyPerfiles_Click);
				Button btnUsuariosyPerfiles = this._btnUsuariosyPerfiles;
				if (btnUsuariosyPerfiles != null)
				{
					btnUsuariosyPerfiles.Click -= value2;
				}
				this._btnUsuariosyPerfiles = value;
				btnUsuariosyPerfiles = this._btnUsuariosyPerfiles;
				if (btnUsuariosyPerfiles != null)
				{
					btnUsuariosyPerfiles.Click += value2;
				}
			}
		}

		// Token: 0x17000718 RID: 1816
		// (get) Token: 0x0600118A RID: 4490 RVA: 0x0011481F File Offset: 0x00112A1F
		// (set) Token: 0x0600118B RID: 4491 RVA: 0x0011482C File Offset: 0x00112A2C
		internal virtual Button BtnCambiarPassword
		{
			[CompilerGenerated]
			get
			{
				return this._BtnCambiarPassword;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.BtnCambiarPassword_Click_1);
				Button btnCambiarPassword = this._BtnCambiarPassword;
				if (btnCambiarPassword != null)
				{
					btnCambiarPassword.Click -= value2;
				}
				this._BtnCambiarPassword = value;
				btnCambiarPassword = this._BtnCambiarPassword;
				if (btnCambiarPassword != null)
				{
					btnCambiarPassword.Click += value2;
				}
			}
		}

		// Token: 0x17000719 RID: 1817
		// (get) Token: 0x0600118C RID: 4492 RVA: 0x0011486F File Offset: 0x00112A6F
		// (set) Token: 0x0600118D RID: 4493 RVA: 0x0011487C File Offset: 0x00112A7C
		internal virtual Button btnRemplazarProductos
		{
			[CompilerGenerated]
			get
			{
				return this._btnRemplazarProductos;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.btnRemplazarProductos_Click);
				Button btnRemplazarProductos = this._btnRemplazarProductos;
				if (btnRemplazarProductos != null)
				{
					btnRemplazarProductos.Click -= value2;
				}
				this._btnRemplazarProductos = value;
				btnRemplazarProductos = this._btnRemplazarProductos;
				if (btnRemplazarProductos != null)
				{
					btnRemplazarProductos.Click += value2;
				}
			}
		}

		// Token: 0x1700071A RID: 1818
		// (get) Token: 0x0600118E RID: 4494 RVA: 0x001148BF File Offset: 0x00112ABF
		// (set) Token: 0x0600118F RID: 4495 RVA: 0x001148C9 File Offset: 0x00112AC9
		internal virtual Label Label1 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700071B RID: 1819
		// (get) Token: 0x06001190 RID: 4496 RVA: 0x001148D2 File Offset: 0x00112AD2
		// (set) Token: 0x06001191 RID: 4497 RVA: 0x001148DC File Offset: 0x00112ADC
		internal virtual Panel Panel2 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700071C RID: 1820
		// (get) Token: 0x06001192 RID: 4498 RVA: 0x001148E5 File Offset: 0x00112AE5
		// (set) Token: 0x06001193 RID: 4499 RVA: 0x001148EF File Offset: 0x00112AEF
		internal virtual Label lblIdrevision { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700071D RID: 1821
		// (get) Token: 0x06001194 RID: 4500 RVA: 0x001148F8 File Offset: 0x00112AF8
		// (set) Token: 0x06001195 RID: 4501 RVA: 0x00114902 File Offset: 0x00112B02
		internal virtual Label Label3 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700071E RID: 1822
		// (get) Token: 0x06001196 RID: 4502 RVA: 0x0011490B File Offset: 0x00112B0B
		// (set) Token: 0x06001197 RID: 4503 RVA: 0x00114915 File Offset: 0x00112B15
		internal virtual Label Label2 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700071F RID: 1823
		// (get) Token: 0x06001198 RID: 4504 RVA: 0x0011491E File Offset: 0x00112B1E
		// (set) Token: 0x06001199 RID: 4505 RVA: 0x00114928 File Offset: 0x00112B28
		internal virtual Label lblInstancia { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000720 RID: 1824
		// (get) Token: 0x0600119A RID: 4506 RVA: 0x00114931 File Offset: 0x00112B31
		// (set) Token: 0x0600119B RID: 4507 RVA: 0x0011493B File Offset: 0x00112B3B
		internal virtual Label Label5 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000721 RID: 1825
		// (get) Token: 0x0600119C RID: 4508 RVA: 0x00114944 File Offset: 0x00112B44
		// (set) Token: 0x0600119D RID: 4509 RVA: 0x0011494E File Offset: 0x00112B4E
		internal virtual Label lblUsuariosql { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000722 RID: 1826
		// (get) Token: 0x0600119E RID: 4510 RVA: 0x00114957 File Offset: 0x00112B57
		// (set) Token: 0x0600119F RID: 4511 RVA: 0x00114961 File Offset: 0x00112B61
		internal virtual Label lblpasswordsql { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000723 RID: 1827
		// (get) Token: 0x060011A0 RID: 4512 RVA: 0x0011496A File Offset: 0x00112B6A
		// (set) Token: 0x060011A1 RID: 4513 RVA: 0x00114974 File Offset: 0x00112B74
		internal virtual Label lblidlic { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000724 RID: 1828
		// (get) Token: 0x060011A2 RID: 4514 RVA: 0x0011497D File Offset: 0x00112B7D
		// (set) Token: 0x060011A3 RID: 4515 RVA: 0x00114987 File Offset: 0x00112B87
		internal virtual Label Empresa { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000725 RID: 1829
		// (get) Token: 0x060011A4 RID: 4516 RVA: 0x00114990 File Offset: 0x00112B90
		// (set) Token: 0x060011A5 RID: 4517 RVA: 0x0011499A File Offset: 0x00112B9A
		internal virtual Label Label4 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000726 RID: 1830
		// (get) Token: 0x060011A6 RID: 4518 RVA: 0x001149A3 File Offset: 0x00112BA3
		// (set) Token: 0x060011A7 RID: 4519 RVA: 0x001149B0 File Offset: 0x00112BB0
		internal virtual Button BtnModificar1Ticket
		{
			[CompilerGenerated]
			get
			{
				return this._BtnModificar1Ticket;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.BtnModificar1Ticket_Click_1);
				Button btnModificar1Ticket = this._BtnModificar1Ticket;
				if (btnModificar1Ticket != null)
				{
					btnModificar1Ticket.Click -= value2;
				}
				this._BtnModificar1Ticket = value;
				btnModificar1Ticket = this._BtnModificar1Ticket;
				if (btnModificar1Ticket != null)
				{
					btnModificar1Ticket.Click += value2;
				}
			}
		}

		// Token: 0x17000727 RID: 1831
		// (get) Token: 0x060011A8 RID: 4520 RVA: 0x001149F3 File Offset: 0x00112BF3
		// (set) Token: 0x060011A9 RID: 4521 RVA: 0x00114A00 File Offset: 0x00112C00
		internal virtual Button btnEliminacionMasiva
		{
			[CompilerGenerated]
			get
			{
				return this._btnEliminacionMasiva;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.btnEliminacionMasiva_Click_1);
				Button btnEliminacionMasiva = this._btnEliminacionMasiva;
				if (btnEliminacionMasiva != null)
				{
					btnEliminacionMasiva.Click -= value2;
				}
				this._btnEliminacionMasiva = value;
				btnEliminacionMasiva = this._btnEliminacionMasiva;
				if (btnEliminacionMasiva != null)
				{
					btnEliminacionMasiva.Click += value2;
				}
			}
		}

		// Token: 0x17000728 RID: 1832
		// (get) Token: 0x060011AA RID: 4522 RVA: 0x00114A43 File Offset: 0x00112C43
		// (set) Token: 0x060011AB RID: 4523 RVA: 0x00114A50 File Offset: 0x00112C50
		internal virtual Button btnEliminarProductos
		{
			[CompilerGenerated]
			get
			{
				return this._btnEliminarProductos;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.btnEliminarProductos_Click_1);
				Button btnEliminarProductos = this._btnEliminarProductos;
				if (btnEliminarProductos != null)
				{
					btnEliminarProductos.Click -= value2;
				}
				this._btnEliminarProductos = value;
				btnEliminarProductos = this._btnEliminarProductos;
				if (btnEliminarProductos != null)
				{
					btnEliminarProductos.Click += value2;
				}
			}
		}

		// Token: 0x17000729 RID: 1833
		// (get) Token: 0x060011AC RID: 4524 RVA: 0x00114A93 File Offset: 0x00112C93
		// (set) Token: 0x060011AD RID: 4525 RVA: 0x00114AA0 File Offset: 0x00112CA0
		internal virtual Button BtnModificarTurnos
		{
			[CompilerGenerated]
			get
			{
				return this._BtnModificarTurnos;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.BtnModificarTurnos_Click_1);
				Button btnModificarTurnos = this._BtnModificarTurnos;
				if (btnModificarTurnos != null)
				{
					btnModificarTurnos.Click -= value2;
				}
				this._BtnModificarTurnos = value;
				btnModificarTurnos = this._BtnModificarTurnos;
				if (btnModificarTurnos != null)
				{
					btnModificarTurnos.Click += value2;
				}
			}
		}

		// Token: 0x1700072A RID: 1834
		// (get) Token: 0x060011AE RID: 4526 RVA: 0x00114AE3 File Offset: 0x00112CE3
		// (set) Token: 0x060011AF RID: 4527 RVA: 0x00114AF0 File Offset: 0x00112CF0
		internal virtual Button btnEliminaYRemplaza
		{
			[CompilerGenerated]
			get
			{
				return this._btnEliminaYRemplaza;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.btnEliminaYRemplaza_Click);
				Button btnEliminaYRemplaza = this._btnEliminaYRemplaza;
				if (btnEliminaYRemplaza != null)
				{
					btnEliminaYRemplaza.Click -= value2;
				}
				this._btnEliminaYRemplaza = value;
				btnEliminaYRemplaza = this._btnEliminaYRemplaza;
				if (btnEliminaYRemplaza != null)
				{
					btnEliminaYRemplaza.Click += value2;
				}
			}
		}

		// Token: 0x1700072B RID: 1835
		// (get) Token: 0x060011B0 RID: 4528 RVA: 0x00114B33 File Offset: 0x00112D33
		// (set) Token: 0x060011B1 RID: 4529 RVA: 0x00114B40 File Offset: 0x00112D40
		internal virtual Button btnEmail
		{
			[CompilerGenerated]
			get
			{
				return this._btnEmail;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Button2_Click);
				Button btnEmail = this._btnEmail;
				if (btnEmail != null)
				{
					btnEmail.Click -= value2;
				}
				this._btnEmail = value;
				btnEmail = this._btnEmail;
				if (btnEmail != null)
				{
					btnEmail.Click += value2;
				}
			}
		}

		// Token: 0x1700072C RID: 1836
		// (get) Token: 0x060011B2 RID: 4530 RVA: 0x00114B83 File Offset: 0x00112D83
		// (set) Token: 0x060011B3 RID: 4531 RVA: 0x00114B8D File Offset: 0x00112D8D
		internal virtual Label lblNombreUsuario { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700072D RID: 1837
		// (get) Token: 0x060011B4 RID: 4532 RVA: 0x00114B96 File Offset: 0x00112D96
		// (set) Token: 0x060011B5 RID: 4533 RVA: 0x00114BA0 File Offset: 0x00112DA0
		internal virtual Label Label7 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700072E RID: 1838
		// (get) Token: 0x060011B6 RID: 4534 RVA: 0x00114BA9 File Offset: 0x00112DA9
		// (set) Token: 0x060011B7 RID: 4535 RVA: 0x00114BB4 File Offset: 0x00112DB4
		internal virtual Button btnUpdater
		{
			[CompilerGenerated]
			get
			{
				return this._btnUpdater;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.btnUpdater_Click);
				Button btnUpdater = this._btnUpdater;
				if (btnUpdater != null)
				{
					btnUpdater.Click -= value2;
				}
				this._btnUpdater = value;
				btnUpdater = this._btnUpdater;
				if (btnUpdater != null)
				{
					btnUpdater.Click += value2;
				}
			}
		}

		// Token: 0x1700072F RID: 1839
		// (get) Token: 0x060011B8 RID: 4536 RVA: 0x00114BF7 File Offset: 0x00112DF7
		// (set) Token: 0x060011B9 RID: 4537 RVA: 0x00114C01 File Offset: 0x00112E01
		internal virtual Label lbldatasource { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000730 RID: 1840
		// (get) Token: 0x060011BA RID: 4538 RVA: 0x00114C0A File Offset: 0x00112E0A
		// (set) Token: 0x060011BB RID: 4539 RVA: 0x00114C14 File Offset: 0x00112E14
		internal virtual Label lblnombreconn_basedatos { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000731 RID: 1841
		// (get) Token: 0x060011BC RID: 4540 RVA: 0x00114C1D File Offset: 0x00112E1D
		// (set) Token: 0x060011BD RID: 4541 RVA: 0x00114C27 File Offset: 0x00112E27
		internal virtual Label lblnombre_dbo_modulo { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000732 RID: 1842
		// (get) Token: 0x060011BE RID: 4542 RVA: 0x00114C30 File Offset: 0x00112E30
		// (set) Token: 0x060011BF RID: 4543 RVA: 0x00114C3C File Offset: 0x00112E3C
		internal virtual Button btnReImprimirTickets
		{
			[CompilerGenerated]
			get
			{
				return this._btnReImprimirTickets;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.btnReImprimirTickets_Click);
				Button btnReImprimirTickets = this._btnReImprimirTickets;
				if (btnReImprimirTickets != null)
				{
					btnReImprimirTickets.Click -= value2;
				}
				this._btnReImprimirTickets = value;
				btnReImprimirTickets = this._btnReImprimirTickets;
				if (btnReImprimirTickets != null)
				{
					btnReImprimirTickets.Click += value2;
				}
			}
		}

		// Token: 0x17000733 RID: 1843
		// (get) Token: 0x060011C0 RID: 4544 RVA: 0x00114C7F File Offset: 0x00112E7F
		// (set) Token: 0x060011C1 RID: 4545 RVA: 0x00114C8C File Offset: 0x00112E8C
		internal virtual Button btnEmpresa
		{
			[CompilerGenerated]
			get
			{
				return this._btnEmpresa;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.btnEmpresa_Click);
				Button btnEmpresa = this._btnEmpresa;
				if (btnEmpresa != null)
				{
					btnEmpresa.Click -= value2;
				}
				this._btnEmpresa = value;
				btnEmpresa = this._btnEmpresa;
				if (btnEmpresa != null)
				{
					btnEmpresa.Click += value2;
				}
			}
		}

		// Token: 0x17000734 RID: 1844
		// (get) Token: 0x060011C2 RID: 4546 RVA: 0x00114CCF File Offset: 0x00112ECF
		// (set) Token: 0x060011C3 RID: 4547 RVA: 0x00114CD9 File Offset: 0x00112ED9
		internal virtual Label lblCodigo_Empresa { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000735 RID: 1845
		// (get) Token: 0x060011C4 RID: 4548 RVA: 0x00114CE2 File Offset: 0x00112EE2
		// (set) Token: 0x060011C5 RID: 4549 RVA: 0x00114CEC File Offset: 0x00112EEC
		internal virtual Label Label6 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000736 RID: 1846
		// (get) Token: 0x060011C6 RID: 4550 RVA: 0x00114CF5 File Offset: 0x00112EF5
		// (set) Token: 0x060011C7 RID: 4551 RVA: 0x00114CFF File Offset: 0x00112EFF
		internal virtual Label lblMainModulo { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000737 RID: 1847
		// (get) Token: 0x060011C8 RID: 4552 RVA: 0x00114D08 File Offset: 0x00112F08
		// (set) Token: 0x060011C9 RID: 4553 RVA: 0x00114D12 File Offset: 0x00112F12
		internal virtual Label lblMainSR { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000738 RID: 1848
		// (get) Token: 0x060011CA RID: 4554 RVA: 0x00114D1B File Offset: 0x00112F1B
		// (set) Token: 0x060011CB RID: 4555 RVA: 0x00114D25 File Offset: 0x00112F25
		internal virtual Label lblrfcSR { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000739 RID: 1849
		// (get) Token: 0x060011CC RID: 4556 RVA: 0x00114D2E File Offset: 0x00112F2E
		// (set) Token: 0x060011CD RID: 4557 RVA: 0x00114D38 File Offset: 0x00112F38
		internal virtual Label lblRFIDMOD { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700073A RID: 1850
		// (get) Token: 0x060011CE RID: 4558 RVA: 0x00114D41 File Offset: 0x00112F41
		// (set) Token: 0x060011CF RID: 4559 RVA: 0x00114D4B File Offset: 0x00112F4B
		internal virtual Label lblCadenaSoft { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700073B RID: 1851
		// (get) Token: 0x060011D0 RID: 4560 RVA: 0x00114D54 File Offset: 0x00112F54
		// (set) Token: 0x060011D1 RID: 4561 RVA: 0x00114D5E File Offset: 0x00112F5E
		internal virtual Label lblCadenaModulo { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700073C RID: 1852
		// (get) Token: 0x060011D2 RID: 4562 RVA: 0x00114D67 File Offset: 0x00112F67
		// (set) Token: 0x060011D3 RID: 4563 RVA: 0x00114D74 File Offset: 0x00112F74
		internal virtual ToolTip ToolTip_EliminarFolios
		{
			[CompilerGenerated]
			get
			{
				return this._ToolTip_EliminarFolios;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				PopupEventHandler value2 = new PopupEventHandler(this.ToolTip1_Popup);
				ToolTip toolTip_EliminarFolios = this._ToolTip_EliminarFolios;
				if (toolTip_EliminarFolios != null)
				{
					toolTip_EliminarFolios.Popup -= value2;
				}
				this._ToolTip_EliminarFolios = value;
				toolTip_EliminarFolios = this._ToolTip_EliminarFolios;
				if (toolTip_EliminarFolios != null)
				{
					toolTip_EliminarFolios.Popup += value2;
				}
			}
		}

		// Token: 0x1700073D RID: 1853
		// (get) Token: 0x060011D4 RID: 4564 RVA: 0x00114DB7 File Offset: 0x00112FB7
		// (set) Token: 0x060011D5 RID: 4565 RVA: 0x00114DC1 File Offset: 0x00112FC1
		internal virtual ToolTip ToolTip_EliminarProductos { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700073E RID: 1854
		// (get) Token: 0x060011D6 RID: 4566 RVA: 0x00114DCA File Offset: 0x00112FCA
		// (set) Token: 0x060011D7 RID: 4567 RVA: 0x00114DD4 File Offset: 0x00112FD4
		internal virtual ToolTip ToolTip_SustituirProd { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700073F RID: 1855
		// (get) Token: 0x060011D8 RID: 4568 RVA: 0x00114DDD File Offset: 0x00112FDD
		// (set) Token: 0x060011D9 RID: 4569 RVA: 0x00114DE7 File Offset: 0x00112FE7
		internal virtual ToolTip ToolTip_EliminaRempllaza { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000740 RID: 1856
		// (get) Token: 0x060011DA RID: 4570 RVA: 0x00114DF0 File Offset: 0x00112FF0
		// (set) Token: 0x060011DB RID: 4571 RVA: 0x00114DFA File Offset: 0x00112FFA
		internal virtual ToolTip ToolTip_ModificarTikcet { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000741 RID: 1857
		// (get) Token: 0x060011DC RID: 4572 RVA: 0x00114E03 File Offset: 0x00113003
		// (set) Token: 0x060011DD RID: 4573 RVA: 0x00114E0D File Offset: 0x0011300D
		internal virtual Label Label8 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000742 RID: 1858
		// (get) Token: 0x060011DE RID: 4574 RVA: 0x00114E16 File Offset: 0x00113016
		// (set) Token: 0x060011DF RID: 4575 RVA: 0x00114E20 File Offset: 0x00113020
		internal virtual PictureBox FondoPantalla { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x040007A5 RID: 1957
		private MySqlConnection MySqlConRemoto;

		// Token: 0x040007A6 RID: 1958
		private MySqlCommand MySqlCmdRemoto;

		// Token: 0x040007A7 RID: 1959
		private MySqlDataReader MySqlDRremoto;

		// Token: 0x040007A8 RID: 1960
		private string strMySqlConnection;

		// Token: 0x040007A9 RID: 1961
		private bool keyPressAltF4;

		// Token: 0x040007AA RID: 1962
		private string stringReader;

		// Token: 0x040007AB RID: 1963
		private const int CP_NOCLOSE_BUTTON = 512;
	}
}
