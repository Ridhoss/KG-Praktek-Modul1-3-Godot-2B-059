namespace Godot;

using Godot;
using System;
using System.Collections.Generic;

public partial class Karya1 : Node2D
{
	private BentukDasar _bentukDasar = new BentukDasar();
	private Transformasi _transformasi = new Transformasi();

	public override void _Ready()
	{
		ScreenUtils.Initialize(GetViewport()); // Initialize ScreenUtils
		QueueRedraw();
	}

	public override void _Draw()
	{
		List<Vector2> res = new List<Vector2>();
		
		MarginPixel();
		MyPersegi();
		DrawRect(new Rect2(250, 250, 1, 1), Colors.Blue);
		GambarGaris(120, 120, 220, 120);
		GambarGaris(220, 120, 220, 220);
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
	
	private void GambarGaris(int x0, int y0, int x1, int y1){
		float dx = x1 - x0;
		float dy = y1 - y0;
		
		 if (dx == 0)
		{
			int yStart = Math.Min(y0, y1);
			int yEnd   = Math.Max(y0, y1);

			for (int p = yStart; p <= yEnd; p++)
			{
				//DrawCircle(new Vector2(x0, p), 1, Colors.Blue);
				DrawRect(new Rect2(x0, p, 1, 1), Colors.Blue);
			}
			return;
		}

		float m = dy/dx;
		float y = y0;

		for (int x = x0; x <= x1; x++)
		{
			//DrawCircle(new Vector2(x, (int)MathF.Round(y)), 1, Colors.Blue); 
			DrawRect(new Rect2(x, (int)MathF.Round(y), 1, 1), Colors.Blue);
			y += m;
		}
	}

	public override void _ExitTree()
	{
		NodeUtils.DisposeAndNull(_bentukDasar, "_bentukDasar");
		NodeUtils.DisposeAndNull(_transformasi, "_transformasi");
		base._ExitTree();
	}
	
}	
