using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using _003CPrivateImplementationDetails_003E_007B184DEC79_002DD87F_002D483E_002DACC3_002D91D5EEBA09FB_007D;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;
using Microsoft.Win32;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Crypto.Signers;

namespace _00A0;

[CompilerGenerated]
[_00A0]
internal sealed class _00A0 : Attribute
{
}
[CompilerGenerated]
[_00A0]
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Event | AttributeTargets.Parameter | AttributeTargets.ReturnValue | AttributeTargets.GenericParameter, AllowMultiple = false, Inherited = false)]
internal sealed class _1680 : Attribute
{
	public readonly byte[] _00A0;

	public _1680(byte P_0)
	{
		_00A0 = new byte[1] { P_0 };
	}

	public _1680(byte[] P_0)
	{
		_00A0 = P_0;
	}
}
[CompilerGenerated]
[_00A0]
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Method | AttributeTargets.Interface | AttributeTargets.Delegate, AllowMultiple = false, Inherited = false)]
internal sealed class _2000 : Attribute
{
	public readonly byte _1680;

	public _2000(byte P_0)
	{
		_1680 = P_0;
	}
}
[CompilerGenerated]
[_00A0]
[AttributeUsage(AttributeTargets.Module, AllowMultiple = false, Inherited = false)]
internal sealed class _2001 : Attribute
{
	public readonly int _2000;

	public _2001(int P_0)
	{
		_2000 = P_0;
	}
}
[CompilerGenerated]
internal static class _2002
{
	public static void _00A0()
	{
		Application.EnableVisualStyles();
		Application.SetCompatibleTextRenderingDefault(defaultValue: false);
		Application.SetHighDpiMode(HighDpiMode.SystemAware);
	}
}
internal static class _2003
{
	[Serializable]
	[CompilerGenerated]
	private sealed class _00A0
	{
		public static readonly _00A0 _1680_2048 = new _00A0();

		public static Action _1680_2049;

		internal void _00A0()
		{
			try
			{
				Application.Exit();
			}
			catch
			{
				Environment.FailFast(".");
			}
		}
	}

	[CompilerGenerated]
	private sealed class _1680
	{
		public _2013 _1680_204A;

		public _200B _1680_204B;

		[_2000(1)]
		internal void _00A0([global::_00A0._1680(2)] object _, EventArgs P_1)
		{
			_1680_204A._00A0(_1680_204B);
		}
	}

	[STAThread]
	private static void _00A0()
	{
		_2012._00A0();
		_2002._00A0();
		Application.SetHighDpiMode(HighDpiMode.SystemAware);
		Application.EnableVisualStyles();
		Application.SetCompatibleTextRenderingDefault(defaultValue: false);
		if (!_2004._00A0())
		{
			return;
		}
		_2027._00A0(delegate
		{
			try
			{
				Application.Exit();
			}
			catch
			{
				Environment.FailFast(".");
			}
		});
		_2022 obj = new _2022();
		_200B obj2 = new _200B(obj);
		_2013 obj3 = new _2013(obj2._00A0, obj2._00A0, obj2._1680);
		obj2.Shown += [_2000(1)] ([global::_00A0._1680(2)] object _, EventArgs P_1) =>
		{
			obj3._00A0(obj2);
		};
		obj2._1680(_2027._2003());
		obj2._1680(_2010._00A0(_2010._00A0._1680_2058));
		try
		{
			Application.Run(obj2);
		}
		finally
		{
			obj3._00A0();
		}
	}
}
internal static class _2004
{
	public static bool _00A0()
	{
		if (_2027._2002())
		{
			return true;
		}
		using _2005 obj = new _2005();
		return obj.ShowDialog() == DialogResult.OK;
	}
}
[_2000(1)]
[_1680(0)]
internal sealed class _2005 : Form
{
	private readonly TextBox _2001 = new TextBox();

	private readonly Label _2002 = new Label();

	private bool _2003;

	public _2005()
	{
		Text = "Активация — Caser.One Helper";
		base.FormBorderStyle = FormBorderStyle.FixedDialog;
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.StartPosition = FormStartPosition.CenterScreen;
		BackColor = _2006._2004;
		base.ClientSize = new Size(440, 240);
		Font = _2006._00A0(9f);
		_00A0();
		Label label = new Label
		{
			Text = "CASER.ONE HELPER",
			ForeColor = _2006._200B,
			Font = _2006._00A0(15f, FontStyle.Bold),
			AutoSize = true,
			Location = new Point(24, 20),
			BackColor = _2006._2004
		};
		Label label2 = new Label
		{
			Text = "Введите лицензионный ключ",
			ForeColor = _2006._2009,
			Font = _2006._00A0(9f),
			AutoSize = true,
			Location = new Point(24, 56),
			BackColor = _2006._2004
		};
		_2001.Font = _2006._1680(12f);
		_2001.BackColor = _2006._2006;
		_2001.ForeColor = _2006._2008;
		_2001.BorderStyle = BorderStyle.FixedSingle;
		_2001.Location = new Point(24, 88);
		_2001.Width = 392;
		_2001.KeyDown += ([_1680(2)] object _, KeyEventArgs P_1) =>
		{
			if (P_1.KeyCode == Keys.Return)
			{
				P_1.SuppressKeyPress = true;
				_1680();
			}
		};
		_2002.ForeColor = Color.FromArgb(255, 122, 106);
		_2002.BackColor = BackColor;
		_2002.Font = _2006._00A0(9f);
		_2002.AutoSize = false;
		_2002.Size = new Size(392, 36);
		_2002.Location = new Point(24, 124);
		Button button = new Button
		{
			Text = "Активировать",
			BackColor = _2006._200B,
			ForeColor = Color.FromArgb(18, 12, 8),
			FlatStyle = FlatStyle.Flat,
			Size = new Size(140, 34),
			Location = new Point(24, 172),
			Font = _2006._00A0(9f, FontStyle.Bold)
		};
		button.FlatAppearance.BorderSize = 0;
		button.Click += ([_1680(2)] object _, EventArgs P_1) =>
		{
			_1680();
		};
		Button button2 = new Button
		{
			Text = "Выход",
			BackColor = _2006._2006,
			ForeColor = _2006._2008,
			FlatStyle = FlatStyle.Flat,
			Size = new Size(96, 34),
			Location = new Point(176, 172),
			DialogResult = DialogResult.Cancel,
			Font = _2006._00A0(9f)
		};
		button2.FlatAppearance.BorderSize = 0;
		base.Controls.AddRange(new Control[6] { label, label2, _2001, _2002, button, button2 });
		base.AcceptButton = button;
		base.CancelButton = button2;
	}

	private void _00A0()
	{
		try
		{
			Icon icon = System.Drawing.Icon.ExtractAssociatedIcon(Application.ExecutablePath);
			if (icon != null)
			{
				base.Icon = icon;
				return;
			}
		}
		catch
		{
		}
		try
		{
			string text = Path.Combine(AppContext.BaseDirectory, "favicon.ico");
			if (File.Exists(text))
			{
				base.Icon = new Icon(text);
			}
		}
		catch
		{
		}
	}

	private void _1680()
	{
		if (!_2003)
		{
			_2003 = true;
			_2002.Text = "Проверка…";
			Application.DoEvents();
			(bool ok, string msg) tuple = _2027._00A0(_2001.Text);
			bool item = tuple.ok;
			string item2 = tuple.msg;
			_2003 = false;
			if (item)
			{
				base.DialogResult = DialogResult.OK;
				Close();
			}
			else
			{
				_2002.Text = item2;
			}
		}
	}

	[CompilerGenerated]
	private void _00A0([_1680(2)] object _, KeyEventArgs P_1)
	{
		if (P_1.KeyCode == Keys.Return)
		{
			P_1.SuppressKeyPress = true;
			_1680();
		}
	}

	[CompilerGenerated]
	private void _00A0([_1680(2)] object _, EventArgs P_1)
	{
		_1680();
	}
}
[_2000(1)]
[_1680(0)]
internal static class _2006
{
	public static readonly Color _2004 = Color.FromArgb(12, 16, 24);

	public static readonly Color _2005 = Color.FromArgb(18, 22, 32);

	public static readonly Color _2006 = Color.FromArgb(24, 28, 40);

	public static readonly Color _2007 = Color.FromArgb(44, 52, 68);

	public static readonly Color _2008 = Color.FromArgb(245, 242, 240);

	public static readonly Color _2009 = Color.FromArgb(168, 164, 176);

	public static readonly Color _200A = Color.FromArgb(104, 102, 120);

	public static readonly Color _200B = Color.FromArgb(255, 168, 0);

	public static readonly Color _2010 = Color.FromArgb(192, 120, 0);

	public static readonly Color _2011 = Color.FromArgb(255, 176, 40);

	public static readonly Color _2012 = Color.FromArgb(255, 192, 64);

	[_1680(new byte[] { 1, 0, 1, 1 })]
	public static readonly (double lim, Color fill, Color outline, Color price, string name, string label)[] _2013 = new(double, Color, Color, Color, string, string)[6]
	{
		(50.0, Color.FromArgb(20, 22, 34), Color.FromArgb(58, 68, 88), Color.FromArgb(154, 166, 186), "trash", "<50₽"),
		(200.0, Color.FromArgb(18, 26, 24), Color.FromArgb(63, 112, 84), Color.FromArgb(125, 212, 164), "cheap", "50–200₽"),
		(500.0, Color.FromArgb(22, 20, 38), Color.FromArgb(111, 82, 168), Color.FromArgb(200, 160, 255), "mid", "200–500₽"),
		(1500.0, Color.FromArgb(28, 20, 32), Color.FromArgb(168, 85, 112), Color.FromArgb(255, 154, 184), "good", "500–1500₽"),
		(5000.0, Color.FromArgb(36, 20, 16), Color.FromArgb(212, 112, 48), Color.FromArgb(255, 160, 80), "fat", "1500–5000₽"),
		(1000000000.0, Color.FromArgb(42, 26, 12), Color.FromArgb(232, 144, 24), Color.FromArgb(255, 200, 64), "god", "5000₽+")
	};

	[_1680(new byte[] { 1, 1, 0 })]
	public static readonly Dictionary<string, (Color bg, Color fg, Color bar)> _2014 = new Dictionary<string, (Color, Color, Color)>
	{
		["COLD"] = (Color.FromArgb(18, 18, 30), Color.FromArgb(154, 164, 191), Color.FromArgb(93, 103, 134)),
		["WARM"] = (Color.FromArgb(28, 22, 24), Color.FromArgb(255, 192, 112), Color.FromArgb(224, 136, 48)),
		["HOT"] = (Color.FromArgb(36, 22, 16), Color.FromArgb(255, 176, 64), Color.FromArgb(255, 168, 0)),
		["FIRE"] = (Color.FromArgb(44, 22, 12), Color.FromArgb(255, 208, 96), Color.FromArgb(255, 176, 40))
	};

	public static Font _00A0(float P_0, FontStyle P_1 = FontStyle.Regular)
	{
		string[] array = new string[4]
		{
			"Bahnschrift",
			"Cascadia Code",
			"Segoe UI Variable Display",
			"Segoe UI"
		};
		foreach (string familyName in array)
		{
			try
			{
				return new Font(familyName, P_0, P_1);
			}
			catch
			{
			}
		}
		return new Font(FontFamily.GenericSansSerif, P_0, P_1);
	}

	public static Font _1680(float P_0, FontStyle P_1 = FontStyle.Regular)
	{
		string[] array = new string[3]
		{
			"Cascadia Mono",
			"Consolas",
			"Bahnschrift"
		};
		foreach (string familyName in array)
		{
			try
			{
				return new Font(familyName, P_0, P_1);
			}
			catch
			{
			}
		}
		return new Font(FontFamily.GenericMonospace, P_0, P_1);
	}

	[return: _1680(new byte[] { 0, 1 })]
	public static (Color fill, Color outline, Color price, string name) _00A0(double P_0)
	{
		(double, Color, Color, Color, string, string)[] array = _2013;
		for (int i = 0; i < array.Length; i++)
		{
			(double, Color, Color, Color, string, string) tuple = array[i];
			if (P_0 < tuple.Item1)
			{
				return (fill: tuple.Item2, outline: tuple.Item3, price: tuple.Item4, name: tuple.Item5);
			}
		}
		(double, Color, Color, Color, string, string) tuple2 = _2013[^1];
		return (fill: tuple2.Item2, outline: tuple2.Item3, price: tuple2.Item4, name: tuple2.Item5);
	}

	public static void _00A0(Graphics P_0, Brush P_1, Rectangle P_2, int P_3)
	{
		using GraphicsPath path = _00A0(P_2, P_3);
		P_0.FillPath(P_1, path);
	}

	public static void _00A0(Graphics P_0, Pen P_1, Rectangle P_2, int P_3)
	{
		using GraphicsPath path = _00A0(P_2, P_3);
		P_0.DrawPath(P_1, path);
	}

	public static GraphicsPath _00A0(Rectangle P_0, int P_1)
	{
		GraphicsPath graphicsPath = new GraphicsPath();
		int num = P_1 * 2;
		graphicsPath.AddArc(P_0.X, P_0.Y, num, num, 180f, 90f);
		graphicsPath.AddArc(P_0.Right - num, P_0.Y, num, num, 270f, 90f);
		graphicsPath.AddArc(P_0.Right - num, P_0.Bottom - num, num, num, 0f, 90f);
		graphicsPath.AddArc(P_0.X, P_0.Bottom - num, num, num, 90f, 90f);
		graphicsPath.CloseFigure();
		return graphicsPath;
	}
}
internal sealed class _2007 : Panel
{
	public _2007()
	{
		DoubleBuffered = true;
		base.ResizeRedraw = true;
		SetStyle(ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, value: true);
		UpdateStyles();
	}
}
internal sealed class _2008 : Panel
{
	public _2008()
	{
		DoubleBuffered = true;
		base.Height = 64;
		Dock = DockStyle.Top;
	}

	[_2000(1)]
	protected override void OnPaint(PaintEventArgs P_0)
	{
		base.OnPaint(P_0);
		Graphics graphics = P_0.Graphics;
		graphics.SmoothingMode = SmoothingMode.AntiAlias;
		graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
		using (LinearGradientBrush brush = new LinearGradientBrush(base.ClientRectangle, Color.FromArgb(16, 24, 30), Color.FromArgb(10, 16, 20), LinearGradientMode.Vertical))
		{
			graphics.FillRectangle(brush, base.ClientRectangle);
		}
		using (SolidBrush brush2 = new SolidBrush(_2006._200B))
		{
			graphics.FillRectangle(brush2, 0, base.Height - 3, base.Width, 3);
		}
		using Font font = _2006._00A0(26f, FontStyle.Bold);
		using Font font2 = _2006._00A0(26f, FontStyle.Bold);
		using SolidBrush brush3 = new SolidBrush(_2006._200B);
		using SolidBrush brush4 = new SolidBrush(_2006._2008);
		graphics.DrawString("CASER", font, brush3, 20f, 12f);
		float width = graphics.MeasureString("CASER", font).Width;
		graphics.DrawString(".ONE HELPER", font2, brush4, 20f + width - 6f, 12f);
	}
}
[_2000(1)]
[_1680(0)]
internal sealed class _2009 : Panel
{
	public const int _2015 = 138;

	public const int _2022 = 176;

	public const int _2024 = 68;

	public const int _2025 = 10;

	public const int _2027 = 14;

	private readonly List<_2014> _2028 = new List<_2014>();

	private readonly ConcurrentDictionary<string, Image> _2029;

	private int _202A;

	public _2009(ConcurrentDictionary<string, Image> P_0)
	{
		_2029 = P_0;
		DoubleBuffered = true;
		BackColor = Color.Transparent;
		base.Height = 200;
		base.Resize += ([_1680(2)] object _, EventArgs e) =>
		{
			Invalidate();
		};
	}

	[SpecialName]
	public int _00A0()
	{
		return _202A;
	}

	public void _00A0(IEnumerable<_2014> P_0)
	{
		_2028.Clear();
		_2028.AddRange(P_0.Take(14));
		Invalidate();
	}

