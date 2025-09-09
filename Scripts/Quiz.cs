namespace Godot;

using Godot;
using System;
using System.Collections.Generic;
using System.Numerics;

public partial class Quiz : Node2D
{
	private BentukDasar _bentukDasar = new BentukDasar();

	private BentukDasarRidho bentuk = new BentukDasarRidho();
	private List<Vector2> garis = new List<Vector2>();
	
	public override void _Ready()
	{
		ScreenUtils.Initialize(GetViewport());
		Permen();
		Ayam();
		
		QueueRedraw();
	}
	
	public void Ayam()
	{
		var jjg1 = bentuk.GambarJajarGenjang(830, 228, 50, 20, 30);
		var jjgroteted1 = RotasiBentuk(jjg1, 830, 228, -30);
		garis.AddRange(jjgroteted1);
		
		var persegi1 = bentuk.GambarPersegi(874, 204, 50);
		var persegiRotate1 = RotasiBentuk(persegi1, 874, 204, 60);
		garis.AddRange(persegiRotate1);
		
		var segitiga1 = bentuk.GambarSegitigaSamaSisi(802, 273, 50);
		var segitigaRotated1 = RotasiBentuk(segitiga1, 802, 273, 0);
		garis.AddRange(segitigaRotated1);
		
		garis.AddRange(bentuk.GambarSegiEnam(900, 300, 50));
		
		var tpr1 = bentuk.GambarTrapesium(946, 274, 60, 88, 50);
		var tprrotate1 = RotasiBentuk(tpr1, 946, 274, -44);
		garis.AddRange(tprrotate1);
		
		garis.AddRange(bentuk.GambarPersegi(945, 275, 50));
		
		var jjg2 = bentuk.GambarJajarGenjang(998, 275, 50, 50, 30);
		var jjgroteted2 = RotasiBentuk(jjg2, 998, 275, 90);
		garis.AddRange(jjgroteted2);
		
		var jjg3 = bentuk.GambarJajarGenjang(903, 352, 50, 25, 44);
		var jjgroteted3 = RotasiBentuk(jjg3, 903, 352, 0);
		garis.AddRange(jjgroteted3);
		
		var jjg4 = bentuk.GambarJajarGenjang(856, 379, 50, 25, 44);
		var jjgroteted4 = RotasiBentuk(jjg4, 856, 379, 0);
		garis.AddRange(jjgroteted4);
	}
	
	public void Permen()
	{
		var segitiga4 = bentuk.GambarSegitigaSamaSisi(162, 238, 50);
		var segitigaRotated4 = RotasiBentuk(segitiga4, 162, 238, 10);
		garis.AddRange(segitigaRotated4);
		
		var jjg1 = bentuk.GambarJajarGenjang(215, 300, 50, 45, 24);
		var jjgroteted1 = RotasiBentuk(jjg1, 215, 300, -30);
		garis.AddRange(jjgroteted1);
		
		var segitiga2 = bentuk.GambarSegitigaSamaSisi(215, 300, 50);
		var segitigaRotated2 = RotasiBentuk(segitiga2, 215, 300, 30);
		garis.AddRange(segitigaRotated2);
		
		var segitiga3 = bentuk.GambarSegitigaSamaSisi(300, 250, 50);
		var segitigaRotated3 = RotasiBentuk(segitiga3, 300, 250, 210);
		garis.AddRange(segitigaRotated3);
		
		garis.AddRange(bentuk.GambarSegiEnam(300, 300, 50));
		
		var segitiga1 = bentuk.GambarSegitigaSamaSisi(346, 327, 50);
		var segitigaRotated1 = RotasiBentuk(segitiga1, 346, 327, 63);
		garis.AddRange(segitigaRotated1);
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
	
	public override void _Draw()
	{
		int counter1 = 0;
		foreach (var point in garis)
		{
			DrawRect(new Rect2(point, new Vector2(1, 1)), Colors.Yellow);
			counter1++;
		}
	}
}
