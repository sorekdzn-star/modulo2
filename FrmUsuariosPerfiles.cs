using System;
using System.ComponentModel;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using ModuloAdicional.My;

namespace ModuloAdicional
{
	// Token: 0x02000023 RID: 35
	[DesignerGenerated]
	public partial class FrmUsuariosPerfiles : Form
	{
		// Token: 0x06001062 RID: 4194 RVA: 0x00103C58 File Offset: 0x00101E58
		public FrmUsuariosPerfiles()
		{
			base.Load += this.FrmUsuariosPerfiles_Load;
			this.InitializeComponent();
		}

		// Token: 0x170006B3 RID: 1715
		// (get) Token: 0x06001065 RID: 4197 RVA: 0x00107D89 File Offset: 0x00105F89
		// (set) Token: 0x06001066 RID: 4198 RVA: 0x00107D93 File Offset: 0x00105F93
		internal virtual Panel Panel1 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170006B4 RID: 1716
		// (get) Token: 0x06001067 RID: 4199 RVA: 0x00107D9C File Offset: 0x00105F9C
		// (set) Token: 0x06001068 RID: 4200 RVA: 0x00107DA8 File Offset: 0x00105FA8
		internal virtual PictureBox BtnVolver
		{
			[CompilerGenerated]
			get
			{
				return this._BtnVolver;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.BtnVolver_Click);
				PictureBox btnVolver = this._BtnVolver;
				if (btnVolver != null)
				{
					btnVolver.Click -= value2;
				}
				this._BtnVolver = value;
				btnVolver = this._BtnVolver;
				if (btnVolver != null)
				{
					btnVolver.Click += value2;
				}
			}
		}

		// Token: 0x170006B5 RID: 1717
		// (get) Token: 0x06001069 RID: 4201 RVA: 0x00107DEB File Offset: 0x00105FEB
		// (set) Token: 0x0600106A RID: 4202 RVA: 0x00107DF8 File Offset: 0x00105FF8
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

		// Token: 0x170006B6 RID: 1718
		// (get) Token: 0x0600106B RID: 4203 RVA: 0x00107E3B File Offset: 0x0010603B
		// (set) Token: 0x0600106C RID: 4204 RVA: 0x00107E48 File Offset: 0x00106048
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

		// Token: 0x170006B7 RID: 1719
		// (get) Token: 0x0600106D RID: 4205 RVA: 0x00107E8B File Offset: 0x0010608B
		// (set) Token: 0x0600106E RID: 4206 RVA: 0x00107E95 File Offset: 0x00106095
		internal virtual Panel PanelForms { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170006B8 RID: 1720
		// (get) Token: 0x0600106F RID: 4207 RVA: 0x00107E9E File Offset: 0x0010609E
		// (set) Token: 0x06001070 RID: 4208 RVA: 0x00107EA8 File Offset: 0x001060A8
		internal virtual Panel PanelUsuarios { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170006B9 RID: 1721
		// (get) Token: 0x06001071 RID: 4209 RVA: 0x00107EB1 File Offset: 0x001060B1
		// (set) Token: 0x06001072 RID: 4210 RVA: 0x00107EBB File Offset: 0x001060BB
		internal virtual Label Label5 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170006BA RID: 1722
		// (get) Token: 0x06001073 RID: 4211 RVA: 0x00107EC4 File Offset: 0x001060C4
		// (set) Token: 0x06001074 RID: 4212 RVA: 0x00107ECE File Offset: 0x001060CE
		internal virtual TextBox txtconfirmarcontrasena { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170006BB RID: 1723
		// (get) Token: 0x06001075 RID: 4213 RVA: 0x00107ED7 File Offset: 0x001060D7
		// (set) Token: 0x06001076 RID: 4214 RVA: 0x00107EE1 File Offset: 0x001060E1
		internal virtual Label Label4 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170006BC RID: 1724
		// (get) Token: 0x06001077 RID: 4215 RVA: 0x00107EEA File Offset: 0x001060EA
		// (set) Token: 0x06001078 RID: 4216 RVA: 0x00107EF4 File Offset: 0x001060F4
		internal virtual TextBox txtContrasena { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170006BD RID: 1725
		// (get) Token: 0x06001079 RID: 4217 RVA: 0x00107EFD File Offset: 0x001060FD
		// (set) Token: 0x0600107A RID: 4218 RVA: 0x00107F07 File Offset: 0x00106107
		internal virtual Label Label3 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170006BE RID: 1726
		// (get) Token: 0x0600107B RID: 4219 RVA: 0x00107F10 File Offset: 0x00106110
		// (set) Token: 0x0600107C RID: 4220 RVA: 0x00107F1A File Offset: 0x0010611A
		internal virtual TextBox txtLogin { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170006BF RID: 1727
		// (get) Token: 0x0600107D RID: 4221 RVA: 0x00107F23 File Offset: 0x00106123
		// (set) Token: 0x0600107E RID: 4222 RVA: 0x00107F2D File Offset: 0x0010612D
		internal virtual Label Label2 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170006C0 RID: 1728
		// (get) Token: 0x0600107F RID: 4223 RVA: 0x00107F36 File Offset: 0x00106136
		// (set) Token: 0x06001080 RID: 4224 RVA: 0x00107F40 File Offset: 0x00106140
		internal virtual TextBox txtNombreUsuario { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170006C1 RID: 1729
		// (get) Token: 0x06001081 RID: 4225 RVA: 0x00107F49 File Offset: 0x00106149
		// (set) Token: 0x06001082 RID: 4226 RVA: 0x00107F53 File Offset: 0x00106153
		internal virtual Label Label1 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170006C2 RID: 1730
		// (get) Token: 0x06001083 RID: 4227 RVA: 0x00107F5C File Offset: 0x0010615C
		// (set) Token: 0x06001084 RID: 4228 RVA: 0x00107F66 File Offset: 0x00106166
		internal virtual Panel Panel3 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170006C3 RID: 1731
		// (get) Token: 0x06001085 RID: 4229 RVA: 0x00107F6F File Offset: 0x0010616F
		// (set) Token: 0x06001086 RID: 4230 RVA: 0x00107F7C File Offset: 0x0010617C
		internal virtual Button btnEliminar
		{
			[CompilerGenerated]
			get
			{
				return this._btnEliminar;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.btnEliminar_Click);
				Button btnEliminar = this._btnEliminar;
				if (btnEliminar != null)
				{
					btnEliminar.Click -= value2;
				}
				this._btnEliminar = value;
				btnEliminar = this._btnEliminar;
				if (btnEliminar != null)
				{
					btnEliminar.Click += value2;
				}
			}
		}

		// Token: 0x170006C4 RID: 1732
		// (get) Token: 0x06001087 RID: 4231 RVA: 0x00107FBF File Offset: 0x001061BF
		// (set) Token: 0x06001088 RID: 4232 RVA: 0x00107FCC File Offset: 0x001061CC
		internal virtual Button btnEditar
		{
			[CompilerGenerated]
			get
			{
				return this._btnEditar;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.btnEditar_Click);
				Button btnEditar = this._btnEditar;
				if (btnEditar != null)
				{
					btnEditar.Click -= value2;
				}
				this._btnEditar = value;
				btnEditar = this._btnEditar;
				if (btnEditar != null)
				{
					btnEditar.Click += value2;
				}
			}
		}

		// Token: 0x170006C5 RID: 1733
		// (get) Token: 0x06001089 RID: 4233 RVA: 0x0010800F File Offset: 0x0010620F
		// (set) Token: 0x0600108A RID: 4234 RVA: 0x00108019 File Offset: 0x00106219
		internal virtual Panel Panel4 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170006C6 RID: 1734
		// (get) Token: 0x0600108B RID: 4235 RVA: 0x00108022 File Offset: 0x00106222
		// (set) Token: 0x0600108C RID: 4236 RVA: 0x0010802C File Offset: 0x0010622C
		internal virtual Button btnGuardarCambios
		{
			[CompilerGenerated]
			get
			{
				return this._btnGuardarCambios;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.btnGuardarCambios_Click);
				Button btnGuardarCambios = this._btnGuardarCambios;
				if (btnGuardarCambios != null)
				{
					btnGuardarCambios.Click -= value2;
				}
				this._btnGuardarCambios = value;
				btnGuardarCambios = this._btnGuardarCambios;
				if (btnGuardarCambios != null)
				{
					btnGuardarCambios.Click += value2;
				}
			}
		}

		// Token: 0x170006C7 RID: 1735
		// (get) Token: 0x0600108D RID: 4237 RVA: 0x0010806F File Offset: 0x0010626F
		// (set) Token: 0x0600108E RID: 4238 RVA: 0x0010807C File Offset: 0x0010627C
		internal virtual Button btnGuardar
		{
			[CompilerGenerated]
			get
			{
				return this._btnGuardar;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.btnGuardar_Click);
				Button btnGuardar = this._btnGuardar;
				if (btnGuardar != null)
				{
					btnGuardar.Click -= value2;
				}
				this._btnGuardar = value;
				btnGuardar = this._btnGuardar;
				if (btnGuardar != null)
				{
					btnGuardar.Click += value2;
				}
			}
		}

		// Token: 0x170006C8 RID: 1736
		// (get) Token: 0x0600108F RID: 4239 RVA: 0x001080BF File Offset: 0x001062BF
		// (set) Token: 0x06001090 RID: 4240 RVA: 0x001080CC File Offset: 0x001062CC
		internal virtual Button btnNuevo
		{
			[CompilerGenerated]
			get
			{
				return this._btnNuevo;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.btnNuevo_Click);
				Button btnNuevo = this._btnNuevo;
				if (btnNuevo != null)
				{
					btnNuevo.Click -= value2;
				}
				this._btnNuevo = value;
				btnNuevo = this._btnNuevo;
				if (btnNuevo != null)
				{
					btnNuevo.Click += value2;
				}
			}
		}

		// Token: 0x170006C9 RID: 1737
		// (get) Token: 0x06001091 RID: 4241 RVA: 0x0010810F File Offset: 0x0010630F
		// (set) Token: 0x06001092 RID: 4242 RVA: 0x00108119 File Offset: 0x00106319
		internal virtual Panel Panel2 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170006CA RID: 1738
		// (get) Token: 0x06001093 RID: 4243 RVA: 0x00108122 File Offset: 0x00106322
		// (set) Token: 0x06001094 RID: 4244 RVA: 0x0010812C File Offset: 0x0010632C
		internal virtual DataGridView dvgUsuarios
		{
			[CompilerGenerated]
			get
			{
				return this._dvgUsuarios;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				DataGridViewCellEventHandler value2 = new DataGridViewCellEventHandler(this.dvgUsuarios_CellDoubleClick);
				DataGridViewCellEventHandler value3 = new DataGridViewCellEventHandler(this.dvgUsuarios_CellContentClick_1);
				DataGridView dvgUsuarios = this._dvgUsuarios;
				if (dvgUsuarios != null)
				{
					dvgUsuarios.CellDoubleClick -= value2;
					dvgUsuarios.CellContentClick -= value3;
				}
				this._dvgUsuarios = value;
				dvgUsuarios = this._dvgUsuarios;
				if (dvgUsuarios != null)
				{
					dvgUsuarios.CellDoubleClick += value2;
					dvgUsuarios.CellContentClick += value3;
				}
			}
		}

		// Token: 0x170006CB RID: 1739
		// (get) Token: 0x06001095 RID: 4245 RVA: 0x0010818A File Offset: 0x0010638A
		// (set) Token: 0x06001096 RID: 4246 RVA: 0x00108194 File Offset: 0x00106394
		internal virtual Panel PanelPerfil
		{
			[CompilerGenerated]
			get
			{
				return this._PanelPerfil;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				PaintEventHandler value2 = new PaintEventHandler(this.PanelPerfil_Paint);
				Panel panelPerfil = this._PanelPerfil;
				if (panelPerfil != null)
				{
					panelPerfil.Paint -= value2;
				}
				this._PanelPerfil = value;
				panelPerfil = this._PanelPerfil;
				if (panelPerfil != null)
				{
					panelPerfil.Paint += value2;
				}
			}
		}

		// Token: 0x170006CC RID: 1740
		// (get) Token: 0x06001097 RID: 4247 RVA: 0x001081D7 File Offset: 0x001063D7
		// (set) Token: 0x06001098 RID: 4248 RVA: 0x001081E1 File Offset: 0x001063E1
		internal virtual Panel Panel5 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170006CD RID: 1741
		// (get) Token: 0x06001099 RID: 4249 RVA: 0x001081EA File Offset: 0x001063EA
		// (set) Token: 0x0600109A RID: 4250 RVA: 0x001081F4 File Offset: 0x001063F4
		internal virtual DataGridView dgvPerfiles
		{
			[CompilerGenerated]
			get
			{
				return this._dgvPerfiles;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				DataGridViewCellEventHandler value2 = new DataGridViewCellEventHandler(this.dgvPerfiles_CellDoubleClick);
				DataGridView dgvPerfiles = this._dgvPerfiles;
				if (dgvPerfiles != null)
				{
					dgvPerfiles.CellDoubleClick -= value2;
				}
				this._dgvPerfiles = value;
				dgvPerfiles = this._dgvPerfiles;
				if (dgvPerfiles != null)
				{
					dgvPerfiles.CellDoubleClick += value2;
				}
			}
		}

		// Token: 0x170006CE RID: 1742
		// (get) Token: 0x0600109B RID: 4251 RVA: 0x00108237 File Offset: 0x00106437
		// (set) Token: 0x0600109C RID: 4252 RVA: 0x00108241 File Offset: 0x00106441
		internal virtual Label Label6 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170006CF RID: 1743
		// (get) Token: 0x0600109D RID: 4253 RVA: 0x0010824A File Offset: 0x0010644A
		// (set) Token: 0x0600109E RID: 4254 RVA: 0x00108254 File Offset: 0x00106454
		internal virtual TextBox txtDescripcionPerfil { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170006D0 RID: 1744
		// (get) Token: 0x0600109F RID: 4255 RVA: 0x0010825D File Offset: 0x0010645D
		// (set) Token: 0x060010A0 RID: 4256 RVA: 0x00108267 File Offset: 0x00106467
		internal virtual Panel Panel6 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170006D1 RID: 1745
		// (get) Token: 0x060010A1 RID: 4257 RVA: 0x00108270 File Offset: 0x00106470
		// (set) Token: 0x060010A2 RID: 4258 RVA: 0x0010827C File Offset: 0x0010647C
		internal virtual Button btnEliminarPerfil
		{
			[CompilerGenerated]
			get
			{
				return this._btnEliminarPerfil;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.btnEliminarPerfil_Click);
				Button btnEliminarPerfil = this._btnEliminarPerfil;
				if (btnEliminarPerfil != null)
				{
					btnEliminarPerfil.Click -= value2;
				}
				this._btnEliminarPerfil = value;
				btnEliminarPerfil = this._btnEliminarPerfil;
				if (btnEliminarPerfil != null)
				{
					btnEliminarPerfil.Click += value2;
				}
			}
		}

		// Token: 0x170006D2 RID: 1746
		// (get) Token: 0x060010A3 RID: 4259 RVA: 0x001082BF File Offset: 0x001064BF
		// (set) Token: 0x060010A4 RID: 4260 RVA: 0x001082CC File Offset: 0x001064CC
		internal virtual Button btnEditarPerfil
		{
			[CompilerGenerated]
			get
			{
				return this._btnEditarPerfil;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.btnEditarPerfil_Click);
				Button btnEditarPerfil = this._btnEditarPerfil;
				if (btnEditarPerfil != null)
				{
					btnEditarPerfil.Click -= value2;
				}
				this._btnEditarPerfil = value;
				btnEditarPerfil = this._btnEditarPerfil;
				if (btnEditarPerfil != null)
				{
					btnEditarPerfil.Click += value2;
				}
			}
		}