	protected override void OnPaint(PaintEventArgs P_0)
	{
		base.OnPaint(P_0);
		Graphics graphics = P_0.Graphics;
		graphics.SmoothingMode = SmoothingMode.AntiAlias;
		graphics.InterpolationMode = InterpolationMode.HighQualityBilinear;
		graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
		graphics.Clear(_2006._2005);
		_202A = Math.Max(4, Math.Min(14, (base.Width - 10) / 148));
		for (int i = 0; i < _202A && i < _2028.Count; i++)
		{
			_2014 obj = _2028[i];
			(Color, Color, Color, string) tuple = _2006._00A0(obj._2000());
			int num = 10 + i * 148;
			int num2 = 8;
			Rectangle rectangle = new Rectangle(num, num2, 138, 176);
			using (SolidBrush solidBrush = new SolidBrush(tuple.Item1))
			{
				_2006._00A0(graphics, solidBrush, rectangle, 8);
			}
			using (Pen pen = new Pen(tuple.Item2, 1.5f))
			{
				_2006._00A0(graphics, pen, rectangle, 8);
			}
			using (SolidBrush brush = new SolidBrush(tuple.Item3))
			{
				graphics.FillRectangle(brush, num, num2 + 10, 3, 156);
			}
			if (!string.IsNullOrEmpty(obj._2001()) && _2029.TryGetValue(obj._2001(), out var value))
			{
				int x = num + 35;
				int y = num2 + 16;
				graphics.DrawImage(value, x, y, 68, 68);
			}
			string s = ((obj._1680().Length <= 34) ? obj._1680() : (obj._1680().Substring(0, 32) + "…"));
			using (Font font = _2006._00A0(8f))
			{
				using SolidBrush brush2 = new SolidBrush(_2006._2008);
				RectangleF layoutRectangle = new RectangleF(num + 10, num2 + 100, 120f, 38f);
				graphics.DrawString(s, font, brush2, layoutRectangle);
			}
			using (Font font2 = _2006._00A0(12f, FontStyle.Bold))
			{
				using SolidBrush brush3 = new SolidBrush(tuple.Item3);
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 1);
				defaultInterpolatedStringHandler.AppendFormatted(obj._2000(), "0");
				defaultInterpolatedStringHandler.AppendLiteral("₽");
				string text = defaultInterpolatedStringHandler.ToStringAndClear();
				graphics.DrawString(text, font2, brush3, (float)num + (138f - graphics.MeasureString(text, font2).Width) / 2f, num2 + 142);
			}
			string text2;
			if (!string.Equals(obj._2003(), "HOT", StringComparison.OrdinalIgnoreCase))
			{
				if (!(obj._2007() >= 3.0))
				{
					text2 = "";
				}
				else
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 1);
					defaultInterpolatedStringHandler.AppendLiteral("×");
					defaultInterpolatedStringHandler.AppendFormatted(obj._2007(), "0.0");
					text2 = defaultInterpolatedStringHandler.ToStringAndClear();
				}
			}
			else
			{
				text2 = "HOT";
			}
			string text3 = text2;
			if (text3.Length <= 0)
			{
				continue;
			}
			using Font font3 = _2006._00A0(7f, FontStyle.Bold);
			using SolidBrush brush4 = new SolidBrush(_2006._200B);
			graphics.DrawString(text3, font3, brush4, num + 138 - 36, num2 + 10);
		}
	}

	[CompilerGenerated]
	private void _00A0([_1680(2)] object _, EventArgs P_1)
	{
		Invalidate();
	}
}
internal sealed class _200A : Panel
{
	private double _202B;

	private Color _202C = _2006._2014["COLD"].bar;

	public _200A()
	{
		base.Height = 12;
		DoubleBuffered = true;
	}

	public void _00A0(double P_0, Color P_1)
	{
		_202B = P_0;
		_202C = P_1;
		Invalidate();
	}

	[_2000(1)]
	protected override void OnPaint(PaintEventArgs P_0)
	{
		base.OnPaint(P_0);
		Graphics graphics = P_0.Graphics;
		graphics.SmoothingMode = SmoothingMode.AntiAlias;
		Rectangle rectangle = new Rectangle(0, 2, base.Width, base.Height - 4);
		using (SolidBrush solidBrush = new SolidBrush(Color.FromArgb(10, 10, 20)))
		{
			_2006._00A0(graphics, solidBrush, rectangle, 4);
		}
		int width = Math.Max(4, (int)((double)base.Width * Math.Clamp(_202B, 0.0, 100.0) / 100.0));
		Rectangle rectangle2 = new Rectangle(0, 2, width, base.Height - 4);
		using SolidBrush solidBrush2 = new SolidBrush(_202C);
		_2006._00A0(graphics, solidBrush2, rectangle2, 4);
	}
}
[global::_00A0._2000(1)]
[global::_00A0._1680(0)]
internal sealed class _200B : Form
{
	[CompilerGenerated]
	private sealed class _00A0
	{
		[global::_00A0._1680(0)]
		public _2007 _1680_204C;

		[global::_00A0._1680(0)]
		public _2007 _1680_204D;

		[global::_00A0._1680(0)]
		public _2007 _1680_204E;

		internal void _00A0([global::_00A0._1680(2)] object _, PaintEventArgs P_1)
		{
			Graphics graphics = P_1.Graphics;
			graphics.SmoothingMode = SmoothingMode.AntiAlias;
			using (SolidBrush brush = new SolidBrush(_1680_204C.BackColor))
			{
				graphics.FillRectangle(brush, _1680_204C.ClientRectangle);
			}
			using Pen pen = new Pen(_2006._2007, 1f);
			_2006._00A0(graphics, pen, new Rectangle(0, 0, _1680_204C.Width - 1, _1680_204C.Height - 1), 10);
		}

		internal void _1680([global::_00A0._1680(2)] object _, PaintEventArgs P_1)
		{
			Graphics graphics = P_1.Graphics;
			graphics.SmoothingMode = SmoothingMode.AntiAlias;
			using (SolidBrush brush = new SolidBrush(_1680_204D.BackColor))
			{
				graphics.FillRectangle(brush, _1680_204D.ClientRectangle);
			}
			using Pen pen = new Pen(_2006._2007);
			_2006._00A0(graphics, pen, new Rectangle(0, 0, _1680_204D.Width - 1, _1680_204D.Height - 1), 10);
		}

		internal void _2000([global::_00A0._1680(2)] object _, PaintEventArgs P_1)
		{
			Graphics graphics = P_1.Graphics;
			graphics.SmoothingMode = SmoothingMode.AntiAlias;
			using (SolidBrush brush = new SolidBrush(_1680_204E.BackColor))
			{
				graphics.FillRectangle(brush, _1680_204E.ClientRectangle);
			}
			using Pen pen = new Pen(_2006._2007);
			_2006._00A0(graphics, pen, new Rectangle(0, 0, _1680_204E.Width - 1, _1680_204E.Height - 1), 10);
		}
	}

	[CompilerGenerated]
	private sealed class _1680
	{
		[global::_00A0._1680(new byte[] { 0, 1, 1 })]
		public (double lim, Color fill, Color outline, Color price, string name, string label) _1680_204F;

		[global::_00A0._1680(0)]
		public Label _1680_2050;

		internal void _00A0([global::_00A0._1680(2)] object _, PaintEventArgs P_1)
		{
			using Pen pen = new Pen(_1680_204F.outline);
			P_1.Graphics.DrawRectangle(pen, 0, 0, _1680_2050.Width - 1, _1680_2050.Height - 1);
		}
	}

	[CompilerGenerated]
	private sealed class _2000
	{
		[global::_00A0._1680(0)]
		public string _1680_2051;

		[global::_00A0._1680(0)]
		public _200B _1680_2052;

		[global::_00A0._2000(2)]
		internal async Task _00A0()
		{
			_ = 2;
			try
			{
				byte[] array = null;
				foreach (string item in _2014._2004(_1680_2051))
				{
					try
					{
						using HttpResponseMessage httpResponseMessage = await _1680_2052._2033.GetAsync(item);
						if (!httpResponseMessage.IsSuccessStatusCode)
						{
							continue;
						}
						string text = httpResponseMessage.Content.Headers.ContentType?.MediaType ?? "";
						if (text.Length <= 0 || text.StartsWith("image/", StringComparison.OrdinalIgnoreCase))
						{
							array = await httpResponseMessage.Content.ReadAsByteArrayAsync();
							if (array != null && array.Length > 200)
							{
								break;
							}
							array = null;
						}
					}
					catch
					{
					}
				}
				if (array == null || array.Length <= 0)
				{
					return;
				}
				await using MemoryStream stream = new MemoryStream(array);
				using Image image = Image.FromStream(stream);
				Image image2 = _200B._00A0(image, 68);
				if (_1680_2052.IsHandleCreated && !_1680_2052.IsDisposed)
				{
					_1680_2052.BeginInvoke(delegate
					{
						_1680_2052._2032[_1680_2051] = image2;
						_1680_2052._2047.Invalidate();
					});
				}
				else
				{
					image2.Dispose();
				}
			}
			catch
			{
			}
			finally
			{
				lock (_1680_2052._203E)
				{
					_1680_2052._2036.Remove(_1680_2051);
				}
			}
		}
	}

	[CompilerGenerated]
	private sealed class _2001
	{
		[global::_00A0._1680(0)]
		public Image _1680_2053;

		[global::_00A0._1680(0)]
		public _2000 _1680_2054;

		internal void _00A0()
		{
			_1680_2054._1680_2052._2032[_1680_2054._1680_2051] = _1680_2053;
			_1680_2054._1680_2052._2047.Invalidate();
		}
	}

	[CompilerGenerated]
	private sealed class _2002
	{
		[global::_00A0._1680(0)]
		public _200B _1680_2055;

		public Color _1680_2056;

		[global::_00A0._1680(0)]
		public string _1680_2057;

		internal void _00A0()
		{
			_1680_2055._2049.SelectionStart = _1680_2055._2049.TextLength;
			_1680_2055._2049.SelectionLength = 0;
			_1680_2055._2049.SelectionColor = _1680_2056;
			_1680_2055._2049.AppendText(_1680_2057);
			_1680_2055._2049.SelectionLength = 0;
			_1680_2055._2002();
			_1680_2055._2049.SelectionStart = _1680_2055._2049.TextLength;
			_1680_2055._2049.SelectionLength = 0;
		}
	}

	private const int _202D = 140;

	private readonly _2022 _202E;

	[global::_00A0._1680(new byte[] { 1, 0, 1, 1 })]
	private readonly ConcurrentQueue<(string kind, object payload)> _202F = new ConcurrentQueue<(string, object)>();

	private readonly ConcurrentDictionary<string, Image> _2032 = new ConcurrentDictionary<string, Image>();

	private readonly LinkedList<_2014> _2035 = new LinkedList<_2014>();

	private readonly HttpClient _2033 = new HttpClient
	{
		Timeout = TimeSpan.FromSeconds(3.0)
	};

	private readonly HashSet<string> _2036 = new HashSet<string>();

	private readonly object _203E = new object();

	private readonly _2009 _2047;

	private readonly Label _2048;

	private readonly RichTextBox _2049;

	private readonly Label _204A;

	private readonly Label _204B;

	private readonly Panel _204C;

	private readonly Label _204D;

	private readonly Label _204E;

	private readonly Label _204F;

	private readonly Label _2050;

	private readonly Label _2051;

	private readonly Panel _2052;

	private readonly _200A _2053;

	private readonly System.Windows.Forms.Timer _2054;

	private readonly System.Windows.Forms.Timer _2055;

	private const int _2056 = 11;

	public _200B(_2022 P_0)
	{
		DoubleBuffered = true;
		_202E = P_0;
		Text = "Caser.One Helper";
		BackColor = _2006._2004;
		ForeColor = _2006._2008;
		base.ClientSize = new Size(1240, 780);
		MinimumSize = new Size(980, 660);
		base.StartPosition = FormStartPosition.CenterScreen;
		Font = _2006._00A0(9f);
		_00A0();
		_2033.DefaultRequestHeaders.TryAddWithoutValidation("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/128.0.0.0 Safari/537.36");
		_2033.DefaultRequestHeaders.TryAddWithoutValidation("Referer", "https://caser.one/");
		_2033.DefaultRequestHeaders.TryAddWithoutValidation("Origin", "https://caser.one");
		_2033.DefaultRequestHeaders.TryAddWithoutValidation("Accept", "image/*,*/*;q=0.8");
		_2008 value = new _2008();
		_204C = new Panel
		{
			Dock = DockStyle.Top,
			Height = 36,
			BackColor = _2006._2004
		};
		_204A = new Label
		{
			ForeColor = _2006._2011,
			AutoSize = true,
			BackColor = _2006._2004,
			Font = _2006._00A0(9f)
		};
		_204B = new Label
		{
			Text = _2027._2003(),
			ForeColor = _2006._2012,
			AutoSize = true,
			BackColor = _2006._2004,
			Font = _2006._00A0(9f)
		};
		_204C.Controls.Add(_204B);
		_204C.Controls.Add(_204A);
		_204C.Resize += ([global::_00A0._1680(2)] object _, EventArgs e) =>
		{
			_1680();
		};
		FlowLayoutPanel flowLayoutPanel = new FlowLayoutPanel
		{
			Dock = DockStyle.Top,
			Height = 34,
			BackColor = _2006._2004,
			Padding = new Padding(18, 4, 18, 4),
			WrapContents = false
		};
		(double, Color, Color, Color, string, string)[] array = _2006._2013;
		for (int num = 0; num < array.Length; num++)
		{
			(double lim, Color fill, Color outline, Color price, string name, string label) tuple = array[num];
			Label label = new Label
			{
				Text = "  " + tuple.label + "  ",
				ForeColor = tuple.price,
				BackColor = tuple.fill,
				Font = _2006._00A0(8f, FontStyle.Bold),
				AutoSize = true,
				Margin = new Padding(0, 2, 8, 2),
				Padding = new Padding(2, 2, 2, 2)
			};
			label.Paint += ([global::_00A0._1680(2)] object _, PaintEventArgs e) =>
			{
				using Pen pen = new Pen(tuple.outline);
				e.Graphics.DrawRectangle(pen, 0, 0, label.Width - 1, label.Height - 1);
			};
			flowLayoutPanel.Controls.Add(label);
		}
		_2007 obj = new _2007
		{
			Dock = DockStyle.Fill,
			BackColor = _2006._2004,
			Padding = new Padding(18, 8, 18, 14)
		};
		_2007 obj2 = new _2007
		{
			Dock = DockStyle.Right,
			Width = 320,
			BackColor = _2006._2005,
			Padding = new Padding(0)
		};
		obj2.Paint += ([global::_00A0._1680(2)] object _, PaintEventArgs e) =>
		{
			Graphics graphics = e.Graphics;
			graphics.SmoothingMode = SmoothingMode.AntiAlias;
			using (SolidBrush brush = new SolidBrush(obj2.BackColor))
			{
				graphics.FillRectangle(brush, obj2.ClientRectangle);
			}
			using Pen pen = new Pen(_2006._2007, 1f);
			_2006._00A0(graphics, pen, new Rectangle(0, 0, obj2.Width - 1, obj2.Height - 1), 10);
		};
		(Color, Color, Color) tuple2 = _2006._2014["COLD"];
		_2052 = new _2007
		{
			Location = new Point(14, 14),
			Size = new Size(292, 220),
			BackColor = tuple2.Item1,
			Padding = new Padding(14)
		};
		_2052.Paint += ([global::_00A0._1680(2)] object _, PaintEventArgs e) =>
		{
			e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
			using Pen pen = new Pen(_2006._2010, 1.5f);
			_2006._00A0(e.Graphics, pen, new Rectangle(1, 1, _2052.Width - 3, _2052.Height - 3), 10);
		};
		Label label2 = new Label
		{
			Text = "SCORE",
			ForeColor = _2006._200A,
			Font = _2006._00A0(9f, FontStyle.Bold),
			AutoSize = true,
			Location = new Point(16, 16),
			BackColor = tuple2.Item1
		};
		_204D = new Label
		{
			Text = "—",
			ForeColor = tuple2.Item2,
			Font = _2006._00A0(48f, FontStyle.Bold),
			AutoSize = true,
			Location = new Point(14, 36),
			BackColor = tuple2.Item1
		};
		_204E = new Label
		{
			Text = "COLD",
			ForeColor = tuple2.Item2,
			Font = _2006._00A0(18f, FontStyle.Bold),
			AutoSize = true,
			Location = new Point(16, 108),
			BackColor = tuple2.Item1
		};
		_2053 = new _200A
		{
			Location = new Point(16, 148),
			Size = new Size(260, 12),
			BackColor = tuple2.Item1
		};
		_204F = new Label
		{
			Text = "Ждём ленту caser.one…",
			ForeColor = _2006._2009,
			Font = _2006._00A0(10f),
			AutoSize = false,
			Size = new Size(260, 44),
			Location = new Point(16, 166),
			BackColor = tuple2.Item1
		};
		_2052.Controls.AddRange(new Control[5] { label2, _204D, _204E, _2053, _204F });
		_2050 = new Label
		{
			ForeColor = _2006._2009,
			Font = _2006._00A0(9f),
			AutoSize = false,
			Size = new Size(280, 78),
			Location = new Point(16, 246),
			BackColor = _2006._2005
		};
		_2051 = new Label
		{
			ForeColor = _2006._200A,
			Font = _2006._1680(8.5f),
			AutoSize = false,
			Size = new Size(280, 90),
			Location = new Point(16, 330),
			BackColor = _2006._2005
		};
		obj2.Controls.AddRange(new Control[3] { _2052, _2050, _2051 });
		Panel panel = new Panel
		{
			Dock = DockStyle.Fill,
			BackColor = _2006._2004,
			Padding = new Padding(0, 0, 14, 0)
		};
		_2007 obj3 = new _2007
		{
			Dock = DockStyle.Top,
			Height = 232,
			BackColor = _2006._2005
		};
		obj3.Paint += ([global::_00A0._1680(2)] object _, PaintEventArgs e) =>
		{
			Graphics graphics = e.Graphics;
			graphics.SmoothingMode = SmoothingMode.AntiAlias;
			using (SolidBrush brush = new SolidBrush(obj3.BackColor))
			{
				graphics.FillRectangle(brush, obj3.ClientRectangle);
			}
			using Pen pen = new Pen(_2006._2007);
			_2006._00A0(graphics, pen, new Rectangle(0, 0, obj3.Width - 1, obj3.Height - 1), 10);
		};
		Panel panel2 = new Panel
		{
			Dock = DockStyle.Top,
			Height = 32,
			BackColor = _2006._2005,
			Padding = new Padding(14, 8, 14, 0)
		};
		Label value2 = new Label
		{
			Text = "● LIVE",
			ForeColor = _2006._2011,
			Font = _2006._00A0(9f, FontStyle.Bold),
			AutoSize = true,
			Dock = DockStyle.Left,
			BackColor = _2006._2005
		};
		_2048 = new Label
		{
			Text = "",
			ForeColor = _2006._200A,
			Font = _2006._00A0(8f),
			AutoSize = true,
			Dock = DockStyle.Right,
			BackColor = _2006._2005
		};
		panel2.Controls.Add(_2048);
		panel2.Controls.Add(value2);
		_2047 = new _2009(_2032)
		{
			Dock = DockStyle.Fill
		};
		obj3.Controls.Add(_2047);
		obj3.Controls.Add(panel2);
		Label value3 = new Label
		{
			Text = "ACTIVITY",
			ForeColor = _2006._200A,
			Font = _2006._00A0(9f, FontStyle.Bold),
			Dock = DockStyle.Top,
			Height = 24,
			BackColor = _2006._2004,
			Padding = new Padding(2, 6, 0, 0)
		};
		_2007 obj4 = new _2007
		{
			Dock = DockStyle.Fill,
			BackColor = _2006._2005,
			Padding = new Padding(2)
		};
		obj4.Paint += ([global::_00A0._1680(2)] object _, PaintEventArgs e) =>
		{
			Graphics graphics = e.Graphics;
			graphics.SmoothingMode = SmoothingMode.AntiAlias;
			using (SolidBrush brush = new SolidBrush(obj4.BackColor))
			{
				graphics.FillRectangle(brush, obj4.ClientRectangle);
			}
			using Pen pen = new Pen(_2006._2007);
			_2006._00A0(graphics, pen, new Rectangle(0, 0, obj4.Width - 1, obj4.Height - 1), 10);
		};
		_2049 = new RichTextBox
		{
			Dock = DockStyle.Fill,
			ReadOnly = true,
			BorderStyle = BorderStyle.None,
			BackColor = _2006._2005,
			ForeColor = _2006._2009,
			Font = _2006._1680(9f),
			DetectUrls = false,
			HideSelection = true,
			MaxLength = 0,
			ScrollBars = RichTextBoxScrollBars.Vertical
		};
		obj4.Controls.Add(_2049);
		panel.Controls.Add(obj4);
		panel.Controls.Add(value3);
		panel.Controls.Add(obj3);
		obj.Controls.Add(panel);
		obj.Controls.Add(obj2);
		base.Controls.Add(obj);
		base.Controls.Add(flowLayoutPanel);
		base.Controls.Add(_204C);
		base.Controls.Add(value);
		_2054 = new System.Windows.Forms.Timer
		{
			Interval = 35
		};
		_2054.Tick += ([global::_00A0._1680(2)] object _, EventArgs e) =>
		{
			_2000();
		};
		_2054.Start();
		_2055 = new System.Windows.Forms.Timer
		{
			Interval = 30000
		};
		_2055.Tick += ([global::_00A0._1680(2)] object _, EventArgs e) =>
		{
			try
			{
				_204B.Text = _2027._2003();
				_1680();
			}
			catch
			{
			}
		};
		_2055.Start();
		base.FormClosed += ([global::_00A0._1680(2)] object _, FormClosedEventArgs e) =>
		{
			_2054.Stop();
			_2055.Stop();
			_2033.Dispose();
		};
		base.Shown += ([global::_00A0._1680(2)] object _, EventArgs e) =>
		{
			BeginInvoke(_1680);
		};
	}

