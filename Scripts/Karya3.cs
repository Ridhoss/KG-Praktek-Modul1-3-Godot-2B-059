namespace Godot;

using Godot;
using System;
using System.Collections.Generic;
using System.Numerics; // Import System.Numerics for Matrix4x4

public partial class Karya3 : Node2D
{
	private BentukDasar _bentukDasar = new BentukDasar();

	private BentukDasarRidho bentuk = new BentukDasarRidho();
	private List<Vector2> garis1 = new List<Vector2>();
	private List<Vector2> garis2 = new List<Vector2>();
	private List<Vector2> garis3 = new List<Vector2>();
	private List<Vector2> garis4 = new List<Vector2>();
	
	public override void _Ready()
	{
		ScreenUtils.Initialize(GetViewport()); // Initialize ScreenUtils
		
		Vector2 titikJajargenjang1 = ScreenUtils.ToCartesian(200, 200);
		garis1.AddRange(bentuk.GambarJajarGenjang((int)titikJajargenjang1.X, (int)titikJajargenjang1.Y, 100, 50, 20));
		
		Vector2 titikSeg1 = ScreenUtils.ToCartesian(100, 100);
		garis1.AddRange(bentuk.GambarSegitigaSamaSisi((int)titikSeg1.X, (int)titikSeg1.Y, 50));
		
		Vector2 titiktrps1 = ScreenUtils.ToCartesian(400, 200);
		garis1.AddRange(bentuk.GambarTrapesiumSiku((int)titiktrps1.X, (int)titiktrps1.Y, 100, 50, 40));
		
		Vector2 titikJajargenjang2 = ScreenUtils.ToCartesian(-200, 200);
		garis2.AddRange(bentuk.GambarJajarGenjang((int)titikJajargenjang2.X, (int)titikJajargenjang2.Y, 100, 50, 20));
		
		Vector2 titikSeg2 = ScreenUtils.ToCartesian(-100, 100);
		garis2.AddRange(bentuk.GambarSegitigaSamaSisi((int)titikSeg2.X, (int)titikSeg2.Y, 50));
		
		Vector2 titiktrps2 = ScreenUtils.ToCartesian(-400, 200);
		garis2.AddRange(bentuk.GambarTrapesiumSiku((int)titiktrps2.X, (int)titiktrps2.Y, 100, 50, 40));
		
		Vector2 titikJajargenjang3 = ScreenUtils.ToCartesian(200, -200);
		garis3.AddRange(bentuk.GambarJajarGenjang((int)titikJajargenjang3.X, (int)titikJajargenjang3.Y, 100, 50, 20));
		
		Vector2 titikSeg3 = ScreenUtils.ToCartesian(100, -100);
		garis3.AddRange(bentuk.GambarSegitigaSamaSisi((int)titikSeg3.X, (int)titikSeg3.Y, 50));
		
		Vector2 titiktrps3 = ScreenUtils.ToCartesian(400, -200);
		garis3.AddRange(bentuk.GambarTrapesiumSiku((int)titiktrps3.X, (int)titiktrps3.Y, 100, 50, 40));
		
		Vector2 titikJajargenjang4 = ScreenUtils.ToCartesian(-200, -200);
		garis4.AddRange(bentuk.GambarJajarGenjang((int)titikJajargenjang4.X, (int)titikJajargenjang4.Y, 100, 50, 20));
		
		Vector2 titikSeg4 = ScreenUtils.ToCartesian(-100, -100);
		garis4.AddRange(bentuk.GambarSegitigaSamaSisi((int)titikSeg4.X, (int)titikSeg4.Y, 50));
		
		Vector2 titiktrps4 = ScreenUtils.ToCartesian(-400, -200);
		garis4.AddRange(bentuk.GambarTrapesiumSiku((int)titiktrps4.X, (int)titiktrps4.Y, 100, 50, 40));
		
		Vector2 lingkaran = ScreenUtils.ToCartesian(-400, -200);
		garis3.AddRange(bentuk.GambarLingkaran((int)lingkaran.X, (int)lingkaran.Y, 50));
		
		QueueRedraw();
	}

	public override void _Process(double delta)
	{
		QueueRedraw();
	}

	public override void _Draw()
	{
		DrawAxis();
		
		int counter1 = 0;
		foreach (var point in garis1)
		{
			//DrawRect(new Rect2(point, new Vector2(1, 1)), Colors.Yellow);
			
			// Dashed
			//if ((counter / 5) % 2 == 0)
			//{
				//DrawRect(new Rect2(point, new Vector2(1, 1)), Colors.Yellow);
			//}

			// Dotted
			if (counter1 % 2 == 0)
			{
				DrawRect(new Rect2(point, new Vector2(1, 1)), Colors.Yellow);
			}
			
			counter1++;
		}
		
		int counter2 = 0;
		foreach (var point in garis2)
		{
			//DrawRect(new Rect2(point, new Vector2(1, 1)), Colors.Yellow);
			if ((counter2 / 5) % 2 == 0)
			{
				DrawRect(new Rect2(point, new Vector2(1, 1)), Colors.Yellow);
			}
			
			counter2++;
		}
		
		int counter3 = 0;
		foreach (var point in garis3)
		{
			DrawRect(new Rect2(point, new Vector2(1, 1)), Colors.Yellow);
			counter3++;
		}
		
		int counter4 = 0;
		foreach (var point in garis4)
		{
			//DrawRect(new Rect2(point, new Vector2(1, 1)), Colors.Yellow);
			if ((counter4 / 5) % 2 == 0)
			{
				DrawRect(new Rect2(point, new Vector2(1, 1)), Colors.Yellow);
			}
			
			counter4++;
		}
	}
	
	private void DrawAxis()
	{
		Vector2 center = new Vector2(ScreenUtils.ScreenWidth / 2f, ScreenUtils.ScreenHeight / 2f);

		DrawLine(new Vector2(0, center.Y), new Vector2(ScreenUtils.ScreenWidth, center.Y), Colors.Blue, 2);
		DrawLine(new Vector2(center.X, 0), new Vector2(center.X, ScreenUtils.ScreenHeight), Colors.Blue, 2);
	}

	public override void _ExitTree()
	{
		NodeUtils.DisposeAndNull(_bentukDasar, "_bentukDasar");
		base._ExitTree();
	}	
}	