		// Token: 0x170006D3 RID: 1747
		// (get) Token: 0x060010A5 RID: 4261 RVA: 0x0010830F File Offset: 0x0010650F
		// (set) Token: 0x060010A6 RID: 4262 RVA: 0x00108319 File Offset: 0x00106519
		internal virtual Panel Panel7 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170006D4 RID: 1748
		// (get) Token: 0x060010A7 RID: 4263 RVA: 0x00108322 File Offset: 0x00106522
		// (set) Token: 0x060010A8 RID: 4264 RVA: 0x0010832C File Offset: 0x0010652C
		internal virtual Button btnGuardarPerfil
		{
			[CompilerGenerated]
			get
			{
				return this._btnGuardarPerfil;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.btnGuardarPerfil_Click);
				Button btnGuardarPerfil = this._btnGuardarPerfil;
				if (btnGuardarPerfil != null)
				{
					btnGuardarPerfil.Click -= value2;
				}
				this._btnGuardarPerfil = value;
				btnGuardarPerfil = this._btnGuardarPerfil;
				if (btnGuardarPerfil != null)
				{
					btnGuardarPerfil.Click += value2;
				}
			}
		}

		// Token: 0x170006D5 RID: 1749
		// (get) Token: 0x060010A9 RID: 4265 RVA: 0x0010836F File Offset: 0x0010656F
		// (set) Token: 0x060010AA RID: 4266 RVA: 0x0010837C File Offset: 0x0010657C
		internal virtual Button btnNuevoPerfiles
		{
			[CompilerGenerated]
			get
			{
				return this._btnNuevoPerfiles;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.btnNuevoPerfiles_Click);
				Button btnNuevoPerfiles = this._btnNuevoPerfiles;
				if (btnNuevoPerfiles != null)
				{
					btnNuevoPerfiles.Click -= value2;
				}
				this._btnNuevoPerfiles = value;
				btnNuevoPerfiles = this._btnNuevoPerfiles;
				if (btnNuevoPerfiles != null)
				{
					btnNuevoPerfiles.Click += value2;
				}
			}
		}

		// Token: 0x170006D6 RID: 1750
		// (get) Token: 0x060010AB RID: 4267 RVA: 0x001083BF File Offset: 0x001065BF
		// (set) Token: 0x060010AC RID: 4268 RVA: 0x001083C9 File Offset: 0x001065C9
		internal virtual CheckBox CheckBoxBaseDeDatos { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170006D7 RID: 1751
		// (get) Token: 0x060010AD RID: 4269 RVA: 0x001083D2 File Offset: 0x001065D2
		// (set) Token: 0x060010AE RID: 4270 RVA: 0x001083DC File Offset: 0x001065DC
		internal virtual CheckBox CheckBoxConfiguracion
		{
			[CompilerGenerated]
			get
			{
				return this._CheckBoxConfiguracion;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.CheckBoxConfiguracion_CheckedChanged);
				CheckBox checkBoxConfiguracion = this._CheckBoxConfiguracion;
				if (checkBoxConfiguracion != null)
				{
					checkBoxConfiguracion.CheckedChanged -= value2;
				}
				this._CheckBoxConfiguracion = value;
				checkBoxConfiguracion = this._CheckBoxConfiguracion;
				if (checkBoxConfiguracion != null)
				{
					checkBoxConfiguracion.CheckedChanged += value2;
				}
			}
		}

		// Token: 0x170006D8 RID: 1752
		// (get) Token: 0x060010AF RID: 4271 RVA: 0x0010841F File Offset: 0x0010661F
		// (set) Token: 0x060010B0 RID: 4272 RVA: 0x00108429 File Offset: 0x00106629
		internal virtual CheckBox CheckBoxBitacoraProcesos { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170006D9 RID: 1753
		// (get) Token: 0x060010B1 RID: 4273 RVA: 0x00108432 File Offset: 0x00106632
		// (set) Token: 0x060010B2 RID: 4274 RVA: 0x0010843C File Offset: 0x0010663C
		internal virtual CheckBox CheckBoxSOS { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170006DA RID: 1754
		// (get) Token: 0x060010B3 RID: 4275 RVA: 0x00108445 File Offset: 0x00106645
		// (set) Token: 0x060010B4 RID: 4276 RVA: 0x0010844F File Offset: 0x0010664F
		internal virtual CheckBox CheckBoxReportes { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170006DB RID: 1755
		// (get) Token: 0x060010B5 RID: 4277 RVA: 0x00108458 File Offset: 0x00106658
		// (set) Token: 0x060010B6 RID: 4278 RVA: 0x00108462 File Offset: 0x00106662
		internal virtual CheckBox CheckBoxModificaTurnos { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170006DC RID: 1756
		// (get) Token: 0x060010B7 RID: 4279 RVA: 0x0010846B File Offset: 0x0010666B
		// (set) Token: 0x060010B8 RID: 4280 RVA: 0x00108475 File Offset: 0x00106675
		internal virtual CheckBox CheckBoxEliminarProductos { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170006DD RID: 1757
		// (get) Token: 0x060010B9 RID: 4281 RVA: 0x0010847E File Offset: 0x0010667E
		// (set) Token: 0x060010BA RID: 4282 RVA: 0x00108488 File Offset: 0x00106688
		internal virtual CheckBox CheckBoxEliminaFolios { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170006DE RID: 1758
		// (get) Token: 0x060010BB RID: 4283 RVA: 0x00108491 File Offset: 0x00106691
		// (set) Token: 0x060010BC RID: 4284 RVA: 0x0010849B File Offset: 0x0010669B
		internal virtual CheckBox CheckBoxModificaTicket { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170006DF RID: 1759
		// (get) Token: 0x060010BD RID: 4285 RVA: 0x001084A4 File Offset: 0x001066A4
		// (set) Token: 0x060010BE RID: 4286 RVA: 0x001084AE File Offset: 0x001066AE
		internal virtual Label lblidperfil { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170006E0 RID: 1760
		// (get) Token: 0x060010BF RID: 4287 RVA: 0x001084B7 File Offset: 0x001066B7
		// (set) Token: 0x060010C0 RID: 4288 RVA: 0x001084C4 File Offset: 0x001066C4
		internal virtual Button btnGuardarCambiosPerfiles
		{
			[CompilerGenerated]
			get
			{
				return this._btnGuardarCambiosPerfiles;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.btnGuardarCambiosPerfiles_Click);
				Button btnGuardarCambiosPerfiles = this._btnGuardarCambiosPerfiles;
				if (btnGuardarCambiosPerfiles != null)
				{
					btnGuardarCambiosPerfiles.Click -= value2;
				}
				this._btnGuardarCambiosPerfiles = value;
				btnGuardarCambiosPerfiles = this._btnGuardarCambiosPerfiles;
				if (btnGuardarCambiosPerfiles != null)
				{
					btnGuardarCambiosPerfiles.Click += value2;
				}
			}
		}

		// Token: 0x170006E1 RID: 1761
		// (get) Token: 0x060010C1 RID: 4289 RVA: 0x00108507 File Offset: 0x00106707
		// (set) Token: 0x060010C2 RID: 4290 RVA: 0x00108511 File Offset: 0x00106711
		internal virtual Label lblIdPerfilUSuario { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170006E2 RID: 1762
		// (get) Token: 0x060010C3 RID: 4291 RVA: 0x0010851A File Offset: 0x0010671A
		// (set) Token: 0x060010C4 RID: 4292 RVA: 0x00108524 File Offset: 0x00106724
		internal virtual Label lblidloging { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170006E3 RID: 1763
		// (get) Token: 0x060010C5 RID: 4293 RVA: 0x0010852D File Offset: 0x0010672D
		// (set) Token: 0x060010C6 RID: 4294 RVA: 0x00108537 File Offset: 0x00106737
		internal virtual Label idperfilperfil { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170006E4 RID: 1764
		// (get) Token: 0x060010C7 RID: 4295 RVA: 0x00108540 File Offset: 0x00106740
		// (set) Token: 0x060010C8 RID: 4296 RVA: 0x0010854C File Offset: 0x0010674C
		internal virtual ComboBox ComboBox1
		{
			[CompilerGenerated]
			get
			{
				return this._ComboBox1;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.ComboBox1_SelectedIndexChanged);
				ComboBox comboBox = this._ComboBox1;
				if (comboBox != null)
				{
					comboBox.SelectedIndexChanged -= value2;
				}
				this._ComboBox1 = value;
				comboBox = this._ComboBox1;
				if (comboBox != null)
				{
					comboBox.SelectedIndexChanged += value2;
				}
			}
		}

		// Token: 0x170006E5 RID: 1765
		// (get) Token: 0x060010C9 RID: 4297 RVA: 0x0010858F File Offset: 0x0010678F
		// (set) Token: 0x060010CA RID: 4298 RVA: 0x00108599 File Offset: 0x00106799
		internal virtual Label lblCambiarContasena { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170006E6 RID: 1766
		// (get) Token: 0x060010CB RID: 4299 RVA: 0x001085A2 File Offset: 0x001067A2
		// (set) Token: 0x060010CC RID: 4300 RVA: 0x001085AC File Offset: 0x001067AC
		internal virtual PictureBox btnCambiarContrasena
		{
			[CompilerGenerated]
			get
			{
				return this._btnCambiarContrasena;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.btnCambiarContrasena_Click);
				PictureBox btnCambiarContrasena = this._btnCambiarContrasena;
				if (btnCambiarContrasena != null)
				{
					btnCambiarContrasena.Click -= value2;
				}
				this._btnCambiarContrasena = value;
				btnCambiarContrasena = this._btnCambiarContrasena;
				if (btnCambiarContrasena != null)
				{
					btnCambiarContrasena.Click += value2;
				}
			}
		}

		// Token: 0x170006E7 RID: 1767
		// (get) Token: 0x060010CD RID: 4301 RVA: 0x001085EF File Offset: 0x001067EF
		// (set) Token: 0x060010CE RID: 4302 RVA: 0x001085F9 File Offset: 0x001067F9
		internal virtual Panel PanelPassword { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170006E8 RID: 1768
		// (get) Token: 0x060010CF RID: 4303 RVA: 0x00108602 File Offset: 0x00106802
		// (set) Token: 0x060010D0 RID: 4304 RVA: 0x0010860C File Offset: 0x0010680C
		internal virtual Panel Panel8 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170006E9 RID: 1769
		// (get) Token: 0x060010D1 RID: 4305 RVA: 0x00108615 File Offset: 0x00106815
		// (set) Token: 0x060010D2 RID: 4306 RVA: 0x00108620 File Offset: 0x00106820
		internal virtual PictureBox PictureBox1
		{
			[CompilerGenerated]
			get
			{
				return this._PictureBox1;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.PictureBox1_Click);
				PictureBox pictureBox = this._PictureBox1;
				if (pictureBox != null)
				{
					pictureBox.Click -= value2;
				}
				this._PictureBox1 = value;
				pictureBox = this._PictureBox1;
				if (pictureBox != null)
				{
					pictureBox.Click += value2;
				}
			}
		}

		// Token: 0x170006EA RID: 1770
		// (get) Token: 0x060010D3 RID: 4307 RVA: 0x00108663 File Offset: 0x00106863
		// (set) Token: 0x060010D4 RID: 4308 RVA: 0x0010866D File Offset: 0x0010686D
		internal virtual Label Label9 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170006EB RID: 1771
		// (get) Token: 0x060010D5 RID: 4309 RVA: 0x00108676 File Offset: 0x00106876
		// (set) Token: 0x060010D6 RID: 4310 RVA: 0x00108680 File Offset: 0x00106880
		internal virtual PictureBox PictureBox2
		{
			[CompilerGenerated]
			get
			{
				return this._PictureBox2;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.PictureBox2_Click);
				PictureBox pictureBox = this._PictureBox2;
				if (pictureBox != null)
				{
					pictureBox.Click -= value2;
				}
				this._PictureBox2 = value;
				pictureBox = this._PictureBox2;
				if (pictureBox != null)
				{
					pictureBox.Click += value2;
				}
			}
		}

		// Token: 0x170006EC RID: 1772
		// (get) Token: 0x060010D7 RID: 4311 RVA: 0x001086C3 File Offset: 0x001068C3
		// (set) Token: 0x060010D8 RID: 4312 RVA: 0x001086CD File Offset: 0x001068CD
		internal virtual Label Label7 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170006ED RID: 1773
		// (get) Token: 0x060010D9 RID: 4313 RVA: 0x001086D6 File Offset: 0x001068D6
		// (set) Token: 0x060010DA RID: 4314 RVA: 0x001086E0 File Offset: 0x001068E0
		internal virtual Label Label8 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170006EE RID: 1774
		// (get) Token: 0x060010DB RID: 4315 RVA: 0x001086E9 File Offset: 0x001068E9
		// (set) Token: 0x060010DC RID: 4316 RVA: 0x001086F4 File Offset: 0x001068F4
		internal virtual TextBox txtCambiarContrasenaConfirmar
		{
			[CompilerGenerated]
			get
			{
				return this._txtCambiarContrasenaConfirmar;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.txtCambiarContrasenaConfirmar_TextChanged);
				EventHandler value3 = new EventHandler(this.txtCambiarContrasenaConfirmar_Click);
				TextBox txtCambiarContrasenaConfirmar = this._txtCambiarContrasenaConfirmar;
				if (txtCambiarContrasenaConfirmar != null)
				{
					txtCambiarContrasenaConfirmar.TextChanged -= value2;
					txtCambiarContrasenaConfirmar.Click -= value3;
				}
				this._txtCambiarContrasenaConfirmar = value;
				txtCambiarContrasenaConfirmar = this._txtCambiarContrasenaConfirmar;
				if (txtCambiarContrasenaConfirmar != null)
				{
					txtCambiarContrasenaConfirmar.TextChanged += value2;
					txtCambiarContrasenaConfirmar.Click += value3;
				}
			}
		}

		// Token: 0x170006EF RID: 1775
		// (get) Token: 0x060010DD RID: 4317 RVA: 0x00108752 File Offset: 0x00106952
		// (set) Token: 0x060010DE RID: 4318 RVA: 0x0010875C File Offset: 0x0010695C
		internal virtual TextBox txtCambiarContrasena
		{
			[CompilerGenerated]
			get
			{
				return this._txtCambiarContrasena;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.txtCambiarContrasena_TextChanged);
				EventHandler value3 = new EventHandler(this.txtCambiarContrasena_Click);
				TextBox txtCambiarContrasena = this._txtCambiarContrasena;
				if (txtCambiarContrasena != null)
				{
					txtCambiarContrasena.TextChanged -= value2;
					txtCambiarContrasena.Click -= value3;
				}
				this._txtCambiarContrasena = value;
				txtCambiarContrasena = this._txtCambiarContrasena;
				if (txtCambiarContrasena != null)
				{
					txtCambiarContrasena.TextChanged += value2;
					txtCambiarContrasena.Click += value3;
				}
			}
		}

		// Token: 0x170006F0 RID: 1776
		// (get) Token: 0x060010DF RID: 4319 RVA: 0x001087BA File Offset: 0x001069BA
		// (set) Token: 0x060010E0 RID: 4320 RVA: 0x001087C4 File Offset: 0x001069C4
		internal virtual Label lblnuevacontrasena { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170006F1 RID: 1777
		// (get) Token: 0x060010E1 RID: 4321 RVA: 0x001087CD File Offset: 0x001069CD
		// (set) Token: 0x060010E2 RID: 4322 RVA: 0x001087D7 File Offset: 0x001069D7
		internal virtual Label lblcontrasena { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170006F2 RID: 1778
		// (get) Token: 0x060010E3 RID: 4323 RVA: 0x001087E0 File Offset: 0x001069E0
		// (set) Token: 0x060010E4 RID: 4324 RVA: 0x001087EA File Offset: 0x001069EA
		internal virtual Label lblloging { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170006F3 RID: 1779
		// (get) Token: 0x060010E5 RID: 4325 RVA: 0x001087F3 File Offset: 0x001069F3
		// (set) Token: 0x060010E6 RID: 4326 RVA: 0x001087FD File Offset: 0x001069FD
		internal virtual Label lblNombreusuario { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170006F4 RID: 1780
		// (get) Token: 0x060010E7 RID: 4327 RVA: 0x00108806 File Offset: 0x00106A06
		// (set) Token: 0x060010E8 RID: 4328 RVA: 0x00108810 File Offset: 0x00106A10
		internal virtual GroupBox GroupBox1 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170006F5 RID: 1781
		// (get) Token: 0x060010E9 RID: 4329 RVA: 0x00108819 File Offset: 0x00106A19
		// (set) Token: 0x060010EA RID: 4330 RVA: 0x00108823 File Offset: 0x00106A23
		internal virtual CheckBox CheckBoxUsuariosPerfiles { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170006F6 RID: 1782
		// (get) Token: 0x060010EB RID: 4331 RVA: 0x0010882C File Offset: 0x00106A2C
		// (set) Token: 0x060010EC RID: 4332 RVA: 0x00108836 File Offset: 0x00106A36
		internal virtual CheckBox CheckBoxConexiondbo { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170006F7 RID: 1783
		// (get) Token: 0x060010ED RID: 4333 RVA: 0x0010883F File Offset: 0x00106A3F
		// (set) Token: 0x060010EE RID: 4334 RVA: 0x00108849 File Offset: 0x00106A49
		internal virtual CheckBox CheckBoxParametros { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170006F8 RID: 1784
		// (get) Token: 0x060010EF RID: 4335 RVA: 0x00108852 File Offset: 0x00106A52
		// (set) Token: 0x060010F0 RID: 4336 RVA: 0x0010885C File Offset: 0x00106A5C
		internal virtual CheckBox CheckBoxActDesacAutoFactura { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170006F9 RID: 1785
		// (get) Token: 0x060010F1 RID: 4337 RVA: 0x00108865 File Offset: 0x00106A65
		// (set) Token: 0x060010F2 RID: 4338 RVA: 0x0010886F File Offset: 0x00106A6F
		internal virtual CheckBox CheckBoxAsignarProducto { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170006FA RID: 1786
		// (get) Token: 0x060010F3 RID: 4339 RVA: 0x00108878 File Offset: 0x00106A78
		// (set) Token: 0x060010F4 RID: 4340 RVA: 0x00108884 File Offset: 0x00106A84
		internal virtual CheckBox CheckBoxLicencias
		{
			[CompilerGenerated]
			get
			{
				return this._CheckBoxLicencias;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.CheckBoxLicencias_CheckedChanged);
				CheckBox checkBoxLicencias = this._CheckBoxLicencias;
				if (checkBoxLicencias != null)
				{
					checkBoxLicencias.CheckedChanged -= value2;
				}
				this._CheckBoxLicencias = value;
				checkBoxLicencias = this._CheckBoxLicencias;
				if (checkBoxLicencias != null)
				{
					checkBoxLicencias.CheckedChanged += value2;
				}
			}
		}

		// Token: 0x170006FB RID: 1787
		// (get) Token: 0x060010F5 RID: 4341 RVA: 0x001088C7 File Offset: 0x00106AC7
		// (set) Token: 0x060010F6 RID: 4342 RVA: 0x001088D1 File Offset: 0x00106AD1
		internal virtual CheckBox CheckBoxEmail { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170006FC RID: 1788
		// (get) Token: 0x060010F7 RID: 4343 RVA: 0x001088DA File Offset: 0x00106ADA
		// (set) Token: 0x060010F8 RID: 4344 RVA: 0x001088E4 File Offset: 0x00106AE4
		internal virtual CheckBox CheckBoxEliminarReemplazar { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170006FD RID: 1789
		// (get) Token: 0x060010F9 RID: 4345 RVA: 0x001088ED File Offset: 0x00106AED
		// (set) Token: 0x060010FA RID: 4346 RVA: 0x001088F7 File Offset: 0x00106AF7
		internal virtual CheckBox CheckBoxSustituirProductos { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170006FE RID: 1790
		// (get) Token: 0x060010FB RID: 4347 RVA: 0x00108900 File Offset: 0x00106B00
		// (set) Token: 0x060010FC RID: 4348 RVA: 0x0010890A File Offset: 0x00106B0A
		internal virtual CheckBox CheckboxImprimirTickets { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170006FF RID: 1791
		// (get) Token: 0x060010FD RID: 4349 RVA: 0x00108913 File Offset: 0x00106B13
		// (set) Token: 0x060010FE RID: 4350 RVA: 0x0010891D File Offset: 0x00106B1D
		internal virtual CheckBox CheckBoxEmpresaTickets { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x060010FF RID: 4351 RVA: 0x00108926 File Offset: 0x00106B26
		private void BtnVolver_Click(object sender, EventArgs e)
		{
			base.Close();
			MyProject.Forms.main.PanelContenedorForms.Visible = false;
			MyProject.Forms.main.btnUsuariosyPerfiles.BackColor = SystemColors.InactiveCaption;
		}

		// Token: 0x06001100 RID: 4352 RVA: 0x00108960 File Offset: 0x00106B60
		public void DoubleBufferedASD(DataGridView dgv, bool setting)
		{
			Type type = dgv.GetType();
			PropertyInfo property = type.GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic);
			property.SetValue(dgv, setting, null);
		}

		// Token: 0x06001101 RID: 4353 RVA: 0x00108994 File Offset: 0x00106B94
		public void MostrarReporteUsuarios()
		{
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			string text = Conversions.ToString(0);
			string query_conn = "Select a.a,a.b,a.f,a.c,a.d,b.b from D A\r\n                    Inner join E b on b.u = a.f";
			SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(query_conn);
			this.iniciaGridUsuarios();
			this.DoubleBufferedASD(this.dvgUsuarios, true);
			bool hasRows = sqlDataReader.HasRows;
			if (hasRows)
			{
				while (sqlDataReader.Read())
				{
					string text2 = Conversions.ToString(sqlDataReader[0]);
					text = Tools.Desencriptar(sqlDataReader[1].ToString().Trim());
					string text3 = Tools.Desencriptar(sqlDataReader[2].ToString().Trim());
					string text4 = Tools.Desencriptar(sqlDataReader[3].ToString().Trim());
					string text5 = Tools.Desencriptar(sqlDataReader[4].ToString().Trim());
					string text6 = Tools.Desencriptar(sqlDataReader[5].ToString().Trim());
					this.dvgUsuarios.Rows.Add(new object[]
					{
						text2,
						text,
						text3,
						text4,
						text5,
						text6
					});
				}
				sqlDataReader.Close();
			}
		}

		// Token: 0x06001102 RID: 4354 RVA: 0x00108AC0 File Offset: 0x00106CC0
		private void iniciaGridUsuarios()
		{
			this.DoubleBufferedASD(this.dvgUsuarios, true);
			this.dvgUsuarios.Rows.Clear();
			this.dvgUsuarios.ColumnCount = 6;
			this.dvgUsuarios.Columns[0].Name = "ID";
			this.dvgUsuarios.Columns[0].Visible = false;
			this.dvgUsuarios.Columns[0].ReadOnly = true;
			this.dvgUsuarios.Columns[0].Width = 40;
			this.dvgUsuarios.Columns[1].Name = "Nombre";
			this.dvgUsuarios.Columns[1].Width = 100;
			this.dvgUsuarios.Columns[1].ReadOnly = true;
			this.dvgUsuarios.Columns[2].Name = "Perfil";
			this.dvgUsuarios.Columns[2].Width = 90;
			this.dvgUsuarios.Columns[2].ReadOnly = false;
			this.dvgUsuarios.Columns[2].Visible = false;
			this.dvgUsuarios.Columns[3].Name = "Login";
			this.dvgUsuarios.Columns[3].Visible = false;
			this.dvgUsuarios.Columns[3].Width = 95;
			this.dvgUsuarios.Columns[3].ReadOnly = true;
			this.dvgUsuarios.Columns[4].Name = "Password";
			this.dvgUsuarios.Columns[4].Visible = false;
			this.dvgUsuarios.Columns[4].Width = 95;
			this.dvgUsuarios.Columns[4].ReadOnly = true;
			this.dvgUsuarios.Columns[5].Name = "Perfil Asinado";
			this.dvgUsuarios.Columns[5].Visible = true;
			this.dvgUsuarios.Columns[5].Width = 95;
			this.dvgUsuarios.Columns[5].ReadOnly = true;
		}

		// Token: 0x06001103 RID: 4355 RVA: 0x00108D40 File Offset: 0x00106F40
		private void Button1_Click(object sender, EventArgs e)
		{
			this.iniciaGridUsuarios();
			this.MostrarReporteUsuarios();
			this.dvgUsuarios.ClearSelection();
			this.PanelUsuarios.Visible = true;
			this.PanelPerfil.Visible = false;
			this.txtNombreUsuario.Enabled = false;
			this.txtLogin.Enabled = false;
			this.txtContrasena.Enabled = false;
			this.txtconfirmarcontrasena.Enabled = false;
			this.ComboBox1.Enabled = false;
			this.lblCambiarContasena.Visible = false;
			this.btnCambiarContrasena.Visible = false;
			this.btnEliminar.Enabled = false;
			this.btnGuardar.Enabled = false;
			this.btnEditar.Enabled = false;
			this.btnNuevo.Enabled = true;
			this.btnGuardarCambios.Visible = false;
			this.txtNombreUsuario.Text = "";
			this.txtLogin.Text = "";
			this.txtContrasena.Text = "";
			this.txtconfirmarcontrasena.Text = "";
			this.ComboBox1.Text = "";
			this.Button1.BackColor = SystemColors.InactiveCaption;
			this.Button2.BackColor = SystemColors.ActiveCaption;
		}

		// Token: 0x06001104 RID: 4356 RVA: 0x00108E95 File Offset: 0x00107095
		private void FrmUsuariosPerfiles_Load(object sender, EventArgs e)
		{
			this.PanelUsuarios.Visible = false;
			this.PanelPerfil.Visible = false;
			this.PanelPassword.Visible = false;
			this.Button1.PerformClick();
		}

		// Token: 0x06001105 RID: 4357 RVA: 0x000036D5 File Offset: 0x000018D5
		private void dvgUsuarios_CellContentClick(object sender, DataGridViewCellEventArgs e)
		{
		}

		// Token: 0x06001106 RID: 4358 RVA: 0x00108ECC File Offset: 0x001070CC
		private void dvgUsuarios_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
		{
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			int index = this.dvgUsuarios.CurrentRow.Index;
			this.txtNombreUsuario.Text = Conversions.ToString(this.dvgUsuarios.Rows[index].Cells[1].Value);
			this.txtLogin.Text = Conversions.ToString(this.dvgUsuarios.Rows[index].Cells[3].Value);
			this.txtContrasena.Text = Conversions.ToString(this.dvgUsuarios.Rows[index].Cells[4].Value);
			this.txtconfirmarcontrasena.Text = Conversions.ToString(this.dvgUsuarios.Rows[index].Cells[4].Value);
			this.lblidloging.Text = Conversions.ToString(this.dvgUsuarios.Rows[index].Cells[0].Value);
			this.lblIdPerfilUSuario.Text = Conversions.ToString(this.dvgUsuarios.Rows[index].Cells[2].Value);
			string query_conn = "select a.f , b.b  from D A \r\n                    inner join E b on b.u = a.f where a.a = '" + this.lblidloging.Text + "'";
			SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(query_conn);
			bool hasRows = sqlDataReader.HasRows;
			if (hasRows)
			{
				while (sqlDataReader.Read())
				{
					string text = Conversions.ToString(sqlDataReader[1]);
					this.ComboBox1.Text = Tools.Desencriptar(sqlDataReader[1].ToString().Trim());
				}
			}
			sqlDataReader.Close();
			this.dvgUsuarios.ClearSelection();
			this.btnNuevo.Enabled = false;
			this.btnEditar.Enabled = true;
			this.btnEliminar.Enabled = true;
			this.btnCambiarContrasena.Visible = true;
			this.lblCambiarContasena.Visible = true;
		}

		// Token: 0x06001107 RID: 4359 RVA: 0x001090EC File Offset: 0x001072EC
		private void btnNuevo_Click(object sender, EventArgs e)
		{
			this.txtNombreUsuario.Enabled = true;
			this.txtLogin.Enabled = true;
			this.txtContrasena.Enabled = true;
			this.txtconfirmarcontrasena.Enabled = true;
			this.ComboBox1.Enabled = true;
			this.btnGuardar.Enabled = true;
			this.btnGuardarCambios.Visible = false;
			this.btnNuevo.Enabled = false;
			this.lblCambiarContasena.Visible = false;
			this.btnCambiarContrasena.Visible = false;
			this.MostrarComboboxperfil();
		}

		// Token: 0x06001108 RID: 4360 RVA: 0x00109184 File Offset: 0x00107384
		public void MostrarComboboxperfil()
		{
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			string query_conn = "select a , b from E";
			SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(query_conn);
			bool hasRows = sqlDataReader.HasRows;
			if (hasRows)
			{
				while (sqlDataReader.Read())
				{
					string text = Conversions.ToString(sqlDataReader[0]);
					string item = Tools.Desencriptar(sqlDataReader[1].ToString().Trim());
					this.ComboBox1.Items.Add(item);
				}
			}
			sqlDataReader.Close();
		}

		// Token: 0x06001109 RID: 4361 RVA: 0x00109208 File Offset: 0x00107408
		private void Button2_Click(object sender, EventArgs e)
		{
			this.PanelPerfil.Visible = true;
			this.PanelUsuarios.Visible = false;
			this.btnNuevoPerfiles.Enabled = true;
			this.btnGuardarCambiosPerfiles.Visible = false;
			this.btnEditarPerfil.Enabled = false;
			this.btnEliminarPerfil.Enabled = false;
			this.btnGuardarPerfil.Enabled = false;
			this.CheckBoxModificaTicket.Enabled = false;
			this.CheckBoxEliminaFolios.Enabled = false;
			this.CheckBoxEliminarProductos.Enabled = false;
			this.CheckBoxModificaTurnos.Enabled = false;
			this.CheckBoxReportes.Enabled = false;
			this.CheckBoxSOS.Enabled = false;
			this.CheckBoxBitacoraProcesos.Enabled = false;
			this.CheckBoxConfiguracion.Enabled = false;
			this.CheckBoxBaseDeDatos.Enabled = false;
			this.CheckBoxUsuariosPerfiles.Enabled = false;
			this.CheckBoxParametros.Enabled = false;
			this.CheckBoxConexiondbo.Enabled = false;
			this.CheckBoxActDesacAutoFactura.Enabled = false;
			this.CheckBoxAsignarProducto.Enabled = false;
			this.CheckBoxLicencias.Enabled = false;
			this.CheckBoxEmail.Enabled = false;
			this.CheckBoxSustituirProductos.Enabled = false;
			this.CheckBoxEliminarReemplazar.Enabled = false;
			this.CheckBoxEmpresaTickets.Enabled = false;
			this.CheckboxImprimirTickets.Enabled = false;
			this.txtDescripcionPerfil.Enabled = false;
			this.txtDescripcionPerfil.Text = "";
			this.Button2.BackColor = SystemColors.InactiveCaption;
			this.Button1.BackColor = SystemColors.ActiveCaption;
			this.iniciaGriPerfiles();
			this.MostrarPerfiles();
			this.dgvPerfiles.ClearSelection();
		}

		// Token: 0x0600110A RID: 4362 RVA: 0x001093D0 File Offset: 0x001075D0
		private void iniciaGriPerfiles()
		{
			this.DoubleBufferedASD(this.dgvPerfiles, true);
			this.dgvPerfiles.Rows.Clear();
			this.dgvPerfiles.ColumnCount = 22;
			this.dgvPerfiles.Columns[0].Name = "ID";
			this.dgvPerfiles.Columns[0].Visible = false;
			this.dgvPerfiles.Columns[0].ReadOnly = true;
			this.dgvPerfiles.Columns[0].Width = 40;
			this.dgvPerfiles.Columns[1].Name = "Descripcion";
			this.dgvPerfiles.Columns[1].Width = 195;
			this.dgvPerfiles.Columns[1].ReadOnly = true;
			this.dgvPerfiles.Columns[1].Visible = true;
			this.dgvPerfiles.Columns[2].Name = "ModificaTicket";
			this.dgvPerfiles.Columns[2].Width = 95;
			this.dgvPerfiles.Columns[2].ReadOnly = true;
			this.dgvPerfiles.Columns[2].Visible = false;
			this.dgvPerfiles.Columns[3].Name = "EliminaFolios";
			this.dgvPerfiles.Columns[3].Visible = false;
			this.dgvPerfiles.Columns[3].Width = 95;
			this.dgvPerfiles.Columns[3].ReadOnly = true;
			this.dgvPerfiles.Columns[4].Name = "EliminaProductos";
			this.dgvPerfiles.Columns[4].Visible = false;
			this.dgvPerfiles.Columns[4].Width = 95;
			this.dgvPerfiles.Columns[4].ReadOnly = true;
			this.dgvPerfiles.Columns[5].Name = "ModificaTurnos";
			this.dgvPerfiles.Columns[5].Visible = false;
			this.dgvPerfiles.Columns[5].Width = 95;
			this.dgvPerfiles.Columns[5].ReadOnly = true;
			this.dgvPerfiles.Columns[6].Name = "Reportes";
			this.dgvPerfiles.Columns[6].Visible = false;
			this.dgvPerfiles.Columns[6].Width = 95;
			this.dgvPerfiles.Columns[6].ReadOnly = true;
			this.dgvPerfiles.Columns[7].Name = "SOS";
			this.dgvPerfiles.Columns[7].Visible = false;
			this.dgvPerfiles.Columns[7].Width = 95;
			this.dgvPerfiles.Columns[7].ReadOnly = true;
			this.dgvPerfiles.Columns[8].Name = "BitacoraProcesos";
			this.dgvPerfiles.Columns[8].Visible = false;
			this.dgvPerfiles.Columns[8].Width = 95;
			this.dgvPerfiles.Columns[8].ReadOnly = true;
			this.dgvPerfiles.Columns[9].Name = "Configuracion";
			this.dgvPerfiles.Columns[9].Visible = false;
			this.dgvPerfiles.Columns[9].Width = 95;
			this.dgvPerfiles.Columns[9].ReadOnly = true;
			this.dgvPerfiles.Columns[10].Name = "BaseDeDatos";
			this.dgvPerfiles.Columns[10].Visible = false;
			this.dgvPerfiles.Columns[10].Width = 95;
			this.dgvPerfiles.Columns[10].ReadOnly = true;
			this.dgvPerfiles.Columns[11].Name = "Usuarioperfil";
			this.dgvPerfiles.Columns[11].Visible = false;
			this.dgvPerfiles.Columns[11].Width = 95;
			this.dgvPerfiles.Columns[11].ReadOnly = true;
			this.dgvPerfiles.Columns[12].Name = "Parametros";
			this.dgvPerfiles.Columns[12].Visible = false;
			this.dgvPerfiles.Columns[12].Width = 95;
			this.dgvPerfiles.Columns[12].ReadOnly = true;
			this.dgvPerfiles.Columns[13].Name = "Conexiondbo";
			this.dgvPerfiles.Columns[13].Visible = false;
			this.dgvPerfiles.Columns[13].Width = 95;
			this.dgvPerfiles.Columns[13].ReadOnly = true;
			this.dgvPerfiles.Columns[14].Name = "Autofactura";
			this.dgvPerfiles.Columns[14].Visible = false;
			this.dgvPerfiles.Columns[14].Width = 95;
			this.dgvPerfiles.Columns[14].ReadOnly = true;
			this.dgvPerfiles.Columns[15].Name = "Asignar Producto";
			this.dgvPerfiles.Columns[15].Visible = false;
			this.dgvPerfiles.Columns[15].Width = 95;
			this.dgvPerfiles.Columns[15].ReadOnly = true;
			this.dgvPerfiles.Columns[16].Name = "Licencias";
			this.dgvPerfiles.Columns[16].Visible = false;
			this.dgvPerfiles.Columns[16].Width = 95;
			this.dgvPerfiles.Columns[16].ReadOnly = true;
			this.dgvPerfiles.Columns[17].Name = "Email";
			this.dgvPerfiles.Columns[17].Visible = false;
			this.dgvPerfiles.Columns[17].Width = 95;
			this.dgvPerfiles.Columns[17].ReadOnly = true;
			this.dgvPerfiles.Columns[18].Name = "SustituirProd";
			this.dgvPerfiles.Columns[18].Visible = false;
			this.dgvPerfiles.Columns[18].Width = 95;
			this.dgvPerfiles.Columns[18].ReadOnly = true;
			this.dgvPerfiles.Columns[19].Name = "EliminaReemplaza";
			this.dgvPerfiles.Columns[19].Visible = false;
			this.dgvPerfiles.Columns[19].Width = 95;
			this.dgvPerfiles.Columns[19].ReadOnly = true;
			this.dgvPerfiles.Columns[20].Name = "ImprimirTicket";
			this.dgvPerfiles.Columns[20].Visible = false;
			this.dgvPerfiles.Columns[20].Width = 95;
			this.dgvPerfiles.Columns[20].ReadOnly = true;
			this.dgvPerfiles.Columns[21].Name = "Empresa_Ticket";
			this.dgvPerfiles.Columns[21].Visible = false;
			this.dgvPerfiles.Columns[21].Width = 95;
			this.dgvPerfiles.Columns[21].ReadOnly = true;
		}

		// Token: 0x0600110B RID: 4363 RVA: 0x000036D5 File Offset: 0x000018D5
		private void PanelPerfil_Paint(object sender, PaintEventArgs e)
		{
		}

		// Token: 0x0600110C RID: 4364 RVA: 0x00109CF0 File Offset: 0x00107EF0
		public void MostrarPerfiles()
		{
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			string text = Conversions.ToString(0);
			string query_conn = "select a,b,c,d,e,f,g,h,i,j,k,l,m,n,o,p,q,r,s,t,w,x from E";
			SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(query_conn);
			this.iniciaGridUsuarios();
			this.DoubleBufferedASD(this.dvgUsuarios, true);
			bool hasRows = sqlDataReader.HasRows;
			if (hasRows)
			{
				while (sqlDataReader.Read())
				{
					string text2 = Conversions.ToString(sqlDataReader[0]);
					text = Tools.Desencriptar(sqlDataReader[1].ToString().Trim());
					string text3 = Tools.Desencriptar(sqlDataReader[2].ToString().Trim());
					string text4 = Tools.Desencriptar(sqlDataReader[3].ToString().Trim());
					string text5 = Tools.Desencriptar(sqlDataReader[4].ToString().Trim());
					string text6 = Tools.Desencriptar(sqlDataReader[5].ToString().Trim());
					string text7 = Tools.Desencriptar(sqlDataReader[6].ToString().Trim());
					string text8 = Tools.Desencriptar(sqlDataReader[7].ToString().Trim());
					string text9 = Tools.Desencriptar(sqlDataReader[8].ToString().Trim());
					string text10 = Tools.Desencriptar(sqlDataReader[9].ToString().Trim());
					string text11 = Tools.Desencriptar(sqlDataReader[10].ToString().Trim());
					string text12 = Tools.Desencriptar(sqlDataReader[11].ToString().Trim());
					string text13 = Tools.Desencriptar(sqlDataReader[12].ToString().Trim());
					string text14 = Tools.Desencriptar(sqlDataReader[13].ToString().Trim());
					string text15 = Tools.Desencriptar(sqlDataReader[14].ToString().Trim());
					string text16 = Tools.Desencriptar(sqlDataReader[15].ToString().Trim());
					string text17 = Tools.Desencriptar(sqlDataReader[16].ToString().Trim());
					string text18 = Tools.Desencriptar(sqlDataReader[17].ToString().Trim());
					string text19 = Tools.Desencriptar(sqlDataReader[18].ToString().Trim());
					string text20 = Tools.Desencriptar(sqlDataReader[19].ToString().Trim());
					string text21 = Tools.Desencriptar(sqlDataReader[20].ToString().Trim());
					string text22 = Tools.Desencriptar(sqlDataReader[21].ToString().Trim());
					this.dgvPerfiles.Rows.Add(new object[]
					{
						text2,
						text,
						text3,
						text4,
						text5,
						text6,
						text7,
						text8,
						text9,
						text10,
						text11,
						text12,
						text13,
						text14,
						text15,
						text16,
						text17,
						text18,
						text19,
						text20,
						text21,
						text22
					});
				}
				sqlDataReader.Close();
			}
		}

		// Token: 0x0600110D RID: 4365 RVA: 0x0010A008 File Offset: 0x00108208
		private void btnNuevoPerfiles_Click(object sender, EventArgs e)
		{
			this.btnNuevoPerfiles.Enabled = false;
			this.btnGuardarCambiosPerfiles.Visible = false;
			this.btnEditarPerfil.Enabled = false;
			this.btnEliminarPerfil.Enabled = false;
			this.btnGuardarPerfil.Enabled = true;
			this.CheckBoxModificaTicket.Enabled = true;
			this.CheckBoxEliminaFolios.Enabled = true;
			this.CheckBoxEliminarProductos.Enabled = true;
			this.CheckBoxModificaTurnos.Enabled = true;
			this.CheckBoxReportes.Enabled = true;
			this.CheckBoxSOS.Enabled = true;
			this.CheckBoxBitacoraProcesos.Enabled = true;
			this.CheckBoxConfiguracion.Enabled = true;
			this.CheckBoxBaseDeDatos.Enabled = true;
			this.CheckBoxSustituirProductos.Enabled = true;
			this.CheckBoxEliminarReemplazar.Enabled = true;
			this.CheckBoxUsuariosPerfiles.Enabled = true;
			this.CheckBoxParametros.Enabled = true;
			this.CheckBoxConexiondbo.Enabled = true;
			this.CheckBoxActDesacAutoFactura.Enabled = true;
			this.CheckBoxAsignarProducto.Enabled = true;
			this.CheckBoxLicencias.Enabled = true;
			this.CheckBoxEmail.Enabled = true;
			this.CheckboxImprimirTickets.Enabled = true;
			this.CheckBoxEmpresaTickets.Enabled = true;
			this.txtDescripcionPerfil.Enabled = true;
		}

		// Token: 0x0600110E RID: 4366 RVA: 0x0010A168 File Offset: 0x00108368
		private void btnGuardarPerfil_Click(object sender, EventArgs e)
		{
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			string query_conn = "select b from E where b='" + Tools.Encriptar(this.txtDescripcionPerfil.Text.Trim()) + "'";
			SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(query_conn);
			bool hasRows = sqlDataReader.HasRows;
			if (hasRows)
			{
				while (sqlDataReader.Read())
				{
					this.valorvalidacion = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
				}
			}
			bool flag = Operators.CompareString(this.txtDescripcionPerfil.Text, "", false) == 0;
			if (flag)
			{
				Interaction.MsgBox("La descripcion no puede quedar vacia,ingresa al menos un caracter!", MsgBoxStyle.OkOnly, null);
			}
			else
			{
				bool flag2 = Operators.CompareString(this.valorvalidacion, this.txtDescripcionPerfil.Text, false) == 0;
				if (flag2)
				{
					Interaction.MsgBox("Ya este un perfil con ese nombre, verifica la informacion!", MsgBoxStyle.OkOnly, null);
				}
				else
				{
					bool @checked = this.CheckBoxModificaTicket.Checked;
					string text;
					if (@checked)
					{
						text = Conversions.ToString(1);
					}
					else
					{
						text = Conversions.ToString(0);
					}
					bool checked2 = this.CheckBoxEliminaFolios.Checked;
					string text2;
					if (checked2)
					{
						text2 = Conversions.ToString(1);
					}
					else
					{
						text2 = Conversions.ToString(0);
					}
					bool checked3 = this.CheckBoxEliminarProductos.Checked;
					string text3;
					if (checked3)
					{
						text3 = Conversions.ToString(1);
					}
					else
					{
						text3 = Conversions.ToString(0);
					}
					bool checked4 = this.CheckBoxSustituirProductos.Checked;
					string text4;
					if (checked4)
					{
						text4 = Conversions.ToString(1);
					}
					else
					{
						text4 = Conversions.ToString(0);
					}
					bool checked5 = this.CheckBoxEliminarReemplazar.Checked;
					string text5;
					if (checked5)
					{
						text5 = Conversions.ToString(1);
					}
					else
					{
						text5 = Conversions.ToString(0);
					}
					bool checked6 = this.CheckBoxModificaTurnos.Checked;
					string text6;
					if (checked6)
					{
						text6 = Conversions.ToString(1);
					}
					else
					{
						text6 = Conversions.ToString(0);
					}
					bool checked7 = this.CheckBoxReportes.Checked;
					string text7;
					if (checked7)
					{
						text7 = Conversions.ToString(1);
					}
					else
					{
						text7 = Conversions.ToString(0);
					}
					bool checked8 = this.CheckBoxSOS.Checked;
					string text8;
					if (checked8)
					{
						text8 = Conversions.ToString(1);
					}
					else
					{
						text8 = Conversions.ToString(0);
					}
					bool checked9 = this.CheckBoxBitacoraProcesos.Checked;
					string text9;
					if (checked9)
					{
						text9 = Conversions.ToString(1);
					}
					else
					{
						text9 = Conversions.ToString(0);
					}
					bool checked10 = this.CheckBoxConfiguracion.Checked;
					string text10;
					if (checked10)
					{
						text10 = Conversions.ToString(1);
					}
					else
					{
						text10 = Conversions.ToString(0);
					}
					bool checked11 = this.CheckBoxBaseDeDatos.Checked;
					string text11;
					if (checked11)
					{
						text11 = Conversions.ToString(1);
					}
					else
					{
						text11 = Conversions.ToString(0);
					}
					bool checked12 = this.CheckBoxUsuariosPerfiles.Checked;
					string text12;
					if (checked12)
					{
						text12 = Conversions.ToString(1);
					}
					else
					{
						text12 = Conversions.ToString(0);
					}
					bool checked13 = this.CheckBoxParametros.Checked;
					string text13;
					if (checked13)
					{
						text13 = Conversions.ToString(1);
					}
					else
					{
						text13 = Conversions.ToString(0);
					}
					bool checked14 = this.CheckBoxConexiondbo.Checked;
					string text14;
					if (checked14)
					{
						text14 = Conversions.ToString(1);
					}
					else
					{
						text14 = Conversions.ToString(0);
					}
					bool checked15 = this.CheckBoxActDesacAutoFactura.Checked;
					string text15;
					if (checked15)
					{
						text15 = Conversions.ToString(1);
					}
					else
					{
						text15 = Conversions.ToString(0);
					}
					bool checked16 = this.CheckBoxAsignarProducto.Checked;
					string text16;
					if (checked16)
					{
						text16 = Conversions.ToString(1);
					}
					else
					{
						text16 = Conversions.ToString(0);
					}
					bool checked17 = this.CheckBoxLicencias.Checked;
					string text17;
					if (checked17)
					{
						text17 = Conversions.ToString(1);
					}
					else
					{
						text17 = Conversions.ToString(0);
					}
					bool checked18 = this.CheckBoxEmail.Checked;
					string text18;
					if (checked18)
					{
						text18 = Conversions.ToString(1);
					}
					else
					{
						text18 = Conversions.ToString(0);
					}
					bool checked19 = this.CheckboxImprimirTickets.Checked;
					string text19;
					if (checked19)
					{
						text19 = Conversions.ToString(1);
					}
					else
					{
						text19 = Conversions.ToString(0);
					}
					bool checked20 = this.CheckBoxEmpresaTickets.Checked;
					string text20;
					if (checked20)
					{
						text20 = Conversions.ToString(1);
					}
					else
					{
						text20 = Conversions.ToString(0);
					}
					string text21 = Tools.Encriptar(this.txtDescripcionPerfil.Text.Trim());
					query_conn = "select top 1 a from E order by a desc";
					sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(query_conn);
					bool flag3 = sqlDataReader.Read();
					string text22;
					if (flag3)
					{
						text22 = Conversions.ToString(Operators.AddObject(sqlDataReader[0], 1));
					}
					else
					{
						text22 = "1";
					}
					sqlDataReader.Close();
					query_conn = string.Concat(new string[]
					{
						"insert into E (b,c,d,e,f,g,h,i,j,k,l,m,n,o,p,q,r,s,t,u,w,x)\r\n                    VALUES ('",
						text21,
						"','",
						Tools.Encriptar(text.ToString().Trim()),
						"','",
						Tools.Encriptar(text2.ToString().Trim()),
						"','",
						Tools.Encriptar(text3.ToString().Trim()),
						"','",
						Tools.Encriptar(text6.ToString().Trim()),
						"','",
						Tools.Encriptar(text7.ToString().Trim()),
						"','",
						Tools.Encriptar(text8.ToString().Trim()),
						"','",
						Tools.Encriptar(text9.ToString().Trim()),
						"','",
						Tools.Encriptar(text10.ToString().Trim()),
						"','",
						Tools.Encriptar(text11.ToString().Trim()),
						"','",
						Tools.Encriptar(text12.ToString().Trim()),
						"' ,'",
						Tools.Encriptar(text13.ToString().Trim()),
						"','",
						Tools.Encriptar(text14.ToString().Trim()),
						"','",
						Tools.Encriptar(text15.ToString().Trim()),
						"','",
						Tools.Encriptar(text16.ToString().Trim()),
						"','",
						Tools.Encriptar(text17.ToString().Trim()),
						"','",
						Tools.Encriptar(text18.ToString().Trim()),
						"','",
						Tools.Encriptar(text4.ToString().Trim()),
						"','",
						Tools.Encriptar(text5.ToString().Trim()),
						"' , '",
						Tools.Encriptar(text22.ToString().Trim()),
						"', '",
						Tools.Encriptar(text19.ToString().Trim()),
						"', '",
						Tools.Encriptar(text20.ToString().Trim()),
						"')"
					});
					sqlQuery_Conn.execQuery_conn(query_conn);
					this.btnGuardarPerfil.Enabled = false;
					this.btnNuevoPerfiles.Enabled = true;
					this.txtDescripcionPerfil.Text = "";
					this.CheckBoxModificaTicket.Enabled = false;
					this.CheckBoxEliminaFolios.Enabled = false;
					this.CheckBoxEliminarProductos.Enabled = false;
					this.CheckBoxModificaTurnos.Enabled = false;
					this.CheckBoxReportes.Enabled = false;
					this.CheckBoxSOS.Enabled = false;
					this.CheckBoxBitacoraProcesos.Enabled = false;
					this.CheckBoxConfiguracion.Enabled = false;
					this.CheckBoxBaseDeDatos.Enabled = false;
					this.CheckBoxUsuariosPerfiles.Enabled = false;
					this.CheckBoxParametros.Enabled = false;
					this.CheckBoxConexiondbo.Enabled = false;
					this.CheckBoxActDesacAutoFactura.Enabled = false;
					this.CheckBoxAsignarProducto.Enabled = false;
					this.CheckBoxLicencias.Enabled = false;
					this.CheckBoxEmail.Enabled = false;
					this.CheckBoxSustituirProductos.Enabled = false;
					this.CheckBoxEmpresaTickets.Enabled = false;
					this.CheckboxImprimirTickets.Enabled = false;
					this.txtDescripcionPerfil.Enabled = false;
					this.iniciaGriPerfiles();
					this.MostrarPerfiles();
					this.dgvPerfiles.ClearSelection();
				}
			}
			sqlDataReader.Close();
		}

		// Token: 0x0600110F RID: 4367 RVA: 0x0010A99C File Offset: 0x00108B9C
		private void dgvPerfiles_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
		{
			this.CheckBoxModificaTicket.Checked = false;
			this.CheckBoxEliminaFolios.Checked = false;
			this.CheckBoxEliminarProductos.Checked = false;
			this.CheckBoxModificaTurnos.Checked = false;
			this.CheckBoxReportes.Checked = false;
			this.CheckBoxSOS.Checked = false;
			this.CheckBoxBitacoraProcesos.Checked = false;
			this.CheckBoxConfiguracion.Checked = false;
			this.CheckBoxBaseDeDatos.Checked = false;
			this.CheckBoxUsuariosPerfiles.Enabled = false;
			this.CheckBoxParametros.Enabled = false;
			this.CheckBoxConexiondbo.Enabled = false;
			this.CheckBoxActDesacAutoFactura.Enabled = false;
			this.CheckBoxAsignarProducto.Enabled = false;
			this.CheckBoxLicencias.Enabled = false;
			this.CheckBoxEmail.Enabled = false;
			this.CheckBoxSustituirProductos.Enabled = false;
			this.CheckBoxEliminarReemplazar.Enabled = false;
			this.CheckBoxEmpresaTickets.Enabled = false;
			this.CheckboxImprimirTickets.Enabled = false;
			int index = this.dgvPerfiles.CurrentRow.Index;
			this.lblidperfil.Text = Conversions.ToString(this.dgvPerfiles.Rows[index].Cells[0].Value);
			this.txtDescripcionPerfil.Text = Conversions.ToString(this.dgvPerfiles.Rows[index].Cells[1].Value);
			bool flag = Operators.ConditionalCompareObjectEqual(this.dgvPerfiles.Rows[index].Cells[2].Value, 1, false);
			if (flag)
			{
				this.CheckBoxModificaTicket.Checked = true;
			}
			else
			{
				this.CheckBoxModificaTicket.Checked = false;
			}
			bool flag2 = Operators.ConditionalCompareObjectEqual(this.dgvPerfiles.Rows[index].Cells[3].Value, 1, false);
			if (flag2)
			{
				this.CheckBoxEliminaFolios.Checked = true;
			}
			else
			{
				this.CheckBoxEliminaFolios.Checked = false;
			}
			bool flag3 = Operators.ConditionalCompareObjectEqual(this.dgvPerfiles.Rows[index].Cells[4].Value, 1, false);
			if (flag3)
			{
				this.CheckBoxEliminarProductos.Checked = true;
			}
			else
			{
				this.CheckBoxEliminarProductos.Checked = false;
			}
			bool flag4 = Operators.ConditionalCompareObjectEqual(this.dgvPerfiles.Rows[index].Cells[5].Value, 1, false);
			if (flag4)
			{
				this.CheckBoxModificaTurnos.Checked = true;
			}
			else
			{
				this.CheckBoxModificaTurnos.Checked = false;
			}
			bool flag5 = Operators.ConditionalCompareObjectEqual(this.dgvPerfiles.Rows[index].Cells[6].Value, 1, false);
			if (flag5)
			{
				this.CheckBoxReportes.Checked = true;
			}
			else
			{
				this.CheckBoxReportes.Checked = false;
			}
			bool flag6 = Operators.ConditionalCompareObjectEqual(this.dgvPerfiles.Rows[index].Cells[7].Value, 1, false);
			if (flag6)
			{
				this.CheckBoxSOS.Checked = true;
			}
			else
			{
				this.CheckBoxSOS.Checked = false;
			}
			bool flag7 = Operators.ConditionalCompareObjectEqual(this.dgvPerfiles.Rows[index].Cells[8].Value, 1, false);
			if (flag7)
			{
				this.CheckBoxBitacoraProcesos.Checked = true;
			}
			else
			{
				this.CheckBoxBitacoraProcesos.Checked = false;
			}
			bool flag8 = Operators.ConditionalCompareObjectEqual(this.dgvPerfiles.Rows[index].Cells[9].Value, 1, false);
			if (flag8)
			{
				this.CheckBoxConfiguracion.Checked = true;
			}
			else
			{
				this.CheckBoxConfiguracion.Checked = false;
				this.GroupBox1.Enabled = false;
			}
			bool flag9 = Operators.ConditionalCompareObjectEqual(this.dgvPerfiles.Rows[index].Cells[10].Value, 1, false);
			if (flag9)
			{
				this.CheckBoxBaseDeDatos.Checked = true;
			}
			else
			{
				this.CheckBoxBaseDeDatos.Checked = false;
			}
			bool flag10 = Operators.ConditionalCompareObjectEqual(this.dgvPerfiles.Rows[index].Cells[11].Value, 1, false);
			if (flag10)
			{
				this.CheckBoxUsuariosPerfiles.Checked = true;
			}
			else
			{
				this.CheckBoxUsuariosPerfiles.Checked = false;
			}
			bool flag11 = Operators.ConditionalCompareObjectEqual(this.dgvPerfiles.Rows[index].Cells[12].Value, 1, false);
			if (flag11)
			{
				this.CheckBoxParametros.Checked = true;
			}
			else
			{
				this.CheckBoxParametros.Checked = false;
			}
			bool flag12 = Operators.ConditionalCompareObjectEqual(this.dgvPerfiles.Rows[index].Cells[13].Value, 1, false);
			if (flag12)
			{
				this.CheckBoxConexiondbo.Checked = true;
			}
			else
			{
				this.CheckBoxConexiondbo.Checked = false;
			}
			bool flag13 = Operators.ConditionalCompareObjectEqual(this.dgvPerfiles.Rows[index].Cells[14].Value, 1, false);
			if (flag13)
			{
				this.CheckBoxActDesacAutoFactura.Checked = true;
			}
			else
			{
				this.CheckBoxActDesacAutoFactura.Checked = false;
			}
			bool flag14 = Operators.ConditionalCompareObjectEqual(this.dgvPerfiles.Rows[index].Cells[15].Value, 1, false);
			if (flag14)
			{
				this.CheckBoxAsignarProducto.Checked = true;
			}
			else
			{
				this.CheckBoxAsignarProducto.Checked = false;
			}
			bool flag15 = Operators.ConditionalCompareObjectEqual(this.dgvPerfiles.Rows[index].Cells[16].Value, 1, false);
			if (flag15)
			{
				this.CheckBoxLicencias.Checked = true;
			}
			else
			{
				this.CheckBoxLicencias.Checked = false;
			}
			bool flag16 = Operators.ConditionalCompareObjectEqual(this.dgvPerfiles.Rows[index].Cells[17].Value, 1, false);
			if (flag16)
			{
				this.CheckBoxEmail.Checked = true;
			}
			else
			{
				this.CheckBoxEmail.Checked = false;
			}
			bool flag17 = Operators.ConditionalCompareObjectEqual(this.dgvPerfiles.Rows[index].Cells[18].Value, 1, false);
			if (flag17)
			{
				this.CheckBoxSustituirProductos.Checked = true;
			}
			else
			{
				this.CheckBoxSustituirProductos.Checked = false;
			}
			bool flag18 = Operators.ConditionalCompareObjectEqual(this.dgvPerfiles.Rows[index].Cells[19].Value, 1, false);
			if (flag18)
			{
				this.CheckBoxEliminarReemplazar.Checked = true;
			}
			else
			{
				this.CheckBoxEliminarReemplazar.Checked = false;
			}
			bool flag19 = Operators.ConditionalCompareObjectEqual(this.dgvPerfiles.Rows[index].Cells[20].Value, 1, false);
			if (flag19)
			{
				this.CheckboxImprimirTickets.Checked = true;
			}
			else
			{
				this.CheckboxImprimirTickets.Checked = false;
			}
			bool flag20 = Operators.ConditionalCompareObjectEqual(this.dgvPerfiles.Rows[index].Cells[21].Value, 1, false);
			if (flag20)
			{
				this.CheckBoxEmpresaTickets.Checked = true;
			}
			else
			{
				this.CheckBoxEmpresaTickets.Checked = false;
			}
			this.dgvPerfiles.ClearSelection();
			this.btnNuevoPerfiles.Enabled = false;
			this.btnEditarPerfil.Enabled = true;
			this.btnEliminarPerfil.Enabled = true;
		}

		// Token: 0x06001110 RID: 4368 RVA: 0x0010B1D4 File Offset: 0x001093D4
		private void btnEditarPerfil_Click(object sender, EventArgs e)
		{
			this.CheckBoxModificaTicket.Enabled = true;
			this.CheckBoxEliminaFolios.Enabled = true;
			this.CheckBoxEliminarProductos.Enabled = true;
			this.CheckBoxModificaTurnos.Enabled = true;
			this.CheckBoxReportes.Enabled = true;
			this.CheckBoxSOS.Enabled = true;
			this.CheckBoxBitacoraProcesos.Enabled = true;
			this.CheckBoxConfiguracion.Enabled = true;
			this.CheckBoxBaseDeDatos.Enabled = true;
			this.CheckBoxSustituirProductos.Enabled = true;
			this.CheckBoxEliminarReemplazar.Enabled = true;
			this.CheckBoxUsuariosPerfiles.Enabled = true;
			this.CheckBoxParametros.Enabled = true;
			this.CheckBoxConexiondbo.Enabled = true;
			this.CheckBoxActDesacAutoFactura.Enabled = true;
			this.CheckBoxAsignarProducto.Enabled = true;
			this.CheckBoxLicencias.Enabled = true;
			this.CheckBoxEmail.Enabled = true;
			this.CheckboxImprimirTickets.Enabled = true;
			this.CheckBoxEmpresaTickets.Enabled = true;
			this.txtDescripcionPerfil.Enabled = true;
			this.btnEliminarPerfil.Enabled = false;
			this.btnGuardarCambiosPerfiles.Visible = true;
			this.btnGuardarPerfil.Visible = false;
			this.txtDescripcionPerfil.Enabled = false;
			this.btnEditarPerfil.Enabled = false;
		}

		// Token: 0x06001111 RID: 4369 RVA: 0x0010B334 File Offset: 0x00109534
		private void btnGuardarCambiosPerfiles_Click(object sender, EventArgs e)
		{
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			bool @checked = this.CheckBoxModificaTicket.Checked;
			string text;
			if (@checked)
			{
				text = Conversions.ToString(1);
			}
			else
			{
				text = Conversions.ToString(0);
			}
			bool checked2 = this.CheckBoxEliminaFolios.Checked;
			string text2;
			if (checked2)
			{
				text2 = Conversions.ToString(1);
			}
			else
			{
				text2 = Conversions.ToString(0);
			}
			bool checked3 = this.CheckBoxSustituirProductos.Checked;
			string text3;
			if (checked3)
			{
				text3 = Conversions.ToString(1);
			}
			else
			{
				text3 = Conversions.ToString(0);
			}
			bool checked4 = this.CheckBoxEliminarReemplazar.Checked;
			string text4;
			if (checked4)
			{
				text4 = Conversions.ToString(1);
			}
			else
			{
				text4 = Conversions.ToString(0);
			}
			bool checked5 = this.CheckBoxEliminarProductos.Checked;
			string text5;
			if (checked5)
			{
				text5 = Conversions.ToString(1);
			}
			else
			{
				text5 = Conversions.ToString(0);
			}
			bool checked6 = this.CheckBoxModificaTurnos.Checked;
			string text6;
			if (checked6)
			{
				text6 = Conversions.ToString(1);
			}
			else
			{
				text6 = Conversions.ToString(0);
			}
			bool checked7 = this.CheckBoxReportes.Checked;
			string text7;
			if (checked7)
			{
				text7 = Conversions.ToString(1);
			}
			else
			{
				text7 = Conversions.ToString(0);
			}
			bool checked8 = this.CheckBoxSOS.Checked;
			string text8;
			if (checked8)
			{
				text8 = Conversions.ToString(1);
			}
			else
			{
				text8 = Conversions.ToString(0);
			}
			bool checked9 = this.CheckBoxBitacoraProcesos.Checked;
			string text9;
			if (checked9)
			{
				text9 = Conversions.ToString(1);
			}
			else
			{
				text9 = Conversions.ToString(0);
			}
			bool checked10 = this.CheckBoxConfiguracion.Checked;
			string text10;
			if (checked10)
			{
				text10 = Conversions.ToString(1);
			}
			else
			{
				text10 = Conversions.ToString(0);
			}
			bool checked11 = this.CheckBoxBaseDeDatos.Checked;
			string text11;
			if (checked11)
			{
				text11 = Conversions.ToString(1);
			}
			else
			{
				text11 = Conversions.ToString(0);
			}
			bool checked12 = this.CheckBoxUsuariosPerfiles.Checked;
			string text12;
			if (checked12)
			{
				text12 = Conversions.ToString(1);
			}
			else
			{
				text12 = Conversions.ToString(0);
			}
			bool checked13 = this.CheckBoxParametros.Checked;
			string text13;
			if (checked13)
			{
				text13 = Conversions.ToString(1);
			}
			else
			{
				text13 = Conversions.ToString(0);
			}
			bool checked14 = this.CheckBoxConexiondbo.Checked;
			string text14;
			if (checked14)
			{
				text14 = Conversions.ToString(1);
			}
			else
			{
				text14 = Conversions.ToString(0);
			}
			bool checked15 = this.CheckBoxActDesacAutoFactura.Checked;
			string text15;
			if (checked15)
			{
				text15 = Conversions.ToString(1);
			}
			else
			{
				text15 = Conversions.ToString(0);
			}
			bool checked16 = this.CheckBoxAsignarProducto.Checked;
			string text16;
			if (checked16)
			{
				text16 = Conversions.ToString(1);
			}
			else
			{
				text16 = Conversions.ToString(0);
			}
			bool checked17 = this.CheckBoxLicencias.Checked;
			string text17;
			if (checked17)
			{
				text17 = Conversions.ToString(1);
			}
			else
			{
				text17 = Conversions.ToString(0);
			}
			bool checked18 = this.CheckBoxEmail.Checked;
			string text18;
			if (checked18)
			{
				text18 = Conversions.ToString(1);
			}
			else
			{
				text18 = Conversions.ToString(0);
			}
			bool checked19 = this.CheckboxImprimirTickets.Checked;
			string text19;
			if (checked19)
			{
				text19 = Conversions.ToString(1);
			}
			else
			{
				text19 = Conversions.ToString(0);
			}
			bool checked20 = this.CheckBoxEmpresaTickets.Checked;
			string text20;
			if (checked20)
			{
				text20 = Conversions.ToString(1);
			}
			else
			{
				text20 = Conversions.ToString(0);
			}
			string query_conn = string.Concat(new string[]
			{
				"update E set b = '",
				Tools.Encriptar(this.txtDescripcionPerfil.Text.Trim()),
				"', c= '",
				Tools.Encriptar(text.ToString().Trim()),
				"', d='",
				Tools.Encriptar(text2.ToString().Trim()),
				"', e='",
				Tools.Encriptar(text5.ToString().Trim()),
				"', f='",
				Tools.Encriptar(text6.ToString().Trim()),
				"', g='",
				Tools.Encriptar(text7.ToString().Trim()),
				"', h = '",
				Tools.Encriptar(text8.ToString().Trim()),
				"', i='",
				Tools.Encriptar(text9.ToString().Trim()),
				"', j='",
				Tools.Encriptar(text10.ToString().Trim()),
				"', k='",
				Tools.Encriptar(text11.ToString().Trim()),
				"', l='",
				Tools.Encriptar(text12.ToString().Trim()),
				"', m='",
				Tools.Encriptar(text13.ToString().Trim()),
				"', n='",
				Tools.Encriptar(text14.ToString().Trim()),
				"', o='",
				Tools.Encriptar(text15.ToString().Trim()),
				"', p='",
				Tools.Encriptar(text16.ToString().Trim()),
				"', q='",
				Tools.Encriptar(text17.ToString().Trim()),
				"', r='",
				Tools.Encriptar(text18.ToString().Trim()),
				"' , s ='",
				Tools.Encriptar(text3.ToString().Trim()),
				"' ,  t ='",
				Tools.Encriptar(text4.ToString().Trim()),
				"' ,w ='",
				Tools.Encriptar(text19.ToString().Trim()),
				"' , X = '",
				Tools.Encriptar(text20.ToString().Trim()),
				"' where a=",
				this.lblidperfil.Text
			}) ?? "";
			sqlQuery_Conn.execQuery_conn(query_conn);
			this.btnNuevoPerfiles.Enabled = true;
			this.btnGuardarPerfil.Visible = true;
			this.btnGuardarCambiosPerfiles.Visible = false;
			this.CheckBoxModificaTicket.Enabled = false;
			this.CheckBoxEliminaFolios.Enabled = false;
			this.CheckBoxEliminarProductos.Enabled = false;
			this.CheckBoxModificaTurnos.Enabled = false;
			this.CheckBoxReportes.Enabled = false;
			this.CheckBoxSOS.Enabled = false;
			this.CheckBoxBitacoraProcesos.Enabled = false;
			this.CheckBoxConfiguracion.Enabled = false;
			this.CheckBoxBaseDeDatos.Enabled = false;
			this.CheckBoxUsuariosPerfiles.Enabled = false;
			this.CheckBoxParametros.Enabled = false;
			this.CheckBoxConexiondbo.Enabled = false;
			this.CheckBoxActDesacAutoFactura.Enabled = false;
			this.CheckBoxAsignarProducto.Enabled = false;
			this.CheckBoxLicencias.Enabled = false;
			this.CheckBoxEmail.Enabled = false;
			this.CheckBoxSustituirProductos.Enabled = false;
			this.CheckBoxEliminarReemplazar.Enabled = false;
			this.CheckboxImprimirTickets.Enabled = false;
			this.CheckBoxEmpresaTickets.Enabled = false;
			this.txtDescripcionPerfil.Enabled = false;
			this.txtDescripcionPerfil.Text = "";
			this.iniciaGriPerfiles();
			this.MostrarPerfiles();
			this.dgvPerfiles.ClearSelection();
		}

		// Token: 0x06001112 RID: 4370 RVA: 0x0010BA44 File Offset: 0x00109C44
		private void btnEliminarPerfil_Click(object sender, EventArgs e)
		{
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			object obj = "SE ELIMINARÁ EL PERFIL " + this.txtDescripcionPerfil.Text + " , si algun usuario tenia este perfil tendras que asignarle uno nuevo, Deseas continuar?";
			object value = 276;
			object obj2 = "ATENCIÓN!!!";
			object left = Interaction.MsgBox(RuntimeHelpers.GetObjectValue(obj), (MsgBoxStyle)Conversions.ToInteger(value), RuntimeHelpers.GetObjectValue(obj2));
			bool flag = Operators.ConditionalCompareObjectEqual(left, MsgBoxResult.Yes, false);
			if (flag)
			{
				string query_conn = "Delete from E where a='" + this.lblidperfil.Text + "'";
				sqlQuery_Conn.execQuery_conn(query_conn);
				this.iniciaGriPerfiles();
				this.MostrarPerfiles();
				this.btnEliminarPerfil.Enabled = false;
				this.btnEditarPerfil.Enabled = false;
				this.btnNuevoPerfiles.Enabled = true;
				this.CheckBoxModificaTicket.Enabled = false;
				this.CheckBoxEliminaFolios.Enabled = false;
				this.CheckBoxEliminarProductos.Enabled = false;
				this.CheckBoxModificaTurnos.Enabled = false;
				this.CheckBoxReportes.Enabled = false;
				this.CheckBoxSOS.Enabled = false;
				this.CheckBoxBitacoraProcesos.Enabled = false;
				this.CheckBoxConfiguracion.Enabled = false;
				this.CheckBoxBaseDeDatos.Enabled = false;
				this.CheckBoxUsuariosPerfiles.Enabled = false;
				this.CheckBoxParametros.Enabled = false;
				this.CheckBoxConexiondbo.Enabled = false;
				this.CheckBoxActDesacAutoFactura.Enabled = false;
				this.CheckBoxAsignarProducto.Enabled = false;
				this.CheckBoxLicencias.Enabled = false;
				this.CheckBoxEmail.Enabled = false;
				this.CheckBoxSustituirProductos.Enabled = false;
				this.CheckBoxEliminarReemplazar.Enabled = false;
				this.CheckboxImprimirTickets.Enabled = false;
				this.CheckBoxEmpresaTickets.Enabled = false;
				this.txtDescripcionPerfil.Enabled = false;
				this.txtDescripcionPerfil.Text = "";
				this.dgvPerfiles.ClearSelection();
			}
		}

		// Token: 0x06001113 RID: 4371 RVA: 0x0010BC48 File Offset: 0x00109E48
		private void btnGuardar_Click(object sender, EventArgs e)
		{
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			string query_conn = "select b  from D where b='" + Tools.Encriptar(this.txtNombreUsuario.Text.Trim()) + "'";
			SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(query_conn);
			bool flag = sqlDataReader.Read();
			if (flag)
			{
				this.nombre = Conversions.ToString(sqlDataReader[0]);
				this.lblNombreusuario.Text = this.nombre;
			}
			sqlDataReader.Close();
			query_conn = "select c  from D where C ='" + Tools.Encriptar(this.txtLogin.Text.Trim()) + "'";
			sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(query_conn);
			bool flag2 = sqlDataReader.Read();
			if (flag2)
			{
				this.login = Conversions.ToString(sqlDataReader[0]);
				this.lblloging.Text = this.login;
			}
			sqlDataReader.Close();
			query_conn = "select d  from d where d = '" + Tools.Encriptar(this.txtContrasena.Text.Trim()) + "'";
			sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(query_conn);
			bool flag3 = sqlDataReader.Read();
			if (flag3)
			{
				this.password = Conversions.ToString(sqlDataReader[0]);
				this.lblcontrasena.Text = this.password;
			}
			sqlDataReader.Close();
			bool flag4 = Operators.CompareString(this.lblloging.Text, Tools.Encriptar(this.txtLogin.Text.Trim()), false) == 0;
			if (flag4)
			{
				Interaction.MsgBox("No puedes utilizar este login,intenta con otro!", MsgBoxStyle.OkOnly, null);
			}
			else
			{
				bool flag5 = Operators.CompareString(this.lblNombreusuario.Text, this.txtNombreUsuario.Text, false) == 0;
				if (flag5)
				{
					Interaction.MsgBox("No puedes utilizar este nombre de usuario ,inteneta con otro!", MsgBoxStyle.OkOnly, null);
				}
				else
				{
					bool flag6 = Operators.CompareString(this.lblcontrasena.Text, Tools.Encriptar(this.txtContrasena.Text.Trim()), false) == 0;
					if (flag6)
					{
						Interaction.MsgBox("Esa contraseña con se puede asignar , intenta con otra!", MsgBoxStyle.OkOnly, null);
					}
					else
					{
						bool flag7 = Operators.CompareString(this.txtLogin.Text, "", false) == 0;
						if (flag7)
						{
							Interaction.MsgBox("El campo login no puede quedar vacio", MsgBoxStyle.OkOnly, null);
						}
						else
						{
							bool flag8 = Operators.CompareString(this.txtNombreUsuario.Text, "", false) == 0;
							if (flag8)
							{
								Interaction.MsgBox("El campo nombre de usario no puede quedar vacio!", MsgBoxStyle.OkOnly, null);
							}
							else
							{
								bool flag9 = Operators.CompareString(this.txtContrasena.Text, "", false) == 0;
								if (flag9)
								{
									Interaction.MsgBox("El campo contraseña no puede quedar vacio!", MsgBoxStyle.OkOnly, null);
								}
								else
								{
									bool flag10 = Operators.CompareString(this.txtconfirmarcontrasena.Text, "", false) == 0;
									if (flag10)
									{
										Interaction.MsgBox("El campo confirmacion de la contraseña no puede quedar vacio!", MsgBoxStyle.OkOnly, null);
									}
									else
									{
										bool flag11 = Operators.CompareString(this.ComboBox1.Text, "", false) == 0;
										if (flag11)
										{
											Interaction.MsgBox("El campo perfil no puede quedar vacio!", MsgBoxStyle.OkOnly, null);
										}
										else
										{
											bool flag12 = Operators.CompareString(this.txtContrasena.Text, this.txtconfirmarcontrasena.Text, false) != 0;
											if (flag12)
											{
												Interaction.MsgBox("Las contraseñas no coinciden,verifica la informacion", MsgBoxStyle.OkOnly, null);
											}
											else
											{
												string text = "0";
												string text2 = "0";
												text = Tools.Encriptar(text.ToString().Trim());
												text2 = Tools.Encriptar(text2.ToString().Trim());
												query_conn = string.Concat(new string[]
												{
													"Insert into D (b,c,d,e,f,g) values ('",
													Tools.Encriptar(this.txtNombreUsuario.Text.Trim()),
													"','",
													Tools.Encriptar(this.txtLogin.Text.Trim()),
													"','",
													Tools.Encriptar(this.txtContrasena.Text.Trim()),
													"','",
													text.ToString(),
													"','",
													Tools.Encriptar(this.lblIdPerfilUSuario.Text.Trim()),
													"','",
													text2.ToString(),
													"')"
												});
												sqlQuery_Conn.execQuery_conn(query_conn);
												this.txtNombreUsuario.Text = " ";
												this.txtLogin.Text = "";
												this.txtContrasena.Text = "";
												this.txtconfirmarcontrasena.Text = "";
												this.ComboBox1.SelectedValue = "";
												this.btnGuardar.Enabled = false;
												this.btnNuevo.Enabled = true;
												this.txtNombreUsuario.Enabled = false;
												this.txtLogin.Enabled = false;
												this.txtContrasena.Enabled = false;
												this.txtconfirmarcontrasena.Enabled = false;
												this.ComboBox1.Items.Clear();
												this.ComboBox1.Enabled = false;
												this.iniciaGridUsuarios();
												this.MostrarReporteUsuarios();
												this.dvgUsuarios.ClearSelection();
											}
										}
									}
								}
							}
						}
					}
				}
			}
			sqlDataReader.Close();
		}

		// Token: 0x06001114 RID: 4372 RVA: 0x000036D5 File Offset: 0x000018D5
		private void dvgUsuarios_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
		{
		}

		// Token: 0x06001115 RID: 4373 RVA: 0x0010C168 File Offset: 0x0010A368
		private void ComboBox1_SelectedIndexChanged(object sender, EventArgs e)
		{
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			string query_conn = "select a from E where b = '" + Tools.Encriptar(this.ComboBox1.SelectedItem.ToString().Trim()) + "'";
			SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(query_conn);
			while (sqlDataReader.Read())
			{
				this.lblIdPerfilUSuario.Text = Conversions.ToString(sqlDataReader[0]);
			}
			sqlDataReader.Close();
		}

		// Token: 0x06001116 RID: 4374 RVA: 0x0010C1E0 File Offset: 0x0010A3E0
		private void btnEditar_Click(object sender, EventArgs e)
		{
			this.txtNombreUsuario.Enabled = false;
			this.txtContrasena.Enabled = false;
			this.txtLogin.Enabled = false;
			this.txtContrasena.Enabled = false;
			this.txtconfirmarcontrasena.Enabled = false;
			this.ComboBox1.Enabled = true;
			this.MostrarComboboxperfil();
			this.btnEditar.Enabled = false;
			this.btnEliminar.Enabled = false;
			this.btnGuardarCambios.Visible = true;
			this.btnGuardarCambios.Enabled = true;
			this.btnGuardar.Visible = false;
			this.lblCambiarContasena.Visible = false;
			this.btnCambiarContrasena.Visible = false;
		}

		// Token: 0x06001117 RID: 4375 RVA: 0x0010C2A0 File Offset: 0x0010A4A0
		private void btnGuardarCambios_Click(object sender, EventArgs e)
		{
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			string query_conn = "select b , c , d, a from D";
			SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(query_conn);
			bool hasRows = sqlDataReader.HasRows;
			if (hasRows)
			{
				while (sqlDataReader.Read())
				{
					this.nombre = Conversions.ToString(sqlDataReader[0]);
					this.login = Conversions.ToString(sqlDataReader[1]);
					this.password = Conversions.ToString(sqlDataReader[2]);
				}
				bool flag = Operators.CompareString(Tools.Encriptar(this.txtContrasena.Text.Trim()), Tools.Encriptar(this.txtconfirmarcontrasena.Text.Trim()), false) != 0;
				if (flag)
				{
					Interaction.MsgBox("Las contraseñas no coinciden,verifica la informacion!", MsgBoxStyle.OkOnly, null);
				}
				else
				{
					bool flag2 = Operators.CompareString(this.txtLogin.Text, "", false) == 0;
					if (flag2)
					{
						Interaction.MsgBox("El campo login no puede quedar vacio!", MsgBoxStyle.OkOnly, null);
					}
					else
					{
						bool flag3 = Operators.CompareString(this.txtContrasena.Text, "", false) == 0;
						if (flag3)
						{
							Interaction.MsgBox("El campo contraseña no puede quedar vacio!", MsgBoxStyle.OkOnly, null);
						}
						else
						{
							bool flag4 = Operators.CompareString(this.txtconfirmarcontrasena.Text, "", false) == 0;
							if (flag4)
							{
								Interaction.MsgBox("El campo confirmacion de la contraseña no puede quedar vacio!", MsgBoxStyle.OkOnly, null);
							}
							else
							{
								query_conn = string.Concat(new string[]
								{
									"update D set c = '",
									Tools.Encriptar(this.txtLogin.Text.Trim()),
									"', d = '",
									Tools.Encriptar(this.txtContrasena.Text.Trim()),
									"', f = '",
									Tools.Encriptar(this.lblIdPerfilUSuario.Text.Trim()),
									"' where a='",
									this.lblidloging.Text,
									"'"
								});
								sqlQuery_Conn.execQuery_conn(query_conn);
								this.iniciaGridUsuarios();
								this.MostrarReporteUsuarios();
								this.txtDescripcionPerfil.Text = "";
								this.txtLogin.Text = "";
								this.txtContrasena.Text = "";
								this.txtNombreUsuario.Text = "";
								this.txtconfirmarcontrasena.Text = "";
								this.ComboBox1.Text = "";
								this.lblCambiarContasena.Visible = false;
								this.btnCambiarContrasena.Visible = false;
								this.txtDescripcionPerfil.Enabled = false;
								this.txtLogin.Enabled = false;
								this.txtContrasena.Enabled = false;
								this.txtconfirmarcontrasena.Enabled = false;
								this.ComboBox1.Enabled = false;
								this.btnGuardarCambios.Enabled = false;
								this.btnGuardarCambios.Visible = false;
								this.btnGuardar.Visible = true;
								this.ComboBox1.Items.Clear();
								this.btnNuevo.Enabled = true;
							}
						}
					}
				}
			}
			sqlDataReader.Close();
		}

		// Token: 0x06001118 RID: 4376 RVA: 0x0010C5B0 File Offset: 0x0010A7B0
		private void btnEliminar_Click(object sender, EventArgs e)
		{
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			object obj = "SE ELIMINARÁ EL Usuario " + this.txtNombreUsuario.Text + " , Deseas continuar?";
			object value = 276;
			object obj2 = "ATENCIÓN!!!";
			object left = Interaction.MsgBox(RuntimeHelpers.GetObjectValue(obj), (MsgBoxStyle)Conversions.ToInteger(value), RuntimeHelpers.GetObjectValue(obj2));
			bool flag = Operators.ConditionalCompareObjectEqual(left, MsgBoxResult.Yes, false);
			if (flag)
			{
				string query_conn = "Delete from D where a='" + Tools.Encriptar(this.lblidloging.Text.Trim()) + "'";
				sqlQuery_Conn.execQuery_conn(query_conn);
				this.btnEliminar.Enabled = false;
				this.btnEditar.Enabled = false;
				this.btnNuevo.Enabled = true;
				this.txtNombreUsuario.Enabled = false;
				this.txtNombreUsuario.Text = "";
				this.txtLogin.Text = "";
				this.txtLogin.Enabled = false;
				this.txtContrasena.Text = "";
				this.txtContrasena.Enabled = false;
				this.txtconfirmarcontrasena.Enabled = false;
				this.txtconfirmarcontrasena.Text = "";
				this.ComboBox1.Items.Clear();
				this.ComboBox1.Text = "";
				this.dvgUsuarios.ClearSelection();
				this.iniciaGridUsuarios();
				this.MostrarReporteUsuarios();
				this.btnCambiarContrasena.Visible = false;
				this.lblCambiarContasena.Visible = false;
			}
			else
			{
				this.btnEliminar.Enabled = true;
			}
		}

		// Token: 0x06001119 RID: 4377 RVA: 0x0010C75B File Offset: 0x0010A95B
		private void PictureBox1_Click(object sender, EventArgs e)
		{
			this.PanelPassword.Visible = false;
			this.txtCambiarContrasena.Text = "";
			this.txtCambiarContrasenaConfirmar.Text = "";
		}

		// Token: 0x0600111A RID: 4378 RVA: 0x0010C78D File Offset: 0x0010A98D
		private void btnCambiarContrasena_Click(object sender, EventArgs e)
		{
			this.PanelPassword.Visible = true;
		}

		// Token: 0x0600111B RID: 4379 RVA: 0x0010C7A0 File Offset: 0x0010A9A0
		private void PictureBox2_Click(object sender, EventArgs e)
		{
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			string query_conn = "select d from D where d='" + Tools.Encriptar(this.txtCambiarContrasena.Text.Trim()) + "'";
			SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(query_conn);
			bool hasRows = sqlDataReader.HasRows;
			if (hasRows)
			{
				while (sqlDataReader.Read())
				{
					this.passwordcambiar = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
				}
			}
			bool flag = Operators.CompareString(this.txtCambiarContrasena.Text, "", false) == 0;
			if (flag)
			{
				Interaction.MsgBox("El campo contraseña no puede quedar vacio!", MsgBoxStyle.OkOnly, null);
			}
			else
			{
				bool flag2 = Operators.CompareString(this.txtCambiarContrasenaConfirmar.Text, "", false) == 0;
				if (flag2)
				{
					Interaction.MsgBox("El campo confirmacion de la contraseña no puede quedar vacio!", MsgBoxStyle.OkOnly, null);
				}
				else
				{
					bool flag3 = Operators.CompareString(this.txtCambiarContrasena.Text, this.txtCambiarContrasenaConfirmar.Text, false) != 0;
					if (flag3)
					{
						Interaction.MsgBox("Las contraseñas no coinciden,verifica la informacion!", MsgBoxStyle.OkOnly, null);
					}
					else
					{
						bool flag4 = Operators.CompareString(this.txtCambiarContrasena.Text, this.passwordcambiar, false) == 0;
						if (flag4)
						{
							Interaction.MsgBox("Esa contraseña con se puede asignar , intenta con otra!", MsgBoxStyle.OkOnly, null);
						}
						else
						{
							query_conn = string.Concat(new string[]
							{
								"Update D set D = '",
								Tools.Encriptar(this.txtCambiarContrasena.Text.Trim()),
								"' where a = '",
								this.lblidloging.Text,
								"'"
							});
							sqlQuery_Conn.execQuery_conn(query_conn);
							this.iniciaGridUsuarios();
							this.MostrarReporteUsuarios();
							this.btnCambiarContrasena.Visible = false;
							this.lblCambiarContasena.Visible = false;
							this.btnEditar.Enabled = false;
							this.btnEliminar.Enabled = false;
							this.txtCambiarContrasena.Text = "";
							this.txtCambiarContrasenaConfirmar.Text = "";
							this.PanelPassword.Visible = false;
							this.dvgUsuarios.ClearSelection();
						}
					}
				}
			}
			sqlDataReader.Close();
		}

		// Token: 0x0600111C RID: 4380 RVA: 0x000036D5 File Offset: 0x000018D5
		private void txtCambiarContrasena_TextChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x0600111D RID: 4381 RVA: 0x000036D5 File Offset: 0x000018D5
		private void txtCambiarContrasenaConfirmar_TextChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x0600111E RID: 4382 RVA: 0x0010C9C4 File Offset: 0x0010ABC4
		private void txtCambiarContrasena_Click(object sender, EventArgs e)
		{
			this.txtCambiarContrasena.SelectAll();
		}

		// Token: 0x0600111F RID: 4383 RVA: 0x0010C9D3 File Offset: 0x0010ABD3
		private void txtCambiarContrasenaConfirmar_Click(object sender, EventArgs e)
		{
			this.txtCambiarContrasenaConfirmar.SelectAll();
		}

		// Token: 0x06001120 RID: 4384 RVA: 0x0010C9E4 File Offset: 0x0010ABE4
		private void CheckBoxConfiguracion_CheckedChanged(object sender, EventArgs e)
		{
			bool @checked = this.CheckBoxConfiguracion.Checked;
			if (@checked)
			{
				this.GroupBox1.Enabled = true;
			}
			else
			{
				this.GroupBox1.Enabled = false;
				this.CheckBoxUsuariosPerfiles.Checked = false;
				this.CheckBoxParametros.Checked = false;
				this.CheckBoxConexiondbo.Checked = false;
				this.CheckBoxAsignarProducto.Checked = false;
				this.CheckBoxActDesacAutoFactura.Checked = false;
				this.CheckBoxLicencias.Checked = false;
				this.CheckBoxEmail.Checked = false;
			}
		}

		// Token: 0x06001121 RID: 4385 RVA: 0x000036D5 File Offset: 0x000018D5
		private void CheckBoxLicencias_CheckedChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x0400079B RID: 1947
		private string valorvalidacion;

		// Token: 0x0400079C RID: 1948
		private string nombre;

		// Token: 0x0400079D RID: 1949
		private string login;

		// Token: 0x0400079E RID: 1950
		private string password;

		// Token: 0x0400079F RID: 1951
		private string passwordcambiar;
	}
}