	private void _00A0()
	{
		try
		{
			Icon icon = System.Drawing.Icon.ExtractAssociatedIcon(Application.ExecutablePath);
			if (icon != null)
			{
				base.Icon = icon;
				return;
			}
		}
		catch
		{
		}
		try
		{
			string text = Path.Combine(AppContext.BaseDirectory, "favicon.ico");
			if (File.Exists(text))
			{
				base.Icon = new Icon(text);
			}
		}
		catch
		{
		}
	}

	private void _1680()
	{
		if (_204C != null && _204A != null && _204B != null)
		{
			_204B.Location = new Point(22, 8);
			int num = _204C.ClientSize.Width - _204A.Width - 22;
			if (num < 200)
			{
				num = 200;
			}
			_204A.Location = new Point(num, 8);
		}
	}

	public void _00A0(_2014 P_0)
	{
		_202F.Enqueue(("drop", P_0));
	}

	public void _00A0(string P_0)
	{
		_202F.Enqueue(("status", P_0));
	}

	public void _1680(string P_0)
	{
		_202F.Enqueue(("log", P_0));
	}

	private void _2000()
	{
		List<_2014> list = new List<_2014>();
		(string, object) result;
		while (_202F.TryDequeue(out result))
		{
			if (result.Item1 == "drop" && result.Item2 is _2014 item)
			{
				list.Add(item);
			}
			else if (result.Item1 == "status" && result.Item2 is string text)
			{
				_204A.Text = ((text.Length > 100) ? text.Substring(0, 100) : text);
				_1680();
			}
			else if (result.Item1 == "log" && result.Item2 is string text2)
			{
				_2001(text2);
			}
		}
		if (list.Count == 0)
		{
			return;
		}
		_2015 obj = _202E._00A0(list);
		foreach (_2014 item2 in list)
		{
			_2035.AddFirst(item2);
			_2000(item2._2001());
		}
		while (_2035.Count > 14)
		{
			_2035.RemoveLast();
		}
		_2047._00A0(_2035);
		if (obj != null)
		{
			_00A0(obj);
			foreach (_2014 item3 in list)
			{
				_00A0(item3, obj);
			}
		}
		Label label = _2048;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(27, 2);
		defaultInterpolatedStringHandler.AppendLiteral("slots ");
		defaultInterpolatedStringHandler.AppendFormatted(_2047._00A0());
		defaultInterpolatedStringHandler.AppendLiteral("  ·  +");
		defaultInterpolatedStringHandler.AppendFormatted(list.Count);
		defaultInterpolatedStringHandler.AppendLiteral("  ·  icons live");
		label.Text = defaultInterpolatedStringHandler.ToStringAndClear();
	}

	private void _2000(string P_0)
	{
		if (string.IsNullOrEmpty(P_0) || _2032.ContainsKey(P_0))
		{
			return;
		}
		lock (_203E)
		{
			if (!_2036.Add(P_0))
			{
				return;
			}
		}
		Task.Run([global::_00A0._2000(2)] async () =>
		{
			_ = 2;
			try
			{
				byte[] array = null;
				foreach (string item in _2014._2004(P_0))
				{
					try
					{
						using HttpResponseMessage httpResponseMessage = await _2033.GetAsync(item);
						if (httpResponseMessage.IsSuccessStatusCode)
						{
							string text = httpResponseMessage.Content.Headers.ContentType?.MediaType ?? "";
							if (text.Length <= 0 || text.StartsWith("image/", StringComparison.OrdinalIgnoreCase))
							{
								array = await httpResponseMessage.Content.ReadAsByteArrayAsync();
								if (array != null && array.Length > 200)
								{
									break;
								}
								array = null;
							}
						}
					}
					catch
					{
					}
				}
				if (array != null && array.Length > 0)
				{
					await using MemoryStream stream = new MemoryStream(array);
					using Image image = Image.FromStream(stream);
					Image image2 = _00A0(image, 68);
					if (base.IsHandleCreated && !base.IsDisposed)
					{
						BeginInvoke(delegate
						{
							_2032[P_0] = image2;
							_2047.Invalidate();
						});
					}
					else
					{
						image2.Dispose();
					}
				}
			}
			catch
			{
			}
			finally
			{
				lock (_203E)
				{
					_2036.Remove(P_0);
				}
			}
		});
	}

	private static Image _00A0(Image P_0, int P_1)
	{
		Bitmap bitmap = new Bitmap(P_1, P_1, PixelFormat.Format32bppArgb);
		using Graphics graphics = Graphics.FromImage(bitmap);
		graphics.Clear(Color.Transparent);
		graphics.InterpolationMode = InterpolationMode.HighQualityBilinear;
		float num = Math.Min((float)P_1 / (float)P_0.Width, (float)P_1 / (float)P_0.Height);
		int num2 = (int)((float)P_0.Width * num);
		int num3 = (int)((float)P_0.Height * num);
		graphics.DrawImage(P_0, (P_1 - num2) / 2, (P_1 - num3) / 2, num2, num3);
		return bitmap;
	}

	private void _00A0(_2015 P_0)
	{
		(Color, Color, Color) valueOrDefault = _2006._2014.GetValueOrDefault(P_0._1680(), _2006._2014["COLD"]);
		Control[] array = new Control[5] { _2052, _204D, _204E, _204F, _2053 };
		for (int i = 0; i < array.Length; i++)
		{
			array[i].BackColor = valueOrDefault.Item1;
		}
		foreach (Control control in _2052.Controls)
		{
			control.BackColor = valueOrDefault.Item1;
		}
		_204D.ForeColor = valueOrDefault.Item2;
		_204E.ForeColor = valueOrDefault.Item2;
		_204F.ForeColor = valueOrDefault.Item2;
		Label label = _204D;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(0, 1);
		defaultInterpolatedStringHandler.AppendFormatted(P_0._2000(), "0");
		label.Text = defaultInterpolatedStringHandler.ToStringAndClear();
		_204E.Text = P_0._1680();
		_204F.Text = P_0._2001();
		_2050.Text = P_0._2002();
		_2053._00A0(P_0._2000(), valueOrDefault.Item3);
		Dictionary<string, double> dictionary = _202E._2004();
		Label label2 = _2051;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(72, 8);
		defaultInterpolatedStringHandler.AppendLiteral("window n=");
		defaultInterpolatedStringHandler.AppendFormatted(dictionary["n"], "0");
		defaultInterpolatedStringHandler.AppendLiteral("   avg ");
		defaultInterpolatedStringHandler.AppendFormatted(dictionary["avg_price"], "0");
		defaultInterpolatedStringHandler.AppendLiteral("₽\n");
		defaultInterpolatedStringHandler.AppendLiteral("momentum ×");
		defaultInterpolatedStringHandler.AppendFormatted(dictionary["momentum"], "0.00");
		defaultInterpolatedStringHandler.AppendLiteral("   ×3+ ");
		defaultInterpolatedStringHandler.AppendFormatted(dictionary["high_mult_share"] * 100.0, "0");
		defaultInterpolatedStringHandler.AppendLiteral("%\n");
		defaultInterpolatedStringHandler.AppendLiteral("fat ");
		defaultInterpolatedStringHandler.AppendFormatted(dictionary["fat_share"] * 100.0, "0");
		defaultInterpolatedStringHandler.AppendLiteral("%   кейсы ");
		defaultInterpolatedStringHandler.AppendFormatted(dictionary["case_open_rate"] * 100.0, "0");
		defaultInterpolatedStringHandler.AppendLiteral("%\n");
		defaultInterpolatedStringHandler.AppendLiteral("темп ~");
		defaultInterpolatedStringHandler.AppendFormatted(_202E._2003(), "0");
		defaultInterpolatedStringHandler.AppendLiteral("/мин   total ");
		defaultInterpolatedStringHandler.AppendFormatted(_202E._2001());
		label2.Text = defaultInterpolatedStringHandler.ToStringAndClear();
	}

	private void _00A0(_2014 P_0, _2015 P_1)
	{
		(Color, Color, Color, string) tuple = _2006._00A0(P_0._2000());
		string text;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
		if (!(P_0._2007() > 0.0))
		{
			text = "";
		}
		else
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 1);
			defaultInterpolatedStringHandler.AppendLiteral(" ×");
			defaultInterpolatedStringHandler.AppendFormatted(P_0._2007(), "0.0");
			text = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		string value = text;
		string value2 = (string.IsNullOrEmpty(P_0._2003()) ? "" : (" [" + P_0._2003() + "]"));
		string value3 = ((P_0._1680().Length > 48) ? P_0._1680().Substring(0, 48) : P_0._1680());
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(8, 5);
		defaultInterpolatedStringHandler.AppendFormatted(P_0._2000(), 7, "0");
		defaultInterpolatedStringHandler.AppendLiteral("₽");
		defaultInterpolatedStringHandler.AppendFormatted(value);
		defaultInterpolatedStringHandler.AppendLiteral("  [");
		defaultInterpolatedStringHandler.AppendFormatted(P_1._2000(), 3, "0");
		defaultInterpolatedStringHandler.AppendLiteral("]  ");
		defaultInterpolatedStringHandler.AppendFormatted(value3);
		defaultInterpolatedStringHandler.AppendFormatted(value2);
		defaultInterpolatedStringHandler.AppendLiteral("\n");
		string text2 = defaultInterpolatedStringHandler.ToStringAndClear();
		_00A0(text2, tuple.Item3);
		_2001();
	}

	private void _2001(string P_0)
	{
		_00A0(P_0 + "\n", _2006._2009);
		_2001();
	}

	[DllImport("user32.dll", EntryPoint = "SendMessage")]
	private static extern nint _00A0(nint P_0, int P_1, nint P_2, nint P_3);

	private void _00A0(Action P_0)
	{
		if (!_2049.IsHandleCreated)
		{
			P_0();
			return;
		}
		_00A0(_2049.Handle, 11, IntPtr.Zero, IntPtr.Zero);
		try
		{
			P_0();
		}
		finally
		{
			_00A0(_2049.Handle, 11, 1, IntPtr.Zero);
			_2049.Invalidate();
		}
	}

	private void _00A0(string P_0, Color P_1)
	{
		_00A0(delegate
		{
			_2049.SelectionStart = _2049.TextLength;
			_2049.SelectionLength = 0;
			_2049.SelectionColor = P_1;
			_2049.AppendText(P_0);
			_2049.SelectionLength = 0;
			_2002();
			_2049.SelectionStart = _2049.TextLength;
			_2049.SelectionLength = 0;
		});
		_2049.ScrollToCaret();
	}

	private void _2001()
	{
		_00A0(_2002);
	}

	private void _2002()
	{
		int num = _2049.Lines.Length;
		if (num <= 140)
		{
			return;
		}
		int firstCharIndexFromLine = _2049.GetFirstCharIndexFromLine(num - 140);
		if (firstCharIndexFromLine > 0)
		{
			bool readOnly = _2049.ReadOnly;
			_2049.ReadOnly = false;
			try
			{
				_2049.Select(0, firstCharIndexFromLine);
				_2049.SelectedText = "";
			}
			finally
			{
				_2049.ReadOnly = readOnly;
			}
			_2049.SelectionStart = _2049.TextLength;
			_2049.SelectionLength = 0;
		}
	}

	[CompilerGenerated]
	private void _00A0([global::_00A0._1680(2)] object _, EventArgs P_1)
	{
		_1680();
	}

	[CompilerGenerated]
	private void _00A0([global::_00A0._1680(2)] object _, PaintEventArgs P_1)
	{
		P_1.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
		using Pen pen = new Pen(_2006._2010, 1.5f);
		_2006._00A0(P_1.Graphics, pen, new Rectangle(1, 1, _2052.Width - 3, _2052.Height - 3), 10);
	}

	[CompilerGenerated]
	private void _1680([global::_00A0._1680(2)] object _, EventArgs P_1)
	{
		_2000();
	}

	[CompilerGenerated]
	private void _2000([global::_00A0._1680(2)] object _, EventArgs P_1)
	{
		try
		{
			_204B.Text = _2027._2003();
			_1680();
		}
		catch
		{
		}
	}

	[CompilerGenerated]
	private void _00A0([global::_00A0._1680(2)] object _, FormClosedEventArgs P_1)
	{
		_2054.Stop();
		_2055.Stop();
		_2033.Dispose();
	}

	[CompilerGenerated]
	private void _2001([global::_00A0._1680(2)] object _, EventArgs P_1)
	{
		BeginInvoke(_1680);
	}
}
[_2000(1)]
[_1680(0)]
internal static class _2010
{
	[_2000(0)]
	internal enum _00A0
	{
		_1680_2058,
		_1680_2059,
		_1680_205A,
		_1680_205B,
		_1680_205C,
		_1680_205D,
		_1680_205E,
		_1680_205F,
		_1680_2060,
		_1680_2061
	}

	private static readonly byte[] _2057 = new byte[8] { 122, 20, 201, 91, 46, 129, 240, 70 };

	private static readonly byte[] _2058 = new byte[8] { 147, 109, 8, 228, 31, 167, 82, 203 };

	private static readonly byte[] _2059 = Encoding.UTF8.GetBytes("COH!vault#2026");

	private static readonly Lazy<Dictionary<_00A0, byte[]>> _205A = new Lazy<Dictionary<_00A0, byte[]>>(_1680);

	private static byte[] _00A0()
	{
		byte[] array = new byte[_2057.Length + _2058.Length + _2059.Length];
		Buffer.BlockCopy(_2057, 0, array, 0, _2057.Length);
		Buffer.BlockCopy(_2058, 0, array, _2057.Length, _2058.Length);
		Buffer.BlockCopy(_2059, 0, array, _2057.Length + _2058.Length, _2059.Length);
		for (int i = 0; i < array.Length; i++)
		{
			array[i] ^= (byte)(0xA5 ^ (i * 17));
		}
		return SHA256.HashData(array);
	}

