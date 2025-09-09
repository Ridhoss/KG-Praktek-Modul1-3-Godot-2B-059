namespace Godot;

using Godot;
using System;
using System.Collections.Generic;
using System.Numerics; // Import System.Numerics for Matrix4x4

public partial class Karya2 : Node2D
{
	private BentukDasar _bentukDasar = new BentukDasar();
	
	private BentukDasarRidho bentuk = new BentukDasarRidho();
	private List<Vector2> garis = new List<Vector2>();
	
	public override void _Ready()
	{
		ScreenUtils.Initialize(GetViewport());
		
		Vector2 titikJajargenjang = ScreenUtils.ToCartesian(200, 200);
		garis.AddRange(bentuk.GambarJajarGenjang((int)titikJajargenjang.X, (int)titikJajargenjang.Y, 100, 50, 20));
		
		Vector2 titikSegilima = ScreenUtils.ToCartesian(200, -200);
		garis.AddRange(bentuk.GambarSegiLima((int)titikSegilima.X, (int)titikSegilima.Y, 100));
		
		Vector2 titikSegienam = ScreenUtils.ToCartesian(-200, 200);
		garis.AddRange(bentuk.GambarSegiEnam((int)titikSegienam.X, (int)titikSegienam.Y, 100));
		
		Vector2 titikSegitigaSiku = ScreenUtils.ToCartesian(300, -200);
		var segitiga = bentuk.GambarSegitigaSikuKiriBawah((int)titikSegitigaSiku.X, (int)titikSegitigaSiku.Y, 100, 50);
		var segitigaRotated = RotasiBentuk(segitiga, (int)titikSegitigaSiku.X, (int)titikSegitigaSiku.Y, 45);
		garis.AddRange(segitigaRotated);
		
		Vector2 elips = ScreenUtils.ToCartesian(-200, -200);
		garis.AddRange(bentuk.GambarElips((int)elips.X, (int)elips.Y, 50, 100));
		
		Vector2 lingkaran = ScreenUtils.ToCartesian(-400, -200);
		garis.AddRange(bentuk.GambarLingkaran((int)lingkaran.X, (int)lingkaran.Y, 50));

		
		QueueRedraw();
	}

	public override void _Draw()
	{
		DrawAxis();
		
		int counter = 0;
		foreach (var point in garis)
		{
			//DrawRect(new Rect2(point, new Vector2(1, 1)), Colors.Yellow);
			
			// Dashed
			//if ((counter / 5) % 2 == 0)
			//{
				//DrawRect(new Rect2(point, new Vector2(1, 1)), Colors.Yellow);
			//}

			// Dotted
			if (counter % 2 == 0)
			{
				DrawRect(new Rect2(point, new Vector2(1, 1)), Colors.Yellow);
			}
			
			counter++;
		}
	}
	
	private void DrawAxis()
	{
		Vector2 center = new Vector2(ScreenUtils.ScreenWidth / 2f, ScreenUtils.ScreenHeight / 2f);

		DrawLine(new Vector2(0, center.Y), new Vector2(ScreenUtils.ScreenWidth, center.Y), Colors.Black, 2);
		DrawLine(new Vector2(center.X, 0), new Vector2(center.X, ScreenUtils.ScreenHeight), Colors.Black, 2);
	}
	
	public List<Vector2> RotasiBentuk(List<Vector2> bentuk, int cx, int cy, double angleDeg)
	{
		List<Vector2> hasil = new List<Vector2>();
		foreach (var p in bentuk)
		{
			hasil.Add(RotasiTitik((int)p.X, (int)p.Y, cx, cy, angleDeg));
		}
		return hasil;
	}
	
	public Vector2 RotasiTitik(int x, int y, int cx, int cy, double angleDeg)
	{
		double angleRad = angleDeg * Math.PI / 180.0;

		int dx = x - cx;
		int dy = y - cy;

		double xr = dx * Math.Cos(angleRad) - dy * Math.Sin(angleRad);
		double yr = dx * Math.Sin(angleRad) + dy * Math.Cos(angleRad);

		return new Vector2((float)(xr + cx), (float)(yr + cy));
	}


	private void MarginPixel(){
		var margin = _bentukDasar.Margin();
		GraphicsUtils.PutPixelAll(this, margin, color: ColorUtils.ColorStorage(0));
	}

	public override void _ExitTree()
	{
		NodeUtils.DisposeAndNull(_bentukDasar, "_bentukDasar");
		base._ExitTree();
	}	
}	
