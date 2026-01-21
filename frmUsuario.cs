using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace ModuloAdicional
{
	// Token: 0x02000035 RID: 53
	[DesignerGenerated]
	public partial class frmUsuario : Form
	{
		// Token: 0x0600122E RID: 4654 RVA: 0x0011690C File Offset: 0x00114B0C
		public frmUsuario()
		{
			base.Load += this.AlumnosForm_Load;
			this.InitializeComponent();
		}

		// Token: 0x17000753 RID: 1875
		// (get) Token: 0x06001231 RID: 4657 RVA: 0x00118270 File Offset: 0x00116470
		// (set) Token: 0x06001232 RID: 4658 RVA: 0x0011827C File Offset: 0x0011647C
		internal virtual ToolStripMenuItem RestaurarToolStripMenuItem
		{
			[CompilerGenerated]
			get
			{
				return this._RestaurarToolStripMenuItem;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.RestaurarToolStripMenuItem_Click);
				ToolStripMenuItem restaurarToolStripMenuItem = this._RestaurarToolStripMenuItem;
				if (restaurarToolStripMenuItem != null)
				{
					restaurarToolStripMenuItem.Click -= value2;
				}
				this._RestaurarToolStripMenuItem = value;
				restaurarToolStripMenuItem = this._RestaurarToolStripMenuItem;
				if (restaurarToolStripMenuItem != null)
				{
					restaurarToolStripMenuItem.Click += value2;
				}
			}
		}

		// Token: 0x17000754 RID: 1876
		// (get) Token: 0x06001233 RID: 4659 RVA: 0x001182BF File Offset: 0x001164BF
		// (set) Token: 0x06001234 RID: 4660 RVA: 0x001182C9 File Offset: 0x001164C9
		internal virtual DataGridViewImageColumn Eli { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000755 RID: 1877
		// (get) Token: 0x06001235 RID: 4661 RVA: 0x001182D2 File Offset: 0x001164D2
		// (set) Token: 0x06001236 RID: 4662 RVA: 0x001182DC File Offset: 0x001164DC
		internal virtual TextBox TxtTelefono { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000756 RID: 1878
		// (get) Token: 0x06001237 RID: 4663 RVA: 0x001182E5 File Offset: 0x001164E5
		// (set) Token: 0x06001238 RID: 4664 RVA: 0x001182EF File Offset: 0x001164EF
		internal virtual Label Label7 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000757 RID: 1879
		// (get) Token: 0x06001239 RID: 4665 RVA: 0x001182F8 File Offset: 0x001164F8
		// (set) Token: 0x0600123A RID: 4666 RVA: 0x00118302 File Offset: 0x00116502
		internal virtual Label Label5 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000758 RID: 1880
		// (get) Token: 0x0600123B RID: 4667 RVA: 0x0011830B File Offset: 0x0011650B
		// (set) Token: 0x0600123C RID: 4668 RVA: 0x00118315 File Offset: 0x00116515
		internal virtual TextBox txtNombres { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000759 RID: 1881
		// (get) Token: 0x0600123D RID: 4669 RVA: 0x0011831E File Offset: 0x0011651E
		// (set) Token: 0x0600123E RID: 4670 RVA: 0x00118328 File Offset: 0x00116528
		internal virtual TextBox txtapellido_materno { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700075A RID: 1882
		// (get) Token: 0x0600123F RID: 4671 RVA: 0x00118331 File Offset: 0x00116531
		// (set) Token: 0x06001240 RID: 4672 RVA: 0x0011833B File Offset: 0x0011653B
		internal virtual TextBox txtapellido_paterno { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700075B RID: 1883
		// (get) Token: 0x06001241 RID: 4673 RVA: 0x00118344 File Offset: 0x00116544
		// (set) Token: 0x06001242 RID: 4674 RVA: 0x0011834E File Offset: 0x0011654E
		internal virtual Label Label4 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700075C RID: 1884
		// (get) Token: 0x06001243 RID: 4675 RVA: 0x00118357 File Offset: 0x00116557
		// (set) Token: 0x06001244 RID: 4676 RVA: 0x00118361 File Offset: 0x00116561
		internal virtual Label Label3 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700075D RID: 1885
		// (get) Token: 0x06001245 RID: 4677 RVA: 0x0011836A File Offset: 0x0011656A
		// (set) Token: 0x06001246 RID: 4678 RVA: 0x00118374 File Offset: 0x00116574
		internal virtual Label Label6 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700075E RID: 1886
		// (get) Token: 0x06001247 RID: 4679 RVA: 0x0011837D File Offset: 0x0011657D
		// (set) Token: 0x06001248 RID: 4680 RVA: 0x00118388 File Offset: 0x00116588
		internal virtual Button Button2
		{
			[CompilerGenerated]
			get
			{
				return this._Button2;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Button2_Click);
				Button button = this._Button2;
				if (button != null)
				{
					button.Click -= value2;
				}
				this._Button2 = value;
				button = this._Button2;
				if (button != null)
				{
					button.Click += value2;
				}
			}
		}

		// Token: 0x1700075F RID: 1887
		// (get) Token: 0x06001249 RID: 4681 RVA: 0x001183CB File Offset: 0x001165CB
		// (set) Token: 0x0600124A RID: 4682 RVA: 0x001183D8 File Offset: 0x001165D8
		internal virtual ToolStripMenuItem GuardarCambios
		{
			[CompilerGenerated]
			get
			{
				return this._GuardarCambios;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.GuardarCambios_Click);
				ToolStripMenuItem guardarCambios = this._GuardarCambios;
				if (guardarCambios != null)
				{
					guardarCambios.Click -= value2;
				}
				this._GuardarCambios = value;
				guardarCambios = this._GuardarCambios;
				if (guardarCambios != null)
				{
					guardarCambios.Click += value2;
				}
			}
		}

		// Token: 0x17000760 RID: 1888
		// (get) Token: 0x0600124B RID: 4683 RVA: 0x0011841B File Offset: 0x0011661B
		// (set) Token: 0x0600124C RID: 4684 RVA: 0x00118428 File Offset: 0x00116628
		internal virtual ToolStripMenuItem Guardar
		{
			[CompilerGenerated]
			get
			{
				return this._Guardar;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Guardar_Click);
				ToolStripMenuItem guardar = this._Guardar;
				if (guardar != null)
				{
					guardar.Click -= value2;
				}
				this._Guardar = value;
				guardar = this._Guardar;
				if (guardar != null)
				{
					guardar.Click += value2;
				}
			}
		}

		// Token: 0x17000761 RID: 1889
		// (get) Token: 0x0600124D RID: 4685 RVA: 0x0011846B File Offset: 0x0011666B
		// (set) Token: 0x0600124E RID: 4686 RVA: 0x00118478 File Offset: 0x00116678
		internal virtual ContextMenuStrip RestaurarAlumno
		{
			[CompilerGenerated]
			get
			{
				return this._RestaurarAlumno;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				CancelEventHandler value2 = new CancelEventHandler(this.RestaurarAlumno_Opening);
				ContextMenuStrip restaurarAlumno = this._RestaurarAlumno;
				if (restaurarAlumno != null)
				{
					restaurarAlumno.Opening -= value2;
				}
				this._RestaurarAlumno = value;
				restaurarAlumno = this._RestaurarAlumno;
				if (restaurarAlumno != null)
				{
					restaurarAlumno.Opening += value2;
				}
			}
		}

		// Token: 0x17000762 RID: 1890
		// (get) Token: 0x0600124F RID: 4687 RVA: 0x001184BB File Offset: 0x001166BB
		// (set) Token: 0x06001250 RID: 4688 RVA: 0x001184C8 File Offset: 0x001166C8
		internal virtual Button Button3
		{
			[CompilerGenerated]
			get
			{
				return this._Button3;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Button3_Click);
				Button button = this._Button3;
				if (button != null)
				{
					button.Click -= value2;
				}
				this._Button3 = value;
				button = this._Button3;
				if (button != null)
				{
					button.Click += value2;
				}
			}
		}

		// Token: 0x17000763 RID: 1891
		// (get) Token: 0x06001251 RID: 4689 RVA: 0x0011850B File Offset: 0x0011670B
		// (set) Token: 0x06001252 RID: 4690 RVA: 0x00118515 File Offset: 0x00116715
		internal virtual MenuStrip MenuStrip3 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000764 RID: 1892
		// (get) Token: 0x06001253 RID: 4691 RVA: 0x0011851E File Offset: 0x0011671E
		// (set) Token: 0x06001254 RID: 4692 RVA: 0x00118528 File Offset: 0x00116728
		internal virtual TextBox txtDepartamento { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000765 RID: 1893
		// (get) Token: 0x06001255 RID: 4693 RVA: 0x00118531 File Offset: 0x00116731
		// (set) Token: 0x06001256 RID: 4694 RVA: 0x0011853B File Offset: 0x0011673B
		internal virtual Label Label1 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000766 RID: 1894
		// (get) Token: 0x06001257 RID: 4695 RVA: 0x00118544 File Offset: 0x00116744
		// (set) Token: 0x06001258 RID: 4696 RVA: 0x00118550 File Offset: 0x00116750
		internal virtual Panel Panel_Alumno
		{
			[CompilerGenerated]
			get
			{
				return this._Panel_Alumno;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				PaintEventHandler value2 = new PaintEventHandler(this.Panel_alta_usuario_Paint);
				Panel panel_Alumno = this._Panel_Alumno;
				if (panel_Alumno != null)
				{
					panel_Alumno.Paint -= value2;
				}
				this._Panel_Alumno = value;
				panel_Alumno = this._Panel_Alumno;
				if (panel_Alumno != null)
				{
					panel_Alumno.Paint += value2;
				}
			}
		}

		// Token: 0x17000767 RID: 1895
		// (get) Token: 0x06001259 RID: 4697 RVA: 0x00118593 File Offset: 0x00116793
		// (set) Token: 0x0600125A RID: 4698 RVA: 0x0011859D File Offset: 0x0011679D
		internal virtual Panel Panel3 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000768 RID: 1896
		// (get) Token: 0x0600125B RID: 4699 RVA: 0x001185A6 File Offset: 0x001167A6
		// (set) Token: 0x0600125C RID: 4700 RVA: 0x001185B0 File Offset: 0x001167B0
		internal virtual ToolStripMenuItem ToolStripMenuItem1 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000769 RID: 1897
		// (get) Token: 0x0600125D RID: 4701 RVA: 0x001185B9 File Offset: 0x001167B9
		// (set) Token: 0x0600125E RID: 4702 RVA: 0x001185C4 File Offset: 0x001167C4
		internal virtual TextBox TxtBuscaralumnos
		{
			[CompilerGenerated]
			get
			{
				return this._TxtBuscaralumnos;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.TxtBuscaralumnos_TextChanged);
				EventHandler value3 = new EventHandler(this.TxtBuscaralumnos_Click);
				TextBox txtBuscaralumnos = this._TxtBuscaralumnos;
				if (txtBuscaralumnos != null)
				{
					txtBuscaralumnos.TextChanged -= value2;
					txtBuscaralumnos.Click -= value3;
				}
				this._TxtBuscaralumnos = value;
				txtBuscaralumnos = this._TxtBuscaralumnos;
				if (txtBuscaralumnos != null)
				{
					txtBuscaralumnos.TextChanged += value2;
					txtBuscaralumnos.Click += value3;
				}
			}
		}

		// Token: 0x1700076A RID: 1898
		// (get) Token: 0x0600125F RID: 4703 RVA: 0x00118622 File Offset: 0x00116822
		// (set) Token: 0x06001260 RID: 4704 RVA: 0x0011862C File Offset: 0x0011682C
		internal virtual MenuStrip MenuStrip1
		{
			[CompilerGenerated]
			get
			{
				return this._MenuStrip1;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				ToolStripItemClickedEventHandler value2 = new ToolStripItemClickedEventHandler(this.MenuStrip1_ItemClicked);
				MenuStrip menuStrip = this._MenuStrip1;
				if (menuStrip != null)
				{
					menuStrip.ItemClicked -= value2;
				}
				this._MenuStrip1 = value;
				menuStrip = this._MenuStrip1;
				if (menuStrip != null)
				{
					menuStrip.ItemClicked += value2;
				}
			}
		}

		// Token: 0x1700076B RID: 1899
		// (get) Token: 0x06001261 RID: 4705 RVA: 0x0011866F File Offset: 0x0011686F
		// (set) Token: 0x06001262 RID: 4706 RVA: 0x00118679 File Offset: 0x00116879
		internal virtual Label Label2 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700076C RID: 1900
		// (get) Token: 0x06001263 RID: 4707 RVA: 0x00118682 File Offset: 0x00116882
		// (set) Token: 0x06001264 RID: 4708 RVA: 0x0011868C File Offset: 0x0011688C
		internal virtual Panel Panel2 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700076D RID: 1901
		// (get) Token: 0x06001265 RID: 4709 RVA: 0x00118695 File Offset: 0x00116895
		// (set) Token: 0x06001266 RID: 4710 RVA: 0x001186A0 File Offset: 0x001168A0
		internal virtual ToolStripMenuItem ActualizaUsuarios
		{
			[CompilerGenerated]
			get
			{
				return this._ActualizaUsuarios;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.ActualizaUsuarios_Click);
				ToolStripMenuItem actualizaUsuarios = this._ActualizaUsuarios;
				if (actualizaUsuarios != null)
				{
					actualizaUsuarios.Click -= value2;
				}
				this._ActualizaUsuarios = value;
				actualizaUsuarios = this._ActualizaUsuarios;
				if (actualizaUsuarios != null)
				{
					actualizaUsuarios.Click += value2;
				}
			}
		}

		// Token: 0x1700076E RID: 1902
		// (get) Token: 0x06001267 RID: 4711 RVA: 0x001186E3 File Offset: 0x001168E3
		// (set) Token: 0x06001268 RID: 4712 RVA: 0x001186ED File Offset: 0x001168ED
		internal virtual MenuStrip MenuStrip4 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700076F RID: 1903
		// (get) Token: 0x06001269 RID: 4713 RVA: 0x001186F6 File Offset: 0x001168F6
		// (set) Token: 0x0600126A RID: 4714 RVA: 0x00118700 File Offset: 0x00116900
		internal virtual ToolStripMenuItem AgregarToolStripMenuItem1
		{
			[CompilerGenerated]
			get
			{
				return this._AgregarToolStripMenuItem1;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.AgregarToolStripMenuItem1_Click);
				ToolStripMenuItem agregarToolStripMenuItem = this._AgregarToolStripMenuItem1;
				if (agregarToolStripMenuItem != null)
				{
					agregarToolStripMenuItem.Click -= value2;
				}
				this._AgregarToolStripMenuItem1 = value;
				agregarToolStripMenuItem = this._AgregarToolStripMenuItem1;
				if (agregarToolStripMenuItem != null)
				{
					agregarToolStripMenuItem.Click += value2;
				}
			}
		}

		// Token: 0x17000770 RID: 1904
		// (get) Token: 0x0600126B RID: 4715 RVA: 0x00118743 File Offset: 0x00116943
		// (set) Token: 0x0600126C RID: 4716 RVA: 0x0011874D File Offset: 0x0011694D
		internal virtual MenuStrip MenuStrip2 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000771 RID: 1905
		// (get) Token: 0x0600126D RID: 4717 RVA: 0x00118756 File Offset: 0x00116956
		// (set) Token: 0x0600126E RID: 4718 RVA: 0x00118760 File Offset: 0x00116960
		internal virtual Panel Panel1 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000772 RID: 1906
		// (get) Token: 0x0600126F RID: 4719 RVA: 0x00118769 File Offset: 0x00116969
		// (set) Token: 0x06001270 RID: 4720 RVA: 0x00118774 File Offset: 0x00116974
		internal virtual DataGridView datalistado
		{
			[CompilerGenerated]
			get
			{
				return this._datalistado;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				DataGridViewCellEventHandler value2 = new DataGridViewCellEventHandler(this.datalistado_CellContentClick);
				DataGridViewCellEventHandler value3 = new DataGridViewCellEventHandler(this.datalistado_CellClick);
				DataGridViewCellEventHandler value4 = new DataGridViewCellEventHandler(this.datalistado_CellDoubleClick);
				DataGridView datalistado = this._datalistado;
				if (datalistado != null)
				{
					datalistado.CellContentClick -= value2;
					datalistado.CellClick -= value3;
					datalistado.CellDoubleClick -= value4;
				}
				this._datalistado = value;
				datalistado = this._datalistado;
				if (datalistado != null)
				{
					datalistado.CellContentClick += value2;
					datalistado.CellClick += value3;
					datalistado.CellDoubleClick += value4;
				}
			}
		}

		// Token: 0x06001271 RID: 4721 RVA: 0x001187ED File Offset: 0x001169ED
		private void AlumnosForm_Load(object sender, EventArgs e)
		{
			this.MOSTRAR();
			this.Panel_Alumno.Visible = false;
			this.TxtBuscaralumnos.Text = "Buscar Alumno...";
		}

		// Token: 0x06001272 RID: 4722 RVA: 0x000036D5 File Offset: 0x000018D5
		private void MenuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
		{
		}

		// Token: 0x06001273 RID: 4723 RVA: 0x000036D5 File Offset: 0x000018D5
		private void Panel_alta_usuario_Paint(object sender, PaintEventArgs e)
		{
		}

		// Token: 0x06001274 RID: 4724 RVA: 0x00118818 File Offset: 0x00116A18
		public void MOSTRAR()
		{
			DataTable dataTable = new DataTable();
			try
			{
				Tools.abrir();
				SqlDataAdapter sqlDataAdapter = new SqlDataAdapter("Mostrar_Alumnos", Tools.conexion);
				sqlDataAdapter.Fill(dataTable);
				this.datalistado.DataSource = dataTable;
				Tools.cerrar();
				DataGridView datalistado = this.datalistado;
				Tools.Multilinea(ref datalistado);
				this.datalistado = datalistado;
				this.datalistado.Columns[1].Visible = false;
				try
				{
					foreach (object obj in ((IEnumerable)this.datalistado.Rows))
					{
						DataGridViewRow dataGridViewRow = (DataGridViewRow)obj;
						bool flag = Operators.ConditionalCompareObjectEqual(dataGridViewRow.Cells["Status"].Value, "ELIMINADO", false);
						if (flag)
						{
							dataGridViewRow.DefaultCellStyle.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
							dataGridViewRow.DefaultCellStyle.ForeColor = Color.Red;
						}
					}
				}
				finally
				{
					IEnumerator enumerator;
					if (enumerator is IDisposable)
					{
						(enumerator as IDisposable).Dispose();
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x06001275 RID: 4725 RVA: 0x00118968 File Offset: 0x00116B68
		private void Guardar_Click(object sender, EventArgs e)
		{
			DateTime now = DateAndTime.Now;
			try
			{
				SqlCommand sqlCommand = new SqlCommand();
				Tools.abrir();
				sqlCommand = new SqlCommand("Insertar_Alumnos", Tools.conexion);
				sqlCommand.CommandType = CommandType.StoredProcedure;
				sqlCommand.Parameters.AddWithValue("@Apellido_paterno", this.txtapellido_paterno.Text);
				sqlCommand.Parameters.AddWithValue("@Apellido_Materno", this.txtapellido_materno.Text);
				sqlCommand.Parameters.AddWithValue("@Nombres", this.txtNombres.Text);
				sqlCommand.Parameters.AddWithValue("@Telefono", this.TxtTelefono.Text);
				sqlCommand.Parameters.AddWithValue("@Departamento", this.txtDepartamento.Text);
				sqlCommand.Parameters.AddWithValue("@Fecha_de_Alta", now);
				sqlCommand.Parameters.AddWithValue("@Status", "ACTIVO");
				sqlCommand.ExecuteNonQuery();
				Tools.cerrar();
				this.MOSTRAR();
				this.Panel_Alumno.Visible = false;
			}
			catch (Exception ex)
			{
				Interaction.MsgBox(ex.Message, MsgBoxStyle.OkOnly, null);
			}
		}

		// Token: 0x06001276 RID: 4726 RVA: 0x000036D5 File Offset: 0x000018D5
		private void datalistado_CellContentClick(object sender, DataGridViewCellEventArgs e)
		{
		}

		// Token: 0x06001277 RID: 4727 RVA: 0x00118AB8 File Offset: 0x00116CB8
		private void AgregarToolStripMenuItem1_Click(object sender, EventArgs e)
		{
			this.Panel_Alumno.Visible = true;
			this.txtapellido_materno.Clear();
			this.txtapellido_paterno.Clear();
			this.txtNombres.Clear();
			this.TxtTelefono.Clear();
			this.txtDepartamento.Clear();
			this.Guardar.Visible = true;
			this.GuardarCambios.Visible = false;
		}

		// Token: 0x06001278 RID: 4728 RVA: 0x00118B29 File Offset: 0x00116D29
		private void Button3_Click(object sender, EventArgs e)
		{
			this.Panel_Alumno.Visible = false;
		}

		// Token: 0x06001279 RID: 4729 RVA: 0x00118B3C File Offset: 0x00116D3C
		private void datalistado_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			bool flag = e.ColumnIndex == this.datalistado.Columns["eli"].Index;
			if (flag)
			{
				DialogResult dialogResult = MessageBox.Show("Realmente deseas eliminar a este Alumno", "Eliminando Alumno", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
				bool flag2 = dialogResult == DialogResult.OK;
				if (flag2)
				{
					try
					{
						try
						{
							foreach (object obj in this.datalistado.SelectedRows)
							{
								DataGridViewRow dataGridViewRow = (DataGridViewRow)obj;
								int num = Convert.ToInt32(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells["idAlumno"].Value));
								try
								{
									Tools.abrir();
									SqlCommand sqlCommand = new SqlCommand("Modificar_Alumno", Tools.conexion);
									sqlCommand.CommandType = CommandType.StoredProcedure;
									sqlCommand.Parameters.AddWithValue("@idAlumno", num);
									sqlCommand.ExecuteNonQuery();
									Tools.cerrar();
								}
								catch (Exception ex)
								{
									MessageBox.Show(ex.Message);
								}
							}
						}
						finally
						{
							IEnumerator enumerator;
							if (enumerator is IDisposable)
							{
								(enumerator as IDisposable).Dispose();
							}
						}
						this.MOSTRAR();
					}
					catch (Exception ex2)
					{
					}
				}
			}
		}

		// Token: 0x0600127A RID: 4730 RVA: 0x000036D5 File Offset: 0x000018D5
		private void GuardarCambios_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x0600127B RID: 4731 RVA: 0x00118CB0 File Offset: 0x00116EB0
		private void datalistado_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
		{
			try
			{
				this.id_alumno = Conversions.ToString(this.datalistado.SelectedCells[1].Value);
				this.txtapellido_paterno.Text = Conversions.ToString(this.datalistado.SelectedCells[2].Value);
				this.txtapellido_materno.Text = Conversions.ToString(this.datalistado.SelectedCells[3].Value);
				this.txtNombres.Text = Conversions.ToString(this.datalistado.SelectedCells[4].Value);
				this.TxtTelefono.Text = Conversions.ToString(this.datalistado.SelectedCells[5].Value);
				this.txtDepartamento.Text = Conversions.ToString(this.datalistado.SelectedCells[6].Value);
				this.Status = Conversions.ToString(this.datalistado.SelectedCells[8].Value);
				bool flag = Operators.CompareString(this.Status, "ELIMINADO", false) == 0;
				if (flag)
				{
					this.Restaurar_Alumno();
				}
				else
				{
					this.Panel_Alumno.Visible = true;
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x0600127C RID: 4732 RVA: 0x00118E24 File Offset: 0x00117024
		public void Restaurar_Alumno()
		{
			DialogResult dialogResult = MessageBox.Show("Este Usuario se Elimino. ¿Desea volver a habilitar?", "Restauracion de Alumno", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
			bool flag = dialogResult == DialogResult.OK;
			if (flag)
			{
				try
				{
					try
					{
						foreach (object obj in this.datalistado.SelectedRows)
						{
							DataGridViewRow dataGridViewRow = (DataGridViewRow)obj;
							int num = Convert.ToInt32(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells["idAlumno"].Value));
							try
							{
								Tools.abrir();
								SqlCommand sqlCommand = new SqlCommand("Restaurar_Alumno", Tools.conexion);
								sqlCommand.CommandType = CommandType.StoredProcedure;
								sqlCommand.Parameters.AddWithValue("@idAlumno", num);
								sqlCommand.ExecuteNonQuery();
								Tools.cerrar();
							}
							catch (Exception ex)
							{
								MessageBox.Show(ex.Message);
							}
						}
					}
					finally
					{
						IEnumerator enumerator;
						if (enumerator is IDisposable)
						{
							(enumerator as IDisposable).Dispose();
						}
					}
					this.MOSTRAR();
				}
				catch (Exception ex2)
				{
					MessageBox.Show(ex2.Message);
				}
			}
		}

		// Token: 0x0600127D RID: 4733 RVA: 0x00118F74 File Offset: 0x00117174
		private void RestaurarToolStripMenuItem_Click(object sender, EventArgs e)
		{
			try
			{
				this.id_alumno = Conversions.ToString(this.datalistado.SelectedCells[1].Value);
				this.txtapellido_paterno.Text = Conversions.ToString(this.datalistado.SelectedCells[2].Value);
				this.txtapellido_materno.Text = Conversions.ToString(this.datalistado.SelectedCells[3].Value);
				this.txtNombres.Text = Conversions.ToString(this.datalistado.SelectedCells[4].Value);
				this.TxtTelefono.Text = Conversions.ToString(this.datalistado.SelectedCells[5].Value);
				this.txtDepartamento.Text = Conversions.ToString(this.datalistado.SelectedCells[6].Value);
				this.Status = Conversions.ToString(this.datalistado.SelectedCells[8].Value);
				bool flag = Operators.CompareString(this.Status, "ELIMINADO", false) == 0;
				if (flag)
				{
					this.Restaurar_Alumno();
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x0600127E RID: 4734 RVA: 0x001190D8 File Offset: 0x001172D8
		public void buscar()
		{
			DataTable dataTable = new DataTable();
			try
			{
				Tools.abrir();
				SqlDataAdapter sqlDataAdapter = new SqlDataAdapter("Buscar_Alumnos", Tools.conexion);
				sqlDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
				sqlDataAdapter.SelectCommand.Parameters.AddWithValue("@letra", this.TxtBuscaralumnos.Text);
				sqlDataAdapter.Fill(dataTable);
				this.datalistado.DataSource = dataTable;
				Tools.cerrar();
				DataGridView datalistado = this.datalistado;
				Tools.Multilinea(ref datalistado);
				this.datalistado = datalistado;
				this.datalistado.Columns[1].Visible = false;
				try
				{
					foreach (object obj in ((IEnumerable)this.datalistado.Rows))
					{
						DataGridViewRow dataGridViewRow = (DataGridViewRow)obj;
						bool flag = Operators.ConditionalCompareObjectEqual(dataGridViewRow.Cells["status"].Value, "ELIMINADO", false);
						if (flag)
						{
							dataGridViewRow.DefaultCellStyle.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
							dataGridViewRow.DefaultCellStyle.ForeColor = Color.Red;
						}
					}
				}
				finally
				{
					IEnumerator enumerator;
					if (enumerator is IDisposable)
					{
						(enumerator as IDisposable).Dispose();
					}
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x0600127F RID: 4735 RVA: 0x00119260 File Offset: 0x00117460
		private void TxtBuscaralumnos_TextChanged(object sender, EventArgs e)
		{
			bool flag = Operators.CompareString(this.TxtBuscaralumnos.Text, "", false) != 0 & Operators.CompareString(this.TxtBuscaralumnos.Text, "Buscar Alumno...", false) != 0;
			if (flag)
			{
				this.buscar();
			}
		}

		// Token: 0x06001280 RID: 4736 RVA: 0x001192AE File Offset: 0x001174AE
		private void ActualizaUsuarios_Click(object sender, EventArgs e)
		{
			this.MOSTRAR();
		}

		// Token: 0x06001281 RID: 4737 RVA: 0x001192B8 File Offset: 0x001174B8
		private void TxtBuscaralumnos_Click(object sender, EventArgs e)
		{
			this.TxtBuscaralumnos.SelectAll();
		}

		// Token: 0x06001282 RID: 4738 RVA: 0x000036D5 File Offset: 0x000018D5
		private void Button2_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x06001283 RID: 4739 RVA: 0x000036D5 File Offset: 0x000018D5
		private void RestaurarAlumno_Opening(object sender, CancelEventArgs e)
		{
		}

		// Token: 0x06001284 RID: 4740 RVA: 0x000036D5 File Offset: 0x000018D5
		private void RestaurarAlumno_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x0400084D RID: 2125
		private string id_alumno;

		// Token: 0x0400084E RID: 2126
		private string Status;
	}
}