	private static byte[] _00A0(string P_0)
	{
		byte[] key = _00A0();
		byte[] bytes = RandomNumberGenerator.GetBytes(16);
		using Aes aes = Aes.Create();
		aes.Key = key;
		aes.IV = bytes;
		aes.Mode = CipherMode.CBC;
		aes.Padding = PaddingMode.PKCS7;
		byte[] array = aes.CreateEncryptor().TransformFinalBlock(Encoding.UTF8.GetBytes(P_0), 0, Encoding.UTF8.GetByteCount(P_0));
		using HMACSHA256 hMACSHA = new HMACSHA256(key);
		return _00A0(hMACSHA.ComputeHash(_00A0(bytes, array)), _00A0(bytes, array));
	}

	private static string _00A0(byte[] P_0)
	{
		if (P_0.Length < 48)
		{
			throw new CryptographicException();
		}
		byte[] key = _00A0();
		Span<byte> span = P_0.AsSpan(0, 32);
		byte[] array = P_0.AsSpan(32, 16).ToArray();
		byte[] array2 = P_0.AsSpan(48).ToArray();
		using HMACSHA256 hMACSHA = new HMACSHA256(key);
		byte[] array3 = hMACSHA.ComputeHash(_00A0(array, array2));
		if (!CryptographicOperations.FixedTimeEquals(span, array3))
		{
			throw new CryptographicException();
		}
		using Aes aes = Aes.Create();
		aes.Key = key;
		aes.IV = array;
		aes.Mode = CipherMode.CBC;
		aes.Padding = PaddingMode.PKCS7;
		byte[] bytes = aes.CreateDecryptor().TransformFinalBlock(array2, 0, array2.Length);
		return Encoding.UTF8.GetString(bytes);
	}

	private static byte[] _00A0(byte[] P_0, byte[] P_1)
	{
		byte[] array = new byte[P_0.Length + P_1.Length];
		Buffer.BlockCopy(P_0, 0, array, 0, P_0.Length);
		Buffer.BlockCopy(P_1, 0, array, P_0.Length, P_1.Length);
		return array;
	}

	private static Dictionary<_00A0, byte[]> _1680()
	{
		return new Dictionary<_00A0, byte[]>
		{
			[_2010._00A0._1680_2058] = _00A0("Старт. Chromium WS caser.one → SCORE."),
			[_2010._00A0._1680_2059] = _00A0("wss://caser.one/api/ws"),
			[_2010._00A0._1680_205A] = _00A0("https://caser.one/ru"),
			[_2010._00A0._1680_205B] = _00A0("Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/131.0.0.0 Safari/537.36"),
			[_2010._00A0._1680_205C] = _00A0("http://89.110.108.79:8741"),
			[_2010._00A0._1680_205D] = _00A0("Software\\CaserOneHelper"),
			[_2010._00A0._1680_205E] = _00A0("License"),
			[_2010._00A0._1680_205F] = _00A0("mdh2"),
			[_2010._00A0._1680_2060] = _00A0("caser-one-helper"),
			[_2010._00A0._1680_2061] = _00A0("9fe08b001cd0443b8237f5d95d2e20a428a4674125e0fd79a8a849216b61ee06")
		};
	}

	public static string _00A0(_00A0 P_0)
	{
		try
		{
			return _00A0(_205A.Value[P_0]);
		}
		catch
		{
			_2011._2004();
			return "";
		}
	}
}
[_2000(2)]
[_1680(0)]
internal static class _2011
{
	[CompilerGenerated]
	private static class _00A0
	{
		[_1680(0)]
		public static ThreadStart _1680_2062;
	}

	private static int _205B;

	private static Thread _205C;

	private const uint _205D = 4u;

	private const int _205E = 17;

	private const int _205F = 7;

	private const int _2060 = 30;

	private const int _2061 = 31;

	[DllImport("kernel32.dll", EntryPoint = "IsDebuggerPresent")]
	private static extern bool _00A0();

	[DllImport("kernel32.dll", EntryPoint = "CheckRemoteDebuggerPresent", SetLastError = true)]
	private static extern bool _00A0(nint P_0, ref bool P_1);

	[DllImport("kernel32.dll", EntryPoint = "GetModuleHandle")]
	private static extern nint _00A0(string P_0);

	[DllImport("kernel32.dll", EntryPoint = "VirtualProtect", SetLastError = true)]
	private static extern bool _00A0(nint P_0, nuint P_1, uint P_2, out uint P_3);

	[DllImport("ntdll.dll", EntryPoint = "NtQueryInformationProcess")]
	private static extern int _00A0(nint P_0, int P_1, out nint P_2, int P_3, out int P_4);

	[DllImport("ntdll.dll", EntryPoint = "NtSetInformationThread")]
	private static extern int _00A0(nint P_0, int P_1, nint P_2, int P_3);

	[DllImport("kernel32.dll", EntryPoint = "GetCurrentThread")]
	private static extern nint _1680();

	[DllImport("user32.dll", CharSet = CharSet.Unicode, EntryPoint = "FindWindow")]
	private static extern nint _00A0(string P_0, string P_1);

	public static void _2000()
	{
		if (Interlocked.Exchange(ref _205B, 1) == 0)
		{
			try
			{
				_00A0(_1680(), 17, IntPtr.Zero, 0);
			}
			catch
			{
			}
			_2002();
			_2003();
			_205C = new Thread(_2001)
			{
				IsBackground = true,
				Name = "coh-wd",
				Priority = ThreadPriority.BelowNormal
			};
			_205C.Start();
		}
	}

	private static void _2001()
	{
		while (true)
		{
			try
			{
				_2002();
				Thread.Sleep(RandomNumberGenerator.GetInt32(900, 2200));
			}
			catch
			{
				_2004();
			}
		}
	}

	private static void _2002()
	{
		if (_00A0())
		{
			_2004();
		}
		if (Debugger.IsAttached)
		{
			_2004();
		}
		bool flag = false;
		try
		{
			_00A0(Process.GetCurrentProcess().Handle, ref flag);
			if (flag)
			{
				_2004();
			}
		}
		catch
		{
		}
		try
		{
			if (_00A0(Process.GetCurrentProcess().Handle, 7, out var num, IntPtr.Size, out var _) == 0 && num != IntPtr.Zero)
			{
				_2004();
			}
		}
		catch
		{
		}
		Stopwatch stopwatch = Stopwatch.StartNew();
		int num3 = 0;
		for (int i = 0; i < 50000; i++)
		{
			num3 ^= i * 7;
		}
		stopwatch.Stop();
		if (num3 == int.MinValue)
		{
			_2004();
		}
		if (stopwatch.ElapsedMilliseconds > 4000)
		{
			_2004();
		}
		if (_1680("dnspy") || _1680("ilspy") || _1680("dotpeek64") || _1680("dotpeek32") || _1680("dotpeek") || _1680("de4dot") || _1680("x64dbg") || _1680("x32dbg") || _1680("ollydbg") || _1680("x96dbg") || _1680("ida64") || _1680("idaq64") || _1680("idaq") || _1680("cheatengine") || _1680("megadumper") || _1680("extremedumper") || _1680("scylla") || _1680("pestudio") || _1680("httpanalyzer"))
		{
			_2004();
		}
		if (_00A0("OLLYDBG", null) != IntPtr.Zero)
		{
			_2004();
		}
		if (_00A0(null, "x64dbg") != IntPtr.Zero)
		{
			_2004();
		}
		if (_00A0(null, "dnSpy") != IntPtr.Zero)
		{
			_2004();
		}
		if (_00A0(null, "ILSpy") != IntPtr.Zero)
		{
			_2004();
		}
		if (_00A0(null, "ExtremeDumper") != IntPtr.Zero)
		{
			_2004();
		}
		if (_00A0(null, "MegaDumper") != IntPtr.Zero)
		{
			_2004();
		}
	}

	[_2000(1)]
	private static bool _1680(string P_0)
	{
		try
		{
			Process[] processes = Process.GetProcesses();
			foreach (Process process in processes)
			{
				try
				{
					if (process.ProcessName.Contains(P_0, StringComparison.OrdinalIgnoreCase))
					{
						return true;
					}
				}
				catch
				{
				}
				finally
				{
					try
					{
						process.Dispose();
					}
					catch
					{
					}
				}
			}
		}
		catch
		{
		}
		return false;
	}

	private static void _2003()
	{
	}

	public static void _2004()
	{
		try
		{
			Thread.Sleep(RandomNumberGenerator.GetInt32(350, 1400));
		}
		catch
		{
		}
		try
		{
			Environment.FailFast(".");
		}
		catch
		{
			Environment.Exit(-1073741816);
		}
	}
}
internal static class _2012
{
	public static void _00A0()
	{
		_2011._2000();
	}
}
[global::_00A0._2000(1)]
[global::_00A0._1680(0)]
internal sealed class _2013 : IDisposable
{
	[Serializable]
	[CompilerGenerated]
	private sealed class _00A0
	{
		[global::_00A0._1680(0)]
		public static readonly _00A0 _1680_2063 = new _00A0();

		[global::_00A0._1680(0)]
		public static EventHandler<CoreWebView2WebResourceRequestedEventArgs> _1680_2064;

		[global::_00A0._2000(0)]
		internal void _00A0([global::_00A0._1680(2)] object _, CoreWebView2WebResourceRequestedEventArgs P_1)
		{
			try
			{
				CoreWebView2WebResourceRequest request = P_1.Request;
				request.Headers.SetHeader("Accept-Language", "ru-RU,ru;q=0.9,en-US;q=0.8,en;q=0.7");
				request.Headers.SetHeader("sec-ch-ua", "\"Google Chrome\";v=\"131\", \"Chromium\";v=\"131\", \"Not_A Brand\";v=\"24\"");
				request.Headers.SetHeader("sec-ch-ua-mobile", "?0");
				request.Headers.SetHeader("sec-ch-ua-platform", "\"Windows\"");
			}
			catch
			{
			}
		}
	}

	[CompilerGenerated]
	private sealed class _1680
	{
		[global::_00A0._1680(0)]
		public Control _1680_206A;

		[global::_00A0._1680(0)]
		public _2013 _1680_206B;

		internal void _00A0([global::_00A0._1680(2)] object _, EventArgs P_1)
		{
			_1680_206A.BeginInvoke(_1680_206B._1680);
		}
	}

	[CompilerGenerated]
	private sealed class _2000
	{
		[global::_00A0._1680(0)]
		public System.Windows.Forms.Timer _1680_206C;

		[global::_00A0._1680(0)]
		public _2013 _1680_206D;

		internal void _00A0([global::_00A0._1680(2)] object _, EventArgs P_1)
		{
			_1680_206C.Stop();
			_1680_206C.Dispose();
			if (!_1680_206D._206F && !_1680_206D._3000)
			{
				_1680_206D._00A0(true);
			}
		}
	}

	private readonly Action<_2014> _2062;

	private readonly Action<string> _2063;

	private readonly Action<string> _2064;

	[global::_00A0._1680(2)]
	private Control _206A;

	[global::_00A0._1680(2)]
	private WebView2 _206B;

	[global::_00A0._1680(2)]
	private Panel _206C;

	[global::_00A0._1680(2)]
	private Label _206D;

	private bool _206E;

	private bool _206F;

	private bool _3000;

	private bool _1680_00A0;

	private int _1680_1680;

	private DateTime _1680_2000 = DateTime.UtcNow;

	[global::_00A0._1680(2)]
	private System.Windows.Forms.Timer _1680_2001;

	[global::_00A0._1680(2)]
	private System.Windows.Forms.Timer _1680_2002;

	public _2013(Action<_2014> P_0, Action<string> P_1, Action<string> P_2)
	{
		_2062 = P_0;
		_2063 = P_1;
		_2064 = P_2;
	}

	public void _00A0(Control P_0)
	{
		if (_206E)
		{
			return;
		}
		_206E = true;
		_206A = P_0;
		if (P_0.IsHandleCreated)
		{
			P_0.BeginInvoke(_1680);
			return;
		}
		P_0.HandleCreated += ([global::_00A0._1680(2)] object _, EventArgs e) =>
		{
			P_0.BeginInvoke(_1680);
		};
	}

	public void _00A0()
	{
		_206F = true;
		try
		{
			_1680_2001?.Stop();
		}
		catch
		{
		}
		try
		{
			_1680_2002?.Stop();
		}
		catch
		{
		}
		try
		{
			Control control = _206A;
			if (control != null && control.IsHandleCreated && !_206A.IsDisposed)
			{
				_206A.BeginInvoke(_2006);
			}
			else
			{
				_2006();
			}
		}
		catch
		{
			_2006();
		}
	}

	public void Dispose()
	{
		_00A0();
	}

