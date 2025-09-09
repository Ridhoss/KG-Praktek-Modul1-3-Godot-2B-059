namespace Godot;

using Godot;
using System;
using System.Collections.Generic;

public partial class Karya1 : Node2D
{
	private BentukDasar _bentukDasar = new BentukDasar();
	private Transformasi _transformasi = new Transformasi();
	
	private BentukDasarRidho bentuk = new BentukDasarRidho();
	private List<Vector2> garis = new List<Vector2>();

	public override void _Ready()
	{
		ScreenUtils.Initialize(GetViewport());
		
		garis.AddRange(bentuk.GambarGarisLineDDA(120, 220, 260, 120));
		garis.AddRange(bentuk.GambarGarisBresenham(120, 120, 260, 220));
		garis.AddRange(DrawParabolaQuadrant1());
		garis.AddRange(DrawExponentialQuadrant1());
		
		Vector2 titikPersegi = ScreenUtils.ToCartesian(-200, -200);
		garis.AddRange(bentuk.GambarPersegi((int)titikPersegi.X, (int)titikPersegi.Y, 100));
		
		Vector2 titikTrapes = ScreenUtils.ToCartesian(200, 200);
		garis.AddRange(bentuk.GambarTrapesium((int)titikTrapes.X, (int)titikTrapes.Y, 100, 50, 50));
		
		Vector2 titikTrapesSiku = ScreenUtils.ToCartesian(200, 200);
		garis.AddRange(bentuk.GambarTrapesiumSiku((int)titikTrapesSiku.X, (int)titikTrapesSiku.Y, 100, 50, 50));
		
		Vector2 titikSegitigaSisi = ScreenUtils.ToCartesian(500, 200);
		garis.AddRange(bentuk.GambarSegitigaSamaSisi((int)titikSegitigaSisi.X, (int)titikSegitigaSisi.Y, 50));
		
		Vector2 titikSegitigaSiku = ScreenUtils.ToCartesian(300, -200);
		garis.AddRange(bentuk.GambarSegitigaSikuKiriBawah((int)titikSegitigaSiku.X, (int)titikSegitigaSiku.Y, 100, 50));
		
		QueueRedraw();
	}

	public override void _Draw()
	{
		List<Vector2> res = new List<Vector2>();
		
		MarginPixel();
		DrawRect(new Rect2(250, 250, 1, 1), Colors.Blue);
		DrawAxis();
		
		foreach (var point in garis)
		{
			DrawRect(new Rect2(point, new Vector2(1, 1)), Colors.Blue);
		}
		
	}
	
	
	
	private void DrawAxis()
	{
		Vector2 center = new Vector2(ScreenUtils.ScreenWidth / 2f, ScreenUtils.ScreenHeight / 2f);

		DrawLine(new Vector2(0, center.Y), new Vector2(ScreenUtils.ScreenWidth, center.Y), Colors.Black, 2);
		DrawLine(new Vector2(center.X, 0), new Vector2(center.X, ScreenUtils.ScreenHeight), Colors.Black, 2);
	}
	
	private List<Vector2> DrawParabolaQuadrant1()
	{
		List<Vector2> res = new List<Vector2>();
		for (int x = 0; x <= 100; x++)
		{
			float y = x * x;
			res.Add(ScreenUtils.ToCartesian(x, y));
		}
		return res;
	}
	
	private List<Vector2> DrawExponentialQuadrant1()
	{
		List<Vector2> res = new List<Vector2>();
		for (int x = 0; x <= 50; x++)
		{
			float y = (float)Math.Exp(x * 0.1); 
			res.Add(ScreenUtils.ToCartesian(x * 10, y));
		}
		return res;
	}






	private void MyPersegi(){
		var persegi1 = _bentukDasar.Persegi(100, 100, 50); // Gambar persegi di posisi (100, 100) dengan ukuran 50
		GraphicsUtils.PutPixelAll(this, persegi1, GraphicsUtils.DrawStyle.DotStripDot, ColorUtils.ColorStorage(4), 3, 2);

		var persegipanjang1 = _bentukDasar.PersegiPanjang(200, 150, 80, 40); // Gambar persegi panjang
		GraphicsUtils.PutPixelAll(this, persegipanjang1, GraphicsUtils.DrawStyle.StripStrip, ColorUtils.ColorStorage(3), 3, 2);
	}

	private void MarginPixel(){
		var margin = _bentukDasar.Margin();
		GraphicsUtils.PutPixelAll(this, margin, GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(6));
	}

	public override void _ExitTree()
	{
		NodeUtils.DisposeAndNull(_bentukDasar, "_bentukDasar");
		NodeUtils.DisposeAndNull(_transformasi, "_transformasi");
		base._ExitTree();
	}
	
}	