	private async void _1680()
	{
		if (_206F || _206A == null || _206A.IsDisposed)
		{
			return;
		}
		try
		{
			_2063("Chromium boot…");
			_2000();
			_2013 obj = this;
			WebView2 val = new WebView2();
			((Control)val).Visible = false;
			((Control)val).Width = 2;
			((Control)val).Height = 2;
			((Control)val).Left = -4000;
			((Control)val).Top = -4000;
			((Control)val).TabStop = true;
			obj._206B = val;
			_206A.Controls.Add((Control?)(object)_206B);
			string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "CaserOneHelper", "wv2-profile");
			Directory.CreateDirectory(text);
			CoreWebView2EnvironmentOptions val2 = new CoreWebView2EnvironmentOptions("--lang=ru-RU,ru,en-US,en", (string)null, (string)null, false, (List<CoreWebView2CustomSchemeRegistration>)null);
			CoreWebView2Environment val3 = await CoreWebView2Environment.CreateAsync((string)null, text, val2);
			await _206B.EnsureCoreWebView2Async(val3);
			CoreWebView2 coreWebView = _206B.CoreWebView2;
			coreWebView.Settings.AreDefaultContextMenusEnabled = true;
			coreWebView.Settings.AreDevToolsEnabled = false;
			coreWebView.Settings.IsStatusBarEnabled = false;
			coreWebView.Settings.IsZoomControlEnabled = false;
			coreWebView.Settings.UserAgent = _2010._00A0(_2010._00A0._1680_205B);
			coreWebView.Settings.IsWebMessageEnabled = true;
			coreWebView.AddWebResourceRequestedFilter("*://caser.one/*", (CoreWebView2WebResourceContext)0);
			coreWebView.AddWebResourceRequestedFilter("*://*.caser.one/*", (CoreWebView2WebResourceContext)0);
			coreWebView.AddWebResourceRequestedFilter("*://*.ddos-guard.net/*", (CoreWebView2WebResourceContext)0);
			coreWebView.WebResourceRequested += [global::_00A0._2000(0)] ([global::_00A0._1680(2)] object _, CoreWebView2WebResourceRequestedEventArgs P_1) =>
			{
				try
				{
					CoreWebView2WebResourceRequest request = P_1.Request;
					request.Headers.SetHeader("Accept-Language", "ru-RU,ru;q=0.9,en-US;q=0.8,en;q=0.7");
					request.Headers.SetHeader("sec-ch-ua", "\"Google Chrome\";v=\"131\", \"Chromium\";v=\"131\", \"Not_A Brand\";v=\"24\"");
					request.Headers.SetHeader("sec-ch-ua-mobile", "?0");
					request.Headers.SetHeader("sec-ch-ua-platform", "\"Windows\"");
				}
				catch
				{
				}
			};
			coreWebView.WebMessageReceived += _00A0;
			coreWebView.NavigationCompleted += _00A0;
			coreWebView.DocumentTitleChanged += [global::_00A0._2000(0)] ([global::_00A0._1680(2)] object _, object P_1) =>
			{
				_2002();
			};
			coreWebView.ProcessFailed += [global::_00A0._2000(0)] ([global::_00A0._1680(2)] object _, CoreWebView2ProcessFailedEventArgs P_1) =>
			{
				//IL_001f: Unknown result type (might be due to invalid IL or missing references)
				Action<string> action = _2064;
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(18, 1);
				defaultInterpolatedStringHandler.AppendLiteral("Chromium process: ");
				defaultInterpolatedStringHandler.AppendFormatted<CoreWebView2ProcessFailedKind>(P_1.ProcessFailedKind);
				action(defaultInterpolatedStringHandler.ToStringAndClear());
				_2063("Chromium crash — restart…");
				if (!_3000)
				{
					_00A0(2500);
				}
			};
			_1680_2002 = new System.Windows.Forms.Timer
			{
				Interval = 1000
			};
			_1680_2002.Tick += ([global::_00A0._1680(2)] object _, EventArgs P_1) =>
			{
				if (!_206F)
				{
					_2002();
				}
			};
			_1680_2002.Start();
			_1680_2000 = DateTime.UtcNow;
			_2001();
			_2063("WS boot…");
			_00A0(true);
			_1680_2001 = new System.Windows.Forms.Timer
			{
				Interval = 1000
			};
			_1680_2001.Tick += ([global::_00A0._1680(2)] object _, EventArgs P_1) =>
			{
				if (!_206F && !_3000)
				{
					_2005();
				}
			};
			_1680_2001.Start();
		}
		catch (Exception ex)
		{
			_2063("Нет WebView2 Runtime");
			_2064("Chromium init fail: " + ex.Message);
			_2064("Поставь Evergreen WebView2 Runtime (Edge).");
		}
	}

	private void _2000()
	{
		if (_206A != null && _206C == null)
		{
			_206C = new Panel
			{
				Dock = DockStyle.Top,
				Height = 44,
				BackColor = Color.FromArgb(26, 20, 40),
				Visible = false
			};
			_206D = new Label
			{
				Dock = DockStyle.Fill,
				ForeColor = Color.FromArgb(255, 232, 208),
				Font = new Font("Segoe UI", 10f, FontStyle.Bold),
				TextAlign = ContentAlignment.MiddleLeft,
				Padding = new Padding(14, 0, 14, 0),
				Text = "DDoS-Guard: пройди проверку / капчу в окне ниже. После этого лента подключится сама."
			};
			Label value = new Label
			{
				Dock = DockStyle.Right,
				AutoSize = false,
				Width = 220,
				ForeColor = Color.FromArgb(160, 144, 176),
				Font = new Font("Segoe UI", 8.5f),
				TextAlign = ContentAlignment.MiddleRight,
				Padding = new Padding(8, 0, 14, 0),
				Text = "после капчи окно свернётся"
			};
			_206C.Controls.Add(_206D);
			_206C.Controls.Add(value);
			_206A.Controls.Add(_206C);
		}
	}

	private void _00A0(string P_0)
	{
		if (_206A != null && _206B != null)
		{
			if (_206D != null)
			{
				_206D.Text = P_0;
			}
			if (!_3000)
			{
				_3000 = true;
				_2064("Капча/защита: WebView на весь экран — пройди проверку.");
			}
			_2063("Капча — пройди проверку в окне");
			if (_206C != null)
			{
				_206C.Visible = true;
				_206C.BringToFront();
			}
			((Control)(object)_206B).Dock = DockStyle.Fill;
			((Control)(object)_206B).Visible = true;
			((Control)(object)_206B).BringToFront();
			if (_206C != null)
			{
				_206C.BringToFront();
			}
		}
	}

	private void _2001()
	{
		if (_206B != null)
		{
			if (_3000)
			{
				_3000 = false;
				_2064("Защита пройдена — WebView свёрнут, слушаем ленту.");
			}
			if (_206C != null)
			{
				_206C.Visible = false;
			}
			((Control)(object)_206B).Dock = DockStyle.None;
			((Control)(object)_206B).Visible = false;
			((Control)(object)_206B).Width = 2;
			((Control)(object)_206B).Height = 2;
			((Control)(object)_206B).Left = -4000;
			((Control)(object)_206B).Top = -4000;
			((Control)(object)_206B).SendToBack();
		}
	}

	private void _00A0(bool P_0 = false)
	{
		WebView2 obj = _206B;
		if (((obj != null) ? obj.CoreWebView2 : null) == null || _206F)
		{
			return;
		}
		_1680_1680++;
		_1680_00A0 = false;
		if (!P_0 && !_3000)
		{
			_00A0("Загрузка caser.one…");
		}
		Action<string> action = _2063;
		string obj2;
		if (_1680_1680 > 1)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(19, 1);
			defaultInterpolatedStringHandler.AppendLiteral("Отпечаток: retry #");
			defaultInterpolatedStringHandler.AppendFormatted(_1680_1680);
			defaultInterpolatedStringHandler.AppendLiteral("…");
			obj2 = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		else
		{
			obj2 = "Отпечаток: caser.one…";
		}
		action(obj2);
		try
		{
			_206B.CoreWebView2.Navigate(_2010._00A0(_2010._00A0._1680_205A));
		}
		catch (Exception ex)
		{
			_2064("Navigate: " + ex.Message);
			_00A0(3000);
		}
	}

	private async void _00A0([global::_00A0._1680(2)] object sender, CoreWebView2NavigationCompletedEventArgs P_1)
	{
		if (_206F)
		{
			return;
		}
		WebView2 obj = _206B;
		if (((obj != null) ? obj.CoreWebView2 : null) == null)
		{
			return;
		}
		if (!P_1.IsSuccess)
		{
			Action<string> action = _2064;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(16, 1);
			defaultInterpolatedStringHandler.AppendLiteral("Nav fail status=");
			defaultInterpolatedStringHandler.AppendFormatted(P_1.HttpStatusCode);
			action(defaultInterpolatedStringHandler.ToStringAndClear());
			_2013 obj2 = this;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(35, 1);
			defaultInterpolatedStringHandler.AppendLiteral("Ошибка загрузки (");
			defaultInterpolatedStringHandler.AppendFormatted(P_1.HttpStatusCode);
			defaultInterpolatedStringHandler.AppendLiteral("). Обновится само…");
			obj2._00A0(defaultInterpolatedStringHandler.ToStringAndClear());
			_00A0(4000);
			return;
		}
		await Task.Delay(200);
		if (_206F)
		{
			return;
		}
		WebView2 obj3 = _206B;
		if (((obj3 != null) ? obj3.CoreWebView2 : null) == null)
		{
			return;
		}
		if (await _2003())
		{
			_00A0("DDoS-Guard / капча — пройди проверку в этом окне. Лента подключится сама.");
			return;
		}
		try
		{
			await _206B.CoreWebView2.ExecuteScriptAsync(_2007());
			_2063("Chromium WS…");
		}
		catch (Exception ex)
		{
			_2064("Inject: " + ex.Message);
			_00A0(4000);
		}
	}

	private async Task _2002()
	{
		if (_206F)
		{
			return;
		}
		WebView2 obj = _206B;
		if (((obj != null) ? obj.CoreWebView2 : null) == null)
		{
			return;
		}
		try
		{
			if (await _2003())
			{
				_00A0("DDoS-Guard / капча — пройди проверку в этом окне. Лента подключится сама.");
			}
			else if (!_1680_00A0)
			{
				string text = await _2004();
				if ((!(text == "open") && !(text == "connecting")) || 1 == 0)
				{
					await _206B.CoreWebView2.ExecuteScriptAsync(_2007());
				}
			}
			else if (_3000)
			{
				_2001();
			}
		}
		catch
		{
		}
	}

	private async Task<bool> _2003()
	{
		WebView2 obj = _206B;
		if (((obj != null) ? obj.CoreWebView2 : null) == null)
		{
			return false;
		}
		return (await _206B.CoreWebView2.ExecuteScriptAsync("(function(){\n  const t = (document.title||'').toLowerCase();\n  const b = (document.body && (document.body.innerText||'')) || '';\n  const low = b.toLowerCase();\n  if (t.includes('ddos') || t.includes('guard')) return true;\n  if (low.includes('checking your browser')) return true;\n  if (low.includes('ddos-guard')) return true;\n  if (low.includes('could not verify')) return true;\n  if (low.includes('manual check')) return true;\n  if (low.includes('looks too much like a bot')) return true;\n  if (low.includes('complete the manual')) return true;\n  if (document.querySelector('#ddg-iframe, iframe[src*=\"ddos\"], .ddos-guard, .cf-challenge, #challenge-form')) return true;\n  return false;\n})()")).Trim() == "true";
	}

	private async Task<string> _2004()
	{
		WebView2 obj = _206B;
		if (((obj != null) ? obj.CoreWebView2 : null) == null)
		{
			return "dead";
		}
		return JsonSerializer.Deserialize<string>(await _206B.CoreWebView2.ExecuteScriptAsync("(function(){try{return window.__cohState||'dead';}catch(e){return 'dead';}})()")) ?? "dead";
	}

	private async Task _2005()
	{
		if (_206F || _3000)
		{
			return;
		}
		WebView2 obj = _206B;
		if (((obj != null) ? obj.CoreWebView2 : null) == null)
		{
			return;
		}
		try
		{
			if (await _2003())
			{
				_00A0("Снова капча — пройди проверку в окне.");
				return;
			}
			string text = await _2004();
			if ((!(text == "open") && !(text == "connecting")) || 1 == 0)
			{
				_2064("WS watchdog: reconnect");
				await _206B.CoreWebView2.ExecuteScriptAsync(_2007());
			}
		}
		catch
		{
			_00A0(2500);
		}
	}

	private void _00A0([global::_00A0._1680(2)] object sender, CoreWebView2WebMessageReceivedEventArgs P_1)
	{
		string text;
		try
		{
			text = P_1.TryGetWebMessageAsString();
		}
		catch
		{
			return;
		}
		if (string.IsNullOrWhiteSpace(text))
		{
			return;
		}
		try
		{
			using JsonDocument jsonDocument = JsonDocument.Parse(text);
			JsonElement rootElement = jsonDocument.RootElement;
			string text2 = (rootElement.TryGetProperty("t", out var value) ? value.GetString() : null);
			if (!(text2 == "open"))
			{
				if (!(text2 == "close"))
				{
					if (!(text2 == "error"))
					{
						if (!(text2 == "challenge"))
						{
							JsonElement value3;
							if (!(text2 == "log"))
							{
								if (text2 == "msg" && rootElement.TryGetProperty("d", out var value2))
								{
									_1680(value2.GetString() ?? "");
								}
							}
							else if (rootElement.TryGetProperty("m", out value3))
							{
								string text3 = value3.GetString();
								if (text3 != null && text3.Length > 0)
								{
									_2064(text3);
								}
							}
						}
						else
						{
							_00A0("DDoS-Guard / капча — пройди проверку в этом окне.");
						}
					}
					else
					{
						_2063("WS error — wait…");
					}
				}
				else
				{
					_1680_00A0 = false;
					_2063("WS closed — reconnect…");
				}
			}
			else
			{
				_1680_00A0 = true;
				_1680_1680 = 0;
				_2001();
				_2063("WS live (Chromium)");
				_2064("Подключено к " + _2010._00A0(_2010._00A0._1680_2059) + " [Chromium]");
			}
		}
		catch
		{
		}
	}

	private void _1680(string P_0)
	{
		if (string.IsNullOrWhiteSpace(P_0))
		{
			return;
		}
		P_0 = P_0.Trim();
		while (P_0.EndsWith(" /", StringComparison.Ordinal) || P_0.EndsWith("/", StringComparison.Ordinal))
		{
			string text;
			if (P_0.EndsWith(" /", StringComparison.Ordinal))
			{
				text = P_0;
				P_0 = text.Substring(0, text.Length - 2).TrimEnd();
				continue;
			}
			if (P_0.Length <= 1)
			{
				break;
			}
			string text2 = P_0;
			if (text2[text2.Length - 1] != '/')
			{
				break;
			}
			string text3 = P_0;
			if (text3[text3.Length - 2] == '/')
			{
				break;
			}
			text = P_0;
			P_0 = text.Substring(0, text.Length - 1).TrimEnd();
		}
		try
		{
			using JsonDocument jsonDocument = JsonDocument.Parse(P_0);
			_2014 obj = _2014._00A0(jsonDocument.RootElement);
			if (obj != null)
			{
				_2062(obj);
			}
		}
		catch
		{
		}
	}

	private void _00A0(int P_0)
	{
		if (_206F || _206A == null || _3000)
		{
			return;
		}
		System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer
		{
			Interval = Math.Max(1000, P_0)
		};
		timer.Tick += ([global::_00A0._1680(2)] object _, EventArgs e) =>
		{
			timer.Stop();
			timer.Dispose();
			if (!_206F && !_3000)
			{
				_00A0(true);
			}
		};
		timer.Start();
	}

	private void _2006()
	{
		try
		{
			_1680_2001?.Dispose();
		}
		catch
		{
		}
		try
		{
			_1680_2002?.Dispose();
		}
		catch
		{
		}
		_1680_2001 = null;
		_1680_2002 = null;
		try
		{
			if (_206B != null)
			{
				try
				{
					CoreWebView2 coreWebView = _206B.CoreWebView2;
					if (coreWebView != null)
					{
						coreWebView.Stop();
					}
				}
				catch
				{
				}
				((Component)(object)_206B).Dispose();
			}
		}
		catch
		{
		}
		_206B = null;
		try
		{
			_206C?.Dispose();
		}
		catch
		{
		}
		_206C = null;
		_206D = null;
	}

	private static string _2007()
	{
		string text = _2010._00A0(_2010._00A0._1680_2059).Replace("\\", "\\\\").Replace("'", "\\'");
		return "(() => {\n  const post = (o) => { try { chrome.webview.postMessage(JSON.stringify(o)); } catch (e) {} };\n  if (window.__cohPing) { try { clearInterval(window.__cohPing); } catch (e) {} window.__cohPing = null; }\n  if (window.__cohWs) { try { window.__cohWs.close(); } catch (e) {} window.__cohWs = null; }\n  window.__cohState = 'boot';\n\n  const challengeLike = () => {\n    const t = (document.title || '').toLowerCase();\n    const b = (document.body && (document.body.innerText || '')) || '';\n    const low = b.toLowerCase();\n    return t.includes('ddos') || t.includes('guard')\n      || low.includes('checking your browser') || low.includes('ddos-guard')\n      || low.includes('could not verify') || low.includes('manual check')\n      || low.includes('looks too much like a bot') || low.includes('complete the manual')\n      || !!document.querySelector('#ddg-iframe, iframe[src*=\"ddos\"], .ddos-guard, .cf-challenge, #challenge-form');\n  };\n\n  const send = (ws, event, data) => {\n    try {\n      if (ws && ws.readyState === 1)\n        ws.send(JSON.stringify({ id: String(Date.now()), event: event, data: data }));\n    } catch (e) {}\n  };\n\n  const bootstrapHttp = () => {\n    try {\n      fetch('/api/live-drops', { credentials: 'include' })\n        .then(r => r.ok ? r.json() : null)\n        .then(j => {\n          if (!j) return;\n          const list = [].concat(j.liveDrops || [], j.hotDrops || []);\n          let n = 0;\n          for (const d of list) {\n            if (!d || n >= 40) break;\n            post({ t: 'msg', d: JSON.stringify({ event: 'live_drops.new', data: d }) });\n            n++;\n          }\n          if (n > 0) post({ t: 'log', m: 'HTTP live-drops: ' + n });\n        })\n        .catch(() => {});\n    } catch (e) {}\n  };\n\n  const connect = () => {\n    if (window.__cohState === 'open' || window.__cohState === 'connecting') return;\n    if (challengeLike()) { post({ t: 'challenge' }); setTimeout(arm, 1000); return; }\n    window.__cohState = 'connecting';\n    try {\n      const ws = new WebSocket('" + text + "');\n      window.__cohWs = ws;\n      ws.onopen = () => {\n        window.__cohState = 'open';\n        post({ t: 'open' });\n        // сайт без subscribe не шлёт live_drops.new — только online\n        send(ws, 'subscribe', 'live_drops');\n        if (window.__cohPing) clearInterval(window.__cohPing);\n        window.__cohPing = setInterval(() => send(ws, 'ping', {}), 30000);\n        bootstrapHttp();\n      };\n      ws.onerror = () => { post({ t: 'error' }); };\n      ws.onclose = () => {\n        window.__cohState = 'closed';\n        window.__cohWs = null;\n        if (window.__cohPing) { clearInterval(window.__cohPing); window.__cohPing = null; }\n        post({ t: 'close' });\n        setTimeout(connect, 1000);\n      };\n      ws.onmessage = (ev) => {\n        try { post({ t: 'msg', d: typeof ev.data === 'string' ? ev.data : '' }); } catch (e) {}\n      };\n    } catch (e) {\n      window.__cohState = 'dead';\n      post({ t: 'log', m: 'WS create: ' + (e && e.message ? e.message : e) });\n      setTimeout(connect, 1000);\n    }\n  };\n\n  const arm = () => {\n    if (challengeLike()) {\n      post({ t: 'challenge' });\n      setTimeout(arm, 1000);\n      return;\n    }\n    connect();\n  };\n\n  if (document.readyState === 'complete') setTimeout(arm, 50);\n  else window.addEventListener('load', () => setTimeout(arm, 50));\n  setTimeout(arm, 1000);\n})();";
	}

	[global::_00A0._2000(0)]
	[CompilerGenerated]
	private void _00A0([global::_00A0._1680(2)] object _, object P_1)
	{
		_2002();
	}

	[global::_00A0._2000(0)]
	[CompilerGenerated]
	private void _00A0([global::_00A0._1680(2)] object _, CoreWebView2ProcessFailedEventArgs P_1)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		Action<string> action = _2064;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(18, 1);
		defaultInterpolatedStringHandler.AppendLiteral("Chromium process: ");
		defaultInterpolatedStringHandler.AppendFormatted<CoreWebView2ProcessFailedKind>(P_1.ProcessFailedKind);
		action(defaultInterpolatedStringHandler.ToStringAndClear());
		_2063("Chromium crash — restart…");
		if (!_3000)
		{
			_00A0(2500);
		}
	}

	[CompilerGenerated]
	private void _00A0([global::_00A0._1680(2)] object _, EventArgs P_1)
	{
		if (!_206F)
		{
			_2002();
		}
	}

	[CompilerGenerated]
	private void _1680([global::_00A0._1680(2)] object _, EventArgs P_1)
	{
		if (!_206F && !_3000)
		{
			_2005();
		}
	}
}
[_2000(1)]
[_1680(0)]
internal sealed class _2014
{
	[CompilerGenerated]
	private readonly string _1680_2003 = "";

	[CompilerGenerated]
	private readonly string _1680_2004 = "";

	[CompilerGenerated]
	private readonly double _1680_2005;

	[CompilerGenerated]
	private readonly string _1680_2006 = "";

	[CompilerGenerated]
	private readonly string _1680_2007 = "";

	[CompilerGenerated]
	private readonly string _1680_2008 = "";

	[CompilerGenerated]
	private readonly double _1680_2009;

	[CompilerGenerated]
	private readonly int _1680_200A;

	[CompilerGenerated]
	private readonly string _1680_200B = "";

	[CompilerGenerated]
	private readonly double _1680_2010;

	[CompilerGenerated]
	private readonly double _1680_2011;

	[SpecialName]
	[CompilerGenerated]
	public string _00A0()
	{
		return _1680_2003;
	}

	[SpecialName]
	[CompilerGenerated]
	public void _00A0(string P_0)
	{
		_1680_2003 = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string _1680()
	{
		return _1680_2004;
	}

	[SpecialName]
	[CompilerGenerated]
	public void _1680(string P_0)
	{
		_1680_2004 = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public double _2000()
	{
		return _1680_2005;
	}

	[SpecialName]
	[CompilerGenerated]
	public void _00A0(double P_0)
	{
		_1680_2005 = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string _2001()
	{
		return _1680_2006;
	}

	[SpecialName]
	[CompilerGenerated]
	public void _2000(string P_0)
	{
		_1680_2006 = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string _2002()
	{
		return _1680_2007;
	}

	[SpecialName]
	[CompilerGenerated]
	public void _2001(string P_0)
	{
		_1680_2007 = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string _2003()
	{
		return _1680_2008;
	}

	[SpecialName]
	[CompilerGenerated]
	public void _2002(string P_0)
	{
		_1680_2008 = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public double _2004()
	{
		return _1680_2009;
	}

	[SpecialName]
	[CompilerGenerated]
	public void _1680(double P_0)
	{
		_1680_2009 = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int _2005()
	{
		return _1680_200A;
	}

	[SpecialName]
	[CompilerGenerated]
	public void _00A0(int P_0)
	{
		_1680_200A = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string _2006()
	{
		return _1680_200B;
	}

	[SpecialName]
	[CompilerGenerated]
	public void _2003(string P_0)
	{
		_1680_200B = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public double _2007()
	{
		return _1680_2010;
	}

	[SpecialName]
	[CompilerGenerated]
	public void _2000(double P_0)
	{
		_1680_2010 = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public double _2008()
	{
		return _1680_2011;
	}

	[SpecialName]
	[CompilerGenerated]
	public void _2001(double P_0)
	{
		_1680_2011 = P_0;
	}

	public static IEnumerable<string> _2004(string P_0)
	{
		if (string.IsNullOrWhiteSpace(P_0))
		{
			yield break;
		}
		yield return P_0;
		string[] array = new string[3]
		{
			"150fx150f",
			"200fx200f",
			"96fx96f"
		};
		foreach (string text in array)
		{
			string text2 = Regex.Replace(P_0, "/\\d+fx\\d+f/?$", "/" + text, RegexOptions.IgnoreCase);
			if (!string.Equals(text2, P_0, StringComparison.OrdinalIgnoreCase))
			{
				yield return text2;
			}
		}
	}

	[_2000(2)]
	public static _2014 _00A0(JsonElement P_0)
	{
		try
		{
			if (!string.Equals(P_0.TryGetProperty("event", out var value) ? (value.GetString() ?? "") : "", "live_drops.new", StringComparison.OrdinalIgnoreCase))
			{
				return null;
			}
			if (!P_0.TryGetProperty("data", out var value2) || value2.ValueKind != JsonValueKind.Object)
			{
				return null;
			}
			string text = ((!value2.TryGetProperty("id", out var value3)) ? "" : ((value3.ValueKind == JsonValueKind.Number) ? value3.GetRawText() : (value3.GetString() ?? "")));
			bool flag = value2.TryGetProperty("hotDrop", out var value4) && value4.ValueKind == JsonValueKind.True;
			string text2 = "";
			string text3 = "";
			string text4 = "";
			double num = 0.0;
			if (value2.TryGetProperty("item", out var value5) && value5.ValueKind == JsonValueKind.Object)
			{
				text2 = (value5.TryGetProperty("marketName", out var value6) ? (value6.GetString() ?? "") : "");
				if (string.IsNullOrEmpty(text2) && value5.TryGetProperty("skin", out var value7))
				{
					text2 = value7.GetString() ?? "";
				}
				text3 = (value5.TryGetProperty("image", out var value8) ? (value8.GetString() ?? "") : "");
				text4 = ((!value5.TryGetProperty("rarity", out var value9)) ? "" : ((value9.ValueKind == JsonValueKind.Number) ? value9.GetRawText() : (value9.GetString() ?? "")));
				num = (value5.TryGetProperty("price", out var value10) ? _1680(value10) : 0.0);
			}
			string text5 = "";
			if (value2.TryGetProperty("user", out var value11) && value11.ValueKind == JsonValueKind.Object)
			{
				text5 = (value11.TryGetProperty("nickname", out var value12) ? (value12.GetString() ?? "") : "");
			}
			double num2 = 1.0;
			if (flag)
			{
				num2 = 1.15;
			}
			_2014 obj = new _2014();
			obj._00A0(text);
			obj._1680(text2);
			obj._00A0(num);
			obj._2000(text3);
			obj._2001(text4);
			obj._2002(flag ? "HOT" : "");
			obj._1680(0.0);
			obj._00A0(0);
			obj._2003(text5);
			obj._2000(num2);
			obj._2001((double)DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() / 1000.0);
			return obj;
		}
		catch
		{
			return null;
		}
	}

	private static double _1680(JsonElement P_0)
	{
		double value;
		double result;
		return P_0.ValueKind switch
		{
			JsonValueKind.Number => P_0.TryGetDouble(out value) ? value : 0.0, 
			JsonValueKind.String => double.TryParse(P_0.GetString(), NumberStyles.Float, CultureInfo.InvariantCulture, out result) ? result : 0.0, 
			_ => 0.0, 
		};
	}
}
[_2000(1)]
[_1680(0)]
internal sealed class _2015 : IEquatable<_2015>
{
	[CompilerGenerated]
	private readonly string _1680_2012;

	[CompilerGenerated]
	private readonly double _1680_2013;

	[CompilerGenerated]
	private readonly string _1680_2014;

	[CompilerGenerated]
	private readonly string _1680_2015;

	[CompilerGenerated]
	private Type _2000_205F
	{
		[CompilerGenerated]
		get
		{
			return typeof(_2015);
		}
	}

	public _2015(string P_0, double P_1, string P_2, string P_3)
	{
		_1680_2012 = P_0;
		_1680_2013 = P_1;
		_1680_2014 = P_2;
		_1680_2015 = P_3;
		base._002Ector();
	}

	[SpecialName]
	[CompilerGenerated]
	public string _1680()
	{
		return _1680_2012;
	}

	[SpecialName]
	[CompilerGenerated]
	public void _00A0(string P_0)
	{
		_1680_2012 = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public double _2000()
	{
		return _1680_2013;
	}

	[SpecialName]
	[CompilerGenerated]
	public void _00A0(double P_0)
	{
		_1680_2013 = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string _2001()
	{
		return _1680_2014;
	}

	[SpecialName]
	[CompilerGenerated]
	public void _1680(string P_0)
	{
		_1680_2014 = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string _2002()
	{
		return _1680_2015;
	}

	[SpecialName]
	[CompilerGenerated]
	public void _2000(string P_0)
	{
		_1680_2015 = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("Signal");
		stringBuilder.Append(" { ");
		if (_00A0(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool _00A0(StringBuilder P_0)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		P_0.Append("Level = ");
		P_0.Append((object?)_1680());
		P_0.Append(", Score = ");
		P_0.Append(_2000().ToString());
		P_0.Append(", Title = ");
		P_0.Append((object?)_2001());
		P_0.Append(", Detail = ");
		P_0.Append((object?)_2002());
		return true;
	}

	[_2000(2)]
	[CompilerGenerated]
	public static bool operator !=(_2015 P_0, _2015 P_1)
	{
		return !(P_0 == P_1);
	}

	[_2000(2)]
	[CompilerGenerated]
	public static bool operator ==(_2015 P_0, _2015 P_1)
	{
		if ((object)P_0 != P_1)
		{
			return P_0?.Equals(P_1) ?? false;
		}
		return true;
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (((EqualityComparer<Type>.Default.GetHashCode(_2000_205F) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(_1680_2012)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(_1680_2013)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(_1680_2014)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(_1680_2015);
	}

	[_2000(2)]
	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		return Equals(P_0 as _2015);
	}

	[_2000(2)]
	[CompilerGenerated]
	public bool Equals(_2015 P_0)
	{
		if ((object)this != P_0)
		{
			if ((object)P_0 != null && _2000_205F == P_0._2000_205F && EqualityComparer<string>.Default.Equals(_1680_2012, P_0._1680_2012) && EqualityComparer<double>.Default.Equals(_1680_2013, P_0._1680_2013) && EqualityComparer<string>.Default.Equals(_1680_2014, P_0._1680_2014))
			{
				return EqualityComparer<string>.Default.Equals(_1680_2015, P_0._1680_2015);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public _2015 _2003()
	{
		return new _2015(this);
	}

	[CompilerGenerated]
	private _2015(_2015 P_0)
	{
		_1680_2012 = P_0._1680_2012;
		_1680_2013 = P_0._1680_2013;
		_1680_2014 = P_0._1680_2014;
		_1680_2015 = P_0._1680_2015;
	}

	[CompilerGenerated]
	public void _00A0(out string P_0, out double P_1, out string P_2, out string P_3)
	{
		P_0 = _1680();
		P_1 = _2000();
		P_2 = _2001();
		P_3 = _2002();
	}
}
[_2000(1)]
[global::_00A0._1680(0)]
internal sealed class _2022
{
	[Serializable]
	[CompilerGenerated]
	private sealed class _00A0
	{
		[global::_00A0._1680(0)]
		public static readonly _00A0 _2000_2033 = new _00A0();

		[global::_00A0._1680(0)]
		public static Func<_2014, double> _2000_2036;

		[global::_00A0._1680(0)]
		public static Func<double, double> _2000_203E;

		[global::_00A0._1680(0)]
		public static Func<_2014, double> _2000_2047;

		[global::_00A0._1680(0)]
		public static Func<double, double> _2000_2048;

		[global::_00A0._1680(0)]
		public static Func<_2014, double> _2000_2049;

		[global::_00A0._1680(0)]
		public static Func<_2014, double> _2000_204A;

		[_2000(0)]
		internal double _00A0(_2014 P_0)
		{
			return P_0._2000();
		}

		internal double _00A0(double P_0)
		{
			return P_0;
		}

		[_2000(0)]
		internal double _1680(_2014 P_0)
		{
			return P_0._2000();
		}

		internal double _1680(double P_0)
		{
			return P_0;
		}

		[_2000(0)]
		internal double _2000(_2014 P_0)
		{
			return P_0._2000();
		}

		[_2000(0)]
		internal double _2001(_2014 P_0)
		{
			return P_0._2000();
		}
	}

	[CompilerGenerated]
	private sealed class _1680
	{
		public double _2000_204B;

		[global::_00A0._1680(0)]
		public _2022 _2000_204C;

		public double _2000_204D;

		[_2000(0)]
		internal bool _00A0(_2014 P_0)
		{
			return _2022._1680(P_0, _2000_204B);
		}

		[_2000(0)]
		internal bool _1680(_2014 P_0)
		{
			return _2000_204C._00A0(P_0, _2000_204D, _2000_204B);
		}

		[_2000(0)]
		internal bool _2000(_2014 P_0)
		{
			return _2022._1680(P_0, _2000_204B);
		}

		[_2000(0)]
		internal bool _2001(_2014 P_0)
		{
			return _2000_204C._00A0(P_0, _2000_204D, _2000_204B);
		}
	}

	private readonly int _1680_2022 = 70;

	private readonly int _1680_2024 = 10;

	private readonly LinkedList<_2014> _1680_2025 = new LinkedList<_2014>();

	private readonly Queue<double> _1680_2027 = new Queue<double>();

	[CompilerGenerated]
	private int _1680_2028;

	[CompilerGenerated]
	private int _1680_2029;

	[CompilerGenerated]
	private int _1680_202A;

	[CompilerGenerated]
	private int _1680_202B;

	[global::_00A0._1680(2)]
	[CompilerGenerated]
	private _2015 _1680_202C;

	private double _1680_202D = 42.0;

	[global::_00A0._1680(2)]
	public _2015 _2000_2060
	{
		[_2000(2)]
		[CompilerGenerated]
		get
		{
			return _1680_202C;
		}
		[_2000(2)]
		[CompilerGenerated]
		private set
		{
			_1680_202C = obj;
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public int _00A0()
	{
		return _1680_2028;
	}

	[SpecialName]
	[CompilerGenerated]
	private void _00A0(int P_0)
	{
		_1680_2028 = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int _1680()
	{
		return _1680_2029;
	}

	[SpecialName]
	[CompilerGenerated]
	private void _1680(int P_0)
	{
		_1680_2029 = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int _2000()
	{
		return _1680_202A;
	}

	[SpecialName]
	[CompilerGenerated]
	private void _2000(int P_0)
	{
		_1680_202A = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int _2001()
	{
		return _1680_202B;
	}

	[SpecialName]
	[CompilerGenerated]
	private void _2001(int P_0)
	{
		_1680_202B = P_0;
	}

	private double _00A0(IReadOnlyList<_2014> P_0)
	{
		if (P_0.Count == 0)
		{
			return 0.0;
		}
		List<double> list = (from obj in P_0
			select obj._2000() into result
			orderby result
			select result).ToList();
		int num = list.Count / 2;
		if (list.Count % 2 != 0)
		{
			return list[num];
		}
		return (list[num - 1] + list[num]) / 2.0;
	}

	private double _00A0(IReadOnlyList<_2014> P_0, double P_1)
	{
		if (P_0.Count == 0)
		{
			return 0.0;
		}
		List<double> list = (from obj in P_0
			select obj._2000() into result
			orderby result
			select result).ToList();
		int index = (int)Math.Clamp(Math.Round((double)(list.Count - 1) * P_1), 0.0, list.Count - 1);
		return list[index];
	}

	private static double _00A0(_2014 P_0, double P_1)
	{
		if (!(P_1 > 1.0))
		{
			return 1.0;
		}
		return P_0._2000() / P_1;
	}

	private static bool _00A0(_2014 P_0)
	{
		return string.Equals(P_0._2003(), "HOT", StringComparison.OrdinalIgnoreCase);
	}

	private static bool _1680(_2014 P_0, double P_1)
	{
		return _00A0(P_0, P_1) >= 2.2;
	}

	private bool _00A0(_2014 P_0, double P_1, double P_2)
	{
		if (!(P_0._2000() >= P_1) && !(_00A0(P_0, P_2) >= 1.75))
		{
			if (_00A0(P_0))
			{
				return P_0._2000() >= P_2;
			}
			return false;
		}
		return true;
	}

	private bool _2000(_2014 P_0, double P_1)
	{
		if (!(_00A0(P_0, P_1) >= 6.0))
		{
			return P_0._2000() >= 18000.0;
		}
		return true;
	}

	private bool _1680(_2014 P_0, double P_1, double P_2)
	{
		if (!_00A0(P_0, P_1, P_2))
		{
			return _1680(P_0, P_2);
		}
		return true;
	}

	private bool _2001(_2014 P_0, double P_1)
	{
		if (P_0._2000() < Math.Max(60.0, P_1 * 0.42))
		{
			return !_00A0(P_0);
		}
		return false;
	}

	private void _1680(_2014 P_0)
	{
		_1680_2025.AddLast(P_0);
		while (_1680_2025.Count > 800)
		{
			_1680_2025.RemoveFirst();
		}
		_1680_2027.Enqueue(P_0._2008());
		while (_1680_2027.Count > 70)
		{
			_1680_2027.Dequeue();
		}
		int num = _2001();
		_2001(num + 1);
		List<_2014> list = _2002(Math.Min(_1680_2022, _1680_2025.Count));
		double num2 = _00A0(list);
		double num3 = _00A0(list, 0.85);
		double num4 = _00A0(P_0, num2);
		if (Math.Abs(P_0._2007() - num4) > 0.01 || P_0._2007() < 1.05)
		{
			_2014 obj = new _2014();
			obj._00A0(P_0._00A0());
			obj._1680(P_0._1680());
			obj._00A0(P_0._2000());
			obj._2000(P_0._2001());
			obj._2001(P_0._2002());
			obj._2002(P_0._2003());
			obj._1680(P_0._2004());
			obj._00A0(P_0._2005());
			obj._2003(P_0._2006());
			obj._2000(Math.Round(num4, 2));
			obj._2001(P_0._2008());
			_2014 obj2 = obj;
			_1680_2025.RemoveLast();
			_1680_2025.AddLast(obj2);
			P_0 = obj2;
		}
		if (_2001(P_0, num2) && !_1680(P_0, num3, num2))
		{
			num = _00A0();
			_00A0(num + 1);
			_1680(0);
			return;
		}
		if (_1680() == 0 && _00A0() > 0)
		{
			_2000(_00A0());
		}
		_1680(_1680(P_0, num3, num2) ? (_1680() + 1) : 0);
		_00A0(0);
	}

	public _2015 _2000(_2014 P_0)
	{
		_1680(P_0);
		_2000_2060 = _2005();
		return _2000_2060;
	}

	[return: global::_00A0._1680(2)]
	public _2015 _00A0(IEnumerable<_2014> P_0)
	{
		bool flag = false;
		foreach (_2014 item in P_0)
		{
			_1680(item);
			flag = true;
		}
		if (!flag)
		{
			return _2000_2060;
		}
		_2000_2060 = _2005();
		return _2000_2060;
	}

	private List<_2014> _2002(int P_0)
	{
		return _1680_2025.TakeLast(P_0).ToList();
	}

	public double _2003()
	{
		List<double> list = _1680_2027.ToList();
		if (list.Count < 2)
		{
			return 0.0;
		}
		double num = list[list.Count - 1] - list[0];
		if (!(num <= 0.0))
		{
			return (double)(list.Count - 1) / num * 60.0;
		}
		return 0.0;
	}

	public Dictionary<string, double> _2004()
	{
		List<_2014> list = _2002(_1680_2022);
		List<_2014> list2 = _2002(_1680_2024);
		if (list.Count == 0)
		{
			return new Dictionary<string, double>
			{
				["n"] = 0.0,
				["avg_price"] = 0.0,
				["momentum"] = 1.0,
				["high_mult_share"] = 0.0,
				["fat_share"] = 0.0,
				["case_open_rate"] = 0.0,
				["short_mult"] = 0.0,
				["short_avg"] = 0.0,
				["short_fat"] = 0.0,
				["median"] = 0.0,
				["p80"] = 0.0,
				["p85"] = 0.0
			};
		}
		int count = list.Count;
		double num = list.Average([_2000(0)] (_2014 P_0) => P_0._2000());
		double num2 = ((list2.Count > 0) ? list2.Average([_2000(0)] (_2014 P_0) => P_0._2000()) : num);
		double value = _00A0(list, 0.8);
		double num3 = _00A0(list, 0.85);
		double num4 = _00A0(list);
		return new Dictionary<string, double>
		{
			["n"] = count,
			["avg_price"] = num,
			["momentum"] = ((num > 1.0) ? (num2 / num) : 1.0),
			["high_mult_share"] = (double)list.Count([_2000(0)] (_2014 P_0) => _1680(P_0, num4)) / (double)count,
			["fat_share"] = (double)list.Count([_2000(0)] (_2014 P_0) => _00A0(P_0, num3, num4)) / (double)count,
			["case_open_rate"] = 0.0,
			["short_mult"] = ((list2.Count > 0) ? ((double)list2.Count([_2000(0)] (_2014 P_0) => _1680(P_0, num4)) / (double)list2.Count) : 0.0),
			["short_avg"] = num2,
			["short_fat"] = ((list2.Count > 0) ? ((double)list2.Count([_2000(0)] (_2014 P_0) => _00A0(P_0, num3, num4)) / (double)list2.Count) : 0.0),
			["median"] = num4,
			["p80"] = value,
			["p85"] = num3
		};
	}

	public _2015 _2005()
	{
		Dictionary<string, double> dictionary = _2004();
		if (dictionary["n"] < 12.0)
		{
			return new _2015("COLD", 32.0, "Ждать", "Мало данных — копим ленту…");
		}
		double num = 38.0;
		List<string> list = new List<string>();
		_2014 value = _1680_2025.Last.Value;
		double num2 = dictionary["momentum"];
		double num3 = dictionary["p85"];
		double num4 = dictionary["median"];
		double num5 = _00A0(value, num4);
		if (num2 >= 1.55)
		{
			num += 14.0;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(7, 1);
			defaultInterpolatedStringHandler.AppendLiteral("spike ×");
			defaultInterpolatedStringHandler.AppendFormatted(num2, "0.00");
			list.Add(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		else if (num2 >= 1.25)
		{
			num += 9.0;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(6, 1);
			defaultInterpolatedStringHandler.AppendLiteral("рост ×");
			defaultInterpolatedStringHandler.AppendFormatted(num2, "0.00");
			list.Add(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		else if (num2 >= 1.1)
		{
			num += 4.0;
		}
		else if (num2 <= 0.7)
		{
			num -= 12.0;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(10, 1);
			defaultInterpolatedStringHandler.AppendLiteral("просадка ×");
			defaultInterpolatedStringHandler.AppendFormatted(num2, "0.00");
			list.Add(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		else if (num2 <= 0.9)
		{
			num -= 6.0;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(8, 1);
			defaultInterpolatedStringHandler.AppendLiteral("слабее ×");
			defaultInterpolatedStringHandler.AppendFormatted(num2, "0.00");
			list.Add(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		double num6 = dictionary["high_mult_share"];
		if (num6 >= 0.16)
		{
			num += 11.0;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(7, 1);
			defaultInterpolatedStringHandler.AppendLiteral("×2.2+ ");
			defaultInterpolatedStringHandler.AppendFormatted(num6 * 100.0, "0");
			defaultInterpolatedStringHandler.AppendLiteral("%");
			list.Add(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		else if (num6 >= 0.09)
		{
			num += 7.0;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(7, 1);
			defaultInterpolatedStringHandler.AppendLiteral("×2.2+ ");
			defaultInterpolatedStringHandler.AppendFormatted(num6 * 100.0, "0");
			defaultInterpolatedStringHandler.AppendLiteral("%");
			list.Add(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		else if (num6 >= 0.05)
		{
			num += 3.0;
		}
		else if (num6 < 0.02)
		{
			num -= 5.0;
			list.Add("мало жирных");
		}
		double num7 = dictionary["short_mult"];
		double num8 = dictionary["short_fat"];
		if (num7 >= 0.35)
		{
			num += 14.0;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(14, 1);
			defaultInterpolatedStringHandler.AppendLiteral("сейчас ×2.2+ ");
			defaultInterpolatedStringHandler.AppendFormatted(num7 * 100.0, "0");
			defaultInterpolatedStringHandler.AppendLiteral("%");
			list.Add(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		else if (num7 >= 0.22)
		{
			num += 9.0;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(14, 1);
			defaultInterpolatedStringHandler.AppendLiteral("сейчас ×2.2+ ");
			defaultInterpolatedStringHandler.AppendFormatted(num7 * 100.0, "0");
			defaultInterpolatedStringHandler.AppendLiteral("%");
			list.Add(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		else if (num7 >= 0.12)
		{
			num += 5.0;
		}
		else if (num7 < 0.04)
		{
			num -= 4.0;
		}
		if (num8 >= 0.4)
		{
			num += 12.0;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(15, 1);
			defaultInterpolatedStringHandler.AppendLiteral("сейчас жирные ");
			defaultInterpolatedStringHandler.AppendFormatted(num8 * 100.0, "0");
			defaultInterpolatedStringHandler.AppendLiteral("%");
			list.Add(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		else if (num8 >= 0.25)
		{
			num += 8.0;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(15, 1);
			defaultInterpolatedStringHandler.AppendLiteral("сейчас жирные ");
			defaultInterpolatedStringHandler.AppendFormatted(num8 * 100.0, "0");
			defaultInterpolatedStringHandler.AppendLiteral("%");
			list.Add(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		else if (num8 >= 0.15)
		{
			num += 4.0;
		}
		else if (num8 < 0.08)
		{
			num -= 3.0;
		}
		double num9 = dictionary["fat_share"];
		if (num9 >= 0.22)
		{
			num += 6.0;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(8, 1);
			defaultInterpolatedStringHandler.AppendLiteral("жирные ");
			defaultInterpolatedStringHandler.AppendFormatted(num9 * 100.0, "0");
			defaultInterpolatedStringHandler.AppendLiteral("%");
			list.Add(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		else if (num9 >= 0.12)
		{
			num += 3.0;
		}
		else if (num9 < 0.05)
		{
			num -= 3.0;
		}
		if (_2000() >= 8 && _1680() >= 2)
		{
			num += (double)Math.Min(12, 5 + _2000() / 4);
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(11, 1);
			defaultInterpolatedStringHandler.AppendLiteral("после суши ");
			defaultInterpolatedStringHandler.AppendFormatted(_2000());
			list.Add(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		else if (_00A0() >= 10)
		{
			num -= 10.0;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(6, 1);
			defaultInterpolatedStringHandler.AppendLiteral("суши ×");
			defaultInterpolatedStringHandler.AppendFormatted(_00A0());
			list.Add(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		else if (_00A0() >= 5)
		{
			num -= 5.0;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(6, 1);
			defaultInterpolatedStringHandler.AppendLiteral("тише ×");
			defaultInterpolatedStringHandler.AppendFormatted(_00A0());
			list.Add(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		if (_1680() >= 4)
		{
			num += 10.0;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(5, 1);
			defaultInterpolatedStringHandler.AppendLiteral("heat×");
			defaultInterpolatedStringHandler.AppendFormatted(_1680());
			list.Add(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		else if (_1680() >= 3)
		{
			num += 6.0;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(5, 1);
			defaultInterpolatedStringHandler.AppendLiteral("heat×");
			defaultInterpolatedStringHandler.AppendFormatted(_1680());
			list.Add(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		else if (_1680() >= 2)
		{
			num += 3.0;
		}
		if (_2000(value, num4))
		{
			num += 14.0;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(6, 2);
			defaultInterpolatedStringHandler.AppendFormatted(_2001(value));
			defaultInterpolatedStringHandler.AppendLiteral(" GOD ×");
			defaultInterpolatedStringHandler.AppendFormatted(num5, "0.0");
			list.Add(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		else if (num5 >= 4.0)
		{
			num += 9.0;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 2);
			defaultInterpolatedStringHandler.AppendFormatted(_2001(value));
			defaultInterpolatedStringHandler.AppendLiteral(" ×");
			defaultInterpolatedStringHandler.AppendFormatted(num5, "0.0");
			list.Add(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		else if (num5 >= 2.2)
		{
			num += 6.0;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 2);
			defaultInterpolatedStringHandler.AppendFormatted(_2001(value));
			defaultInterpolatedStringHandler.AppendLiteral(" ×");
			defaultInterpolatedStringHandler.AppendFormatted(num5, "0.0");
			list.Add(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		else if (_00A0(value, num3, num4))
		{
			num += 5.0;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 2);
			defaultInterpolatedStringHandler.AppendFormatted(_2001(value));
			defaultInterpolatedStringHandler.AppendLiteral(" ");
			defaultInterpolatedStringHandler.AppendFormatted(value._2000(), "0");
			defaultInterpolatedStringHandler.AppendLiteral("₽");
			list.Add(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		else if (_2001(value, num4))
		{
			num -= 4.0;
		}
		else if (value._2000() < num4 * 0.85)
		{
			num -= 2.0;
		}
		if (dictionary["short_avg"] > num4 * 1.35)
		{
			num += 6.0;
			list.Add("короткий avg↑");
		}
		else if (dictionary["short_avg"] < num4 * 0.7)
		{
			num -= 5.0;
			list.Add("короткий avg↓");
		}
		if (num9 >= 0.28 && num6 >= 0.18 && num > 82.0)
		{
			num = 82.0 + (num - 82.0) * 0.4;
		}
		double num10 = Math.Clamp(num, 0.0, 100.0);
		double num11 = ((num10 >= _1680_202D) ? 0.3 : 0.42);
		_1680_202D = (1.0 - num11) * _1680_202D + num11 * num10;
		num = Math.Clamp(_1680_202D, 0.0, 100.0);
		string text;
		string text2;
		string text3;
		if (num >= 72.0)
		{
			text = "FIRE";
			text2 = "Открывать сейчас";
			text3 = "Пик относительно медианы ленты.";
		}
		else if (num >= 55.0)
		{
			text = "HOT";
			text2 = "Можно открывать";
			text3 = "Лента выше фона — хороший момент.";
		}
		else if (num >= 38.0)
		{
			text = "WARM";
			text2 = "Разогрев";
			text3 = "Фон / лёгкий разогрев — можно ждать.";
		}
		else
		{
			text = "COLD";
			text2 = "Ждать";
			text3 = "Слабая фаза относительно окна.";
		}
		string text4 = text3;
		if (list.Count > 0)
		{
			text4 = text4 + " · " + string.Join("; ", list.Take(6));
		}
		return new _2015(text, num, text2, text4);
	}

	private static string _2001(_2014 P_0)
	{
		if (!string.IsNullOrEmpty(P_0._2003()))
		{
			if (P_0._2003().Length <= 22)
			{
				return P_0._2003();
			}
			return P_0._2003().Substring(0, 20) + "…";
		}
		if (!string.IsNullOrEmpty(P_0._1680()))
		{
			if (P_0._1680().Length <= 22)
			{
				return P_0._1680();
			}
			return P_0._1680().Substring(0, 20) + "…";
		}
		return "дроп";
	}

	public IReadOnlyList<_2014> _2003(int P_0)
	{
		return _2002(P_0);
	}
}
[_2000(1)]
[_1680(0)]
internal static class _2024
{
	public static readonly Dictionary<string, string> _1680_202E = new Dictionary<string, string>
	{
		["1d"] = "1 день",
		["3d"] = "3 дня",
		["7d"] = "7 дней",
		["month"] = "месяц",
		["forever"] = "навсегда"
	};

	[SpecialName]
	public static string _00A0()
	{
		return _2010._00A0(_2010._00A0._1680_205F);
	}

	[SpecialName]
	public static string _1680()
	{
		return _2010._00A0(_2010._00A0._1680_2060);
	}

	[SpecialName]
	public static string _2000()
	{
		return _2010._00A0(_2010._00A0._1680_2061);
	}

	public static string _00A0(string P_0, string P_1, long P_2, string P_3)
	{
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(10, 6);
		defaultInterpolatedStringHandler.AppendFormatted(_00A0());
		defaultInterpolatedStringHandler.AppendLiteral("|chal|");
		defaultInterpolatedStringHandler.AppendFormatted(_1680());
		defaultInterpolatedStringHandler.AppendLiteral("|");
		defaultInterpolatedStringHandler.AppendFormatted(P_0);
		defaultInterpolatedStringHandler.AppendLiteral("|");
		defaultInterpolatedStringHandler.AppendFormatted(P_1);
		defaultInterpolatedStringHandler.AppendLiteral("|");
		defaultInterpolatedStringHandler.AppendFormatted(P_2);
		defaultInterpolatedStringHandler.AppendLiteral("|");
		defaultInterpolatedStringHandler.AppendFormatted(P_3);
		return defaultInterpolatedStringHandler.ToStringAndClear();
	}

	[return: _1680(2)]
	public static _2025 _00A0(string P_0)
	{
		string[] array = P_0.Split('|');
		if (array.Length != 8)
		{
			return null;
		}
		if (array[0] != _00A0() || array[1] != "lic" || array[2] != _1680())
		{
			return null;
		}
		if (!long.TryParse(array[5], out var result))
		{
			return null;
		}
		if (!long.TryParse(array[7], out var result2))
		{
			return null;
		}
		return new _2025(array[3], array[4], result, array[6], result2);
	}
}
[_2000(1)]
[_1680(0)]
internal sealed class _2025 : IEquatable<_2025>
{
	[CompilerGenerated]
	private readonly string _1680_202F;

	[CompilerGenerated]
	private readonly string _1680_2032;

	[CompilerGenerated]
	private readonly long _1680_2035;

	[CompilerGenerated]
	private readonly string _1680_2033;

	[CompilerGenerated]
	private readonly long _1680_2036;

	[CompilerGenerated]
	private Type _2000_2061
	{
		[CompilerGenerated]
		get
		{
			return typeof(_2025);
		}
	}

	public _2025(string P_0, string P_1, long P_2, string P_3, long P_4)
	{
		_1680_202F = P_0;
		_1680_2032 = P_1;
		_1680_2035 = P_2;
		_1680_2033 = P_3;
		_1680_2036 = P_4;
		base._002Ector();
	}

	[SpecialName]
	[CompilerGenerated]
	public string _1680()
	{
		return _1680_202F;
	}

	[SpecialName]
	[CompilerGenerated]
	public void _00A0(string P_0)
	{
		_1680_202F = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string _2000()
	{
		return _1680_2032;
	}

	[SpecialName]
	[CompilerGenerated]
	public void _1680(string P_0)
	{
		_1680_2032 = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public long _2001()
	{
		return _1680_2035;
	}

	[SpecialName]
	[CompilerGenerated]
	public void _00A0(long P_0)
	{
		_1680_2035 = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string _2002()
	{
		return _1680_2033;
	}

	[SpecialName]
	[CompilerGenerated]
	public void _2000(string P_0)
	{
		_1680_2033 = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public long _2003()
	{
		return _1680_2036;
	}

	[SpecialName]
	[CompilerGenerated]
	public void _1680(long P_0)
	{
		_1680_2036 = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("LicenseFields");
		stringBuilder.Append(" { ");
		if (_00A0(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool _00A0(StringBuilder P_0)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		P_0.Append("Hwid = ");
		P_0.Append((object?)_1680());
		P_0.Append(", Plan = ");
		P_0.Append((object?)_2000());
		P_0.Append(", ExpiresAt = ");
		P_0.Append(_2001().ToString());
		P_0.Append(", Token = ");
		P_0.Append((object?)_2002());
		P_0.Append(", IssuedAt = ");
		P_0.Append(_2003().ToString());
		return true;
	}

	[_2000(2)]
	[CompilerGenerated]
	public static bool operator !=(_2025 P_0, _2025 P_1)
	{
		return !(P_0 == P_1);
	}

	[_2000(2)]
	[CompilerGenerated]
	public static bool operator ==(_2025 P_0, _2025 P_1)
	{
		if ((object)P_0 != P_1)
		{
			return P_0?.Equals(P_1) ?? false;
		}
		return true;
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return ((((EqualityComparer<Type>.Default.GetHashCode(_2000_2061) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(_1680_202F)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(_1680_2032)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(_1680_2035)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(_1680_2033)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(_1680_2036);
	}

	[_2000(2)]
	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		return Equals(P_0 as _2025);
	}

	[_2000(2)]
	[CompilerGenerated]
	public bool Equals(_2025 P_0)
	{
		if ((object)this != P_0)
		{
			if ((object)P_0 != null && _2000_2061 == P_0._2000_2061 && EqualityComparer<string>.Default.Equals(_1680_202F, P_0._1680_202F) && EqualityComparer<string>.Default.Equals(_1680_2032, P_0._1680_2032) && EqualityComparer<long>.Default.Equals(_1680_2035, P_0._1680_2035) && EqualityComparer<string>.Default.Equals(_1680_2033, P_0._1680_2033))
			{
				return EqualityComparer<long>.Default.Equals(_1680_2036, P_0._1680_2036);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public _2025 _2004()
	{
		return new _2025(this);
	}

	[CompilerGenerated]
	private _2025(_2025 P_0)
	{
		_1680_202F = P_0._1680_202F;
		_1680_2032 = P_0._1680_2032;
		_1680_2035 = P_0._1680_2035;
		_1680_2033 = P_0._1680_2033;
		_1680_2036 = P_0._1680_2036;
	}

	[CompilerGenerated]
	public void _00A0(out string P_0, out string P_1, out long P_2, out string P_3, out long P_4)
	{
		P_0 = _1680();
		P_1 = _2000();
		P_2 = _2001();
		P_3 = _2002();
		P_4 = _2003();
	}
}
[_2000(1)]
[global::_00A0._1680(0)]
internal static class _2027
{
	[_2000(0)]
	private enum _00A0
	{
		_2000_204E,
		_2000_204F,
		_2000_2050,
		_2000_2051
	}

	[CompilerGenerated]
	private sealed class _1680
	{
		[global::_00A0._1680(0)]
		public Action _2000_2052;

		internal void _00A0()
		{
			_1680(_2000_2052);
		}
	}

	[SpecialName]
	private static string _00A0()
	{
		return (Environment.GetEnvironmentVariable("COH_LICENSE_URL") ?? _2010._00A0(_2010._00A0._1680_205C)).TrimEnd('/');
	}

	public static string _1680()
	{
		List<string> list = new List<string>();
		try
		{
			using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Cryptography");
			string text = registryKey?.GetValue("MachineGuid")?.ToString();
			if (!string.IsNullOrEmpty(text))
			{
				list.Add(text);
			}
		}
		catch
		{
		}
		list.Add(Environment.GetEnvironmentVariable("COMPUTERNAME") ?? "");
		list.Add(Environment.GetEnvironmentVariable("USERNAME") ?? "");
		return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(string.Join("|", list)))).ToLowerInvariant().Substring(0, 40);
	}

	private static bool _00A0(string P_0, string P_1)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			byte[] array = Convert.FromHexString(_2024._2000());
			byte[] array2 = Convert.FromHexString(P_1);
			Ed25519Signer val = new Ed25519Signer();
			val.Init(false, (ICipherParameters)new Ed25519PublicKeyParameters(array, 0));
			byte[] bytes = Encoding.UTF8.GetBytes(P_0);
			val.BlockUpdate(bytes, 0, bytes.Length);
			return val.VerifySignature(array2);
		}
		catch
		{
			return false;
		}
	}

	[return: global::_00A0._1680(new byte[] { 0, 1, 1 })]
	private static (string payload, string sig)? _2000()
	{
		try
		{
			using RegistryKey registryKey = Registry.CurrentUser.OpenSubKey(_2010._00A0(_2010._00A0._1680_205D));
			string text = registryKey?.GetValue(_2010._00A0(_2010._00A0._1680_205E))?.ToString();
			if (string.IsNullOrEmpty(text) || !text.Contains("||"))
			{
				return null;
			}
			int num = text.IndexOf("||", StringComparison.Ordinal);
			string item = text.Substring(0, num);
			string text2 = text;
			int num2 = num + 2;
			return (item, text2.Substring(num2, text2.Length - num2));
		}
		catch
		{
			return null;
		}
	}

	private static void _1680(string P_0, string P_1)
	{
		using RegistryKey registryKey = Registry.CurrentUser.CreateSubKey(_2010._00A0(_2010._00A0._1680_205D));
		registryKey.SetValue(_2010._00A0(_2010._00A0._1680_205E), P_0 + "||" + P_1);
	}

	public static void _2001()
	{
		try
		{
			Registry.CurrentUser.DeleteSubKeyTree(_2010._00A0(_2010._00A0._1680_205D), throwOnMissingSubKey: false);
		}
		catch
		{
		}
	}

	public static bool _2002()
	{
		(string, string)? tuple = _2000();
		if (!tuple.HasValue)
		{
			return false;
		}
		var (text, text2) = tuple.Value;
		if (!_00A0(text, text2))
		{
			return false;
		}
		_2025 obj = _2024._00A0(text);
		if ((object)obj == null)
		{
			return false;
		}
		if (obj._1680() != _1680())
		{
			return false;
		}
		if (obj._2001() > 0 && DateTimeOffset.UtcNow.ToUnixTimeSeconds() >= obj._2001())
		{
			_2001();
			return false;
		}
		return true;
	}

	public static string _2003()
	{
		if (!_2002())
		{
			return "Лицензия: нет";
		}
		(string, string)? tuple = _2000();
		if (!tuple.HasValue)
		{
			return "Лицензия: нет";
		}
		_2025 obj = _2024._00A0(tuple.Value.Item1);
		if ((object)obj == null)
		{
			return "Лицензия: нет";
		}
		string valueOrDefault = _2024._1680_202E.GetValueOrDefault(obj._2000(), obj._2000());
		if (obj._2001() <= 0)
		{
			return "Лицензия: " + valueOrDefault;
		}
		string value = DateTimeOffset.FromUnixTimeSeconds(obj._2001()).ToLocalTime().ToString("dd.MM.yyyy HH:mm");
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(28, 3);
		defaultInterpolatedStringHandler.AppendLiteral("Лицензия: ");
		defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault);
		defaultInterpolatedStringHandler.AppendLiteral(" · до ");
		defaultInterpolatedStringHandler.AppendFormatted(value);
		defaultInterpolatedStringHandler.AppendLiteral(" · осталось ");
		defaultInterpolatedStringHandler.AppendFormatted(_00A0(obj._2001()));
		return defaultInterpolatedStringHandler.ToStringAndClear();
	}

	private static string _00A0(long P_0)
	{
		long num = P_0 - DateTimeOffset.UtcNow.ToUnixTimeSeconds();
		if (num <= 0)
		{
			return "истекла";
		}
		long num2 = num / 86400;
		long num3 = num % 86400 / 3600;
		long num4 = num % 3600 / 60;
		if (num2 > 0)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 2);
			defaultInterpolatedStringHandler.AppendFormatted(num2);
			defaultInterpolatedStringHandler.AppendLiteral("д ");
			defaultInterpolatedStringHandler.AppendFormatted(num3);
			defaultInterpolatedStringHandler.AppendLiteral("ч");
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}
		if (num3 > 0)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 2);
			defaultInterpolatedStringHandler.AppendFormatted(num3);
			defaultInterpolatedStringHandler.AppendLiteral("ч ");
			defaultInterpolatedStringHandler.AppendFormatted(num4);
			defaultInterpolatedStringHandler.AppendLiteral("м");
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}
		if (num4 > 0)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 1);
			defaultInterpolatedStringHandler.AppendFormatted(num4);
			defaultInterpolatedStringHandler.AppendLiteral("м");
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}
		return "<1м";
	}

	[return: global::_00A0._1680(new byte[] { 0, 1 })]
	public static (bool ok, string msg) _00A0(string P_0)
	{
		if (_2002())
		{
			return (ok: true, msg: "Уже активировано на этом ПК");
		}
		P_0 = P_0.Trim().ToUpperInvariant();
		string text = _1680();
		using HttpClient httpClient = new HttpClient
		{
			Timeout = TimeSpan.FromSeconds(15.0)
		};
		httpClient.DefaultRequestHeaders.TryAddWithoutValidation("User-Agent", _2010._00A0(_2010._00A0._1680_205B));
		try
		{
			Dictionary<string, object> body = new Dictionary<string, object>
			{
				["key"] = P_0,
				["hwid"] = text,
				["app_id"] = _2024._1680()
			};
			(bool, int, string) tuple = _00A0(httpClient, _00A0() + "/v1/challenge", body);
			if (!tuple.Item1)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(12, 2);
				defaultInterpolatedStringHandler.AppendLiteral("Challenge: ");
				defaultInterpolatedStringHandler.AppendFormatted(tuple.Item2);
				defaultInterpolatedStringHandler.AppendLiteral(" ");
				defaultInterpolatedStringHandler.AppendFormatted(tuple.Item3.Substring(0, Math.Min(200, tuple.Item3.Length)));
				return (ok: false, msg: defaultInterpolatedStringHandler.ToStringAndClear());
			}
			using JsonDocument jsonDocument = JsonDocument.Parse(tuple.Item3);
			JsonElement rootElement = jsonDocument.RootElement;
			if ((rootElement.GetProperty("protocol").GetString() ?? "") != _2024._00A0())
			{
				return (ok: false, msg: "Сервер на старом протоколе — обнови license-server");
			}
			string text2 = rootElement.GetProperty("nonce").GetString() ?? "";
			long @int = rootElement.GetProperty("ts").GetInt64();
			string text3 = (rootElement.TryGetProperty("plan", out var value) ? (value.GetString() ?? "forever") : "forever");
			string text4 = _2024._00A0(P_0, text2, @int, text3);
			string text5 = rootElement.GetProperty("challenge_sig").GetString() ?? "";
			if (!_00A0(text4, text5))
			{
				return (ok: false, msg: "Подпись challenge неверна (MITM / чужой сервер?)");
			}
			Dictionary<string, object> body2 = new Dictionary<string, object>
			{
				["key"] = P_0,
				["hwid"] = text,
				["nonce"] = text2,
				["ts"] = @int,
				["app_id"] = _2024._1680()
			};
			(bool, int, string) tuple2 = _00A0(httpClient, _00A0() + "/v1/activate", body2);
			if (!tuple2.Item1)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(11, 2);
				defaultInterpolatedStringHandler.AppendLiteral("Activate: ");
				defaultInterpolatedStringHandler.AppendFormatted(tuple2.Item2);
				defaultInterpolatedStringHandler.AppendLiteral(" ");
				defaultInterpolatedStringHandler.AppendFormatted(tuple2.Item3.Substring(0, Math.Min(240, tuple2.Item3.Length)));
				return (ok: false, msg: defaultInterpolatedStringHandler.ToStringAndClear());
			}
			using JsonDocument jsonDocument2 = JsonDocument.Parse(tuple2.Item3);
			JsonElement rootElement2 = jsonDocument2.RootElement;
			JsonElement value3;
			if (!rootElement2.TryGetProperty("ok", out var value2) || !value2.GetBoolean())
			{
				return (ok: false, msg: rootElement2.TryGetProperty("message", out value3) ? (value3.GetString() ?? "отказ") : "отказ");
			}
			string text6 = rootElement2.GetProperty("license_payload").GetString() ?? "";
			string text7 = rootElement2.GetProperty("license_sig").GetString() ?? "";
			if (string.IsNullOrEmpty(text6) || string.IsNullOrEmpty(text7))
			{
				return (ok: false, msg: "Пустой license payload");
			}
			if (!_00A0(text6, text7))
			{
				return (ok: false, msg: "Подпись лицензии неверна — активация отклонена");
			}
			_2025 obj = _2024._00A0(text6);
			if ((object)obj == null)
			{
				return (ok: false, msg: "Битый license payload");
			}
			if (obj._1680() != text)
			{
				return (ok: false, msg: "Лицензия на другой HWID");
			}
			if (obj._2000() != text3)
			{
				return (ok: false, msg: "План в лицензии не совпал с challenge");
			}
			_1680(text6, text7);
			if (!_2002())
			{
				return (ok: false, msg: "Не удалось сохранить лицензию локально");
			}
			string valueOrDefault = _2024._1680_202E.GetValueOrDefault(obj._2000(), obj._2000());
			if (obj._2001() <= 0)
			{
				return (ok: true, msg: "Активировано " + valueOrDefault + " на этом ПК");
			}
			string text8 = DateTimeOffset.FromUnixTimeSeconds(obj._2001()).ToLocalTime().ToString("dd.MM.yyyy HH:mm");
			return (ok: true, msg: "Активировано (" + valueOrDefault + ") до " + text8);
		}
		catch (Exception ex)
		{
			return (ok: false, msg: "Сеть: " + ex.Message);
		}
	}

	[_2000(2)]
	public static void _00A0(Action P_0 = null)
	{
		Thread thread = new Thread((ThreadStart)delegate
		{
			_1680(P_0);
		});
		thread.IsBackground = true;
		thread.Name = "coh-hb";
		thread.Priority = ThreadPriority.BelowNormal;
		thread.Start();
	}

	[_2000(2)]
	private static void _1680(Action P_0)
	{
		int num = 0;
		Thread.Sleep(RandomNumberGenerator.GetInt32(20000, 45000));
		while (true)
		{
			try
			{
				if (!_2002())
				{
					Thread.Sleep(60000);
					continue;
				}
				switch (_2004())
				{
				case _2027._00A0._2000_204E:
				case _2027._00A0._2000_2051:
					num = 0;
					break;
				case _2027._00A0._2000_204F:
					num++;
					if (num >= 6)
					{
						_2001();
						try
						{
							P_0?.Invoke();
							return;
						}
						catch
						{
							return;
						}
					}
					break;
				case _2027._00A0._2000_2050:
					_2001();
					try
					{
						P_0?.Invoke();
						return;
					}
					catch
					{
						return;
					}
				}
			}
			catch
			{
				num++;
			}
			Thread.Sleep(RandomNumberGenerator.GetInt32(270000, 330000));
		}
	}

	private static _00A0 _2004()
	{
		(string, string)? tuple = _2000();
		if (!tuple.HasValue)
		{
			return _2027._00A0._2000_2050;
		}
		var (value, value2) = tuple.Value;
		try
		{
			using HttpClient httpClient = new HttpClient
			{
				Timeout = TimeSpan.FromSeconds(12.0)
			};
			httpClient.DefaultRequestHeaders.TryAddWithoutValidation("User-Agent", _2010._00A0(_2010._00A0._1680_205B));
			Dictionary<string, object> body = new Dictionary<string, object>
			{
				["hwid"] = _1680(),
				["app_id"] = _2024._1680(),
				["license_payload"] = value,
				["license_sig"] = value2
			};
			(bool, int, string) tuple3 = _00A0(httpClient, _00A0() + "/v1/heartbeat", body);
			if (tuple3.Item2 == 404)
			{
				return _2027._00A0._2000_2051;
			}
			int item = tuple3.Item2;
			if ((item == 401 || item == 403) ? true : false)
			{
				return _2027._00A0._2000_2050;
			}
			if (!tuple3.Item1)
			{
				return _2027._00A0._2000_204F;
			}
			using JsonDocument jsonDocument = JsonDocument.Parse(tuple3.Item3);
			if (jsonDocument.RootElement.TryGetProperty("ok", out var value3) && value3.GetBoolean())
			{
				return _2027._00A0._2000_204E;
			}
			return _2027._00A0._2000_2050;
		}
		catch
		{
			return _2027._00A0._2000_204F;
		}
	}

	[return: global::_00A0._1680(new byte[] { 0, 1 })]
	private static (bool ok, int status, string text) _00A0(HttpClient P_0, string P_1, [global::_00A0._1680(new byte[] { 1, 1, 2 })] Dictionary<string, object> body)
	{
		using StringContent content = new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json");
		using HttpResponseMessage httpResponseMessage = P_0.PostAsync(P_1, content).GetAwaiter().GetResult();
		string result = httpResponseMessage.Content.ReadAsStringAsync().GetAwaiter().GetResult();
		return (ok: httpResponseMessage.IsSuccessStatusCode, status: (int)httpResponseMessage.StatusCode, text: result);
	}
}
[CompilerGenerated]
internal sealed class _2028
{
	internal static readonly long _1680_203E/* Not supported: data(93 6D 08 E4 1F A7 52 CB) */;

	internal static readonly long _1680_2047/* Not supported: data(7A 14 C9 5B 2E 81 F0 46) */;
}
