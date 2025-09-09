using Godot;
using System;
using System.Collections.Generic; 

public partial class BentukDasarRidho : Node
{
	//public List<Vector2> GambarGarisLineDDA(int x0, int y0, int x1, int y1){
		//List<Vector2> res = new List<Vector2>();
		//
		//double dy = y1 - y0;
		//double dx = x1 - x0;
		//double m = dy / dx;    
		//double y = y0;
		//
		//if (dx == 0) {
			//int yStart = Math.Min(y0, y1);
			//int yEnd = Math.Max(y0, y1);
			//for (int p = yStart; p <= yEnd; p++)
				//res.Add(new Vector2(x0, p));
		//}
		//
		//for (int x = x0; x <= x1; x++)
		//{
			//res.Add(new Vector2(x, (float)Math.Round(y)));
			//y += m; 
		//}
		//return res;
		//
	//}
	
	public List<Vector2> GambarGarisLineDDA(int x0, int y0, int x1, int y1){
		List<Vector2> res = new List<Vector2>();

		int dx = x1 - x0;
		int dy = y1 - y0;

		int steps = Math.Max(Math.Abs(dx), Math.Abs(dy));
		double xInc = dx / (double)steps;
		double yInc = dy / (double)steps;

		double x = x0;
		double y = y0;

		for (int i = 0; i <= steps; i++) {
			res.Add(new Vector2((float)Math.Round(x), (float)Math.Round(y)));
			x += xInc;
			y += yInc;
		}

		return res;
	}
	
	public List<Vector2> GambarGarisBresenham(int x0, int y0, int x1, int y1) {
		List<Vector2> res = new List<Vector2>();

		int dx = x1 - x0;
		int dy = y1 - y0;
		int d = 2 * dy - dx;
		int incrE = 2 * dy;
		int incrNE = 2 * (dy - dx);
		
		int x = x0;
		int y = y0;
		
		res.Add(new Vector2(x, y));
		
		while(x < x1){
			if(d <= 0){
				d += incrE;
				x++;
			}else{
				d += incrNE;
				x++;
				y++;
			}
			res.Add(new Vector2(x, y));
		}
		return res;
	}
	
	
	
	
	
	
	//	BANGUN DATAR
	
	public List<Vector2> GambarPersegi(int x, int y, int sisi)
	{
		List<Vector2> res = new List<Vector2>();
		
		Vector2 sisi1 = new Vector2(x + sisi, y);
		Vector2 sisi2 = new Vector2(sisi1.X, sisi1.Y + sisi);
		Vector2 sisi3 = new Vector2(sisi2.X - sisi, sisi2.Y);
		Vector2 sisi4 = new Vector2(sisi3.X, sisi3.Y - sisi);

		res.AddRange(GambarGarisLineDDA(x, y, (int)sisi1.X, (int)sisi1.Y));
		res.AddRange(GambarGarisLineDDA((int)sisi1.X, (int)sisi1.Y, (int)sisi2.X, (int)sisi2.Y));
		res.AddRange(GambarGarisLineDDA((int)sisi3.X, (int)sisi3.Y, (int)sisi4.X, (int)sisi4.Y));
		res.AddRange(GambarGarisLineDDA((int)sisi3.X, (int)sisi3.Y, (int)sisi2.X, (int)sisi2.Y));

		return res;
	}
	
	public List<Vector2> GambarTrapesium(int x, int y, int alasBawah, int alasAtas, int tinggi)
	{
		List<Vector2> res = new List<Vector2>();

		int offset = (alasBawah - alasAtas) / 2;

		int x1 = x;
		int y1 = y;

		int x2 = x + alasBawah;
		int y2 = y;

		int x3 = x + offset + alasAtas;
		int y3 = y - tinggi;

		int x4 = x + offset;
		int y4 = y - tinggi;

		res.AddRange(GambarGarisLineDDA(x1, y1, x2, y2));
		res.AddRange(GambarGarisLineDDA(x2, y2, x3, y3));
		res.AddRange(GambarGarisLineDDA(x3, y3, x4, y4));
		res.AddRange(GambarGarisLineDDA(x4, y4, x1, y1));

		return res;
	}
	
	public List<Vector2> GambarTrapesiumSiku(int x, int y, int alasBawah, int alasAtas, int tinggi)
	{
		List<Vector2> res = new List<Vector2>();

		int x1 = x, y1 = y; 
		int x2 = x + alasBawah, y2 = y;

		int x3 = x, y3 = y - tinggi;

		int x4 = x + alasAtas, y4 = y - tinggi;

		// gambar sisi-sisi
		res.AddRange(GambarGarisLineDDA(x1, y1, x2, y2));
		res.AddRange(GambarGarisLineDDA(x2, y2, x4, y4));
		res.AddRange(GambarGarisLineDDA(x4, y4, x3, y3));
		res.AddRange(GambarGarisLineDDA(x3, y3, x1, y1));

		return res;
	}


	public List<Vector2> GambarSegitigaSamaSisi(int x, int y, int sisi)
	{
		List<Vector2> res = new List<Vector2>();
		int tinggi = (int)(Math.Sqrt(3) / 2 * sisi);

		//hadap bawah
		//int x1 = x, y1 = y;
		//int x2 = x + sisi, y2 = y;
		//int x3 = x + sisi/2, y3 = y + tinggi;
		
		//hadap atas
		int x1 = x, y1 = y;
		int x2 = x + sisi, y2 = y;
		int x3 = x + sisi / 2, y3 = y - tinggi;

		res.AddRange(GambarGarisLineDDA(x1, y1, x2, y2));
		res.AddRange(GambarGarisLineDDA(x2, y2, x3, y3));
		res.AddRange(GambarGarisLineDDA(x3, y3, x1, y1));

		return res;
	}
	
	public List<Vector2> GambarSegitigaSikuKiriBawah(int x, int y, int alas, int tinggi)
	{
		List<Vector2> res = new List<Vector2>();

		int x1 = x, y1 = y;
		int x2 = x + alas, y2 = y;
		int x3 = x, y3 = y - tinggi;

		res.AddRange(GambarGarisLineDDA(x1, y1, x2, y2));
		res.AddRange(GambarGarisLineDDA(x2, y2, x3, y3));
		res.AddRange(GambarGarisLineDDA(x3, y3, x1, y1));

		return res;
	}
	
	public List<Vector2> GambarJajarGenjang(int x, int y, int alas, int tinggi, int offset)
	{
		List<Vector2> res = new List<Vector2>();

		int x1 = x, y1 = y;
		int x2 = x + alas, y2 = y;
		int x3 = x + alas + offset, y3 = y - tinggi;
		int x4 = x + offset, y4 = y - tinggi;

		res.AddRange(GambarGarisLineDDA(x1, y1, x2, y2));
		res.AddRange(GambarGarisLineDDA(x2, y2, x3, y3));
		res.AddRange(GambarGarisLineDDA(x3, y3, x4, y4));
		res.AddRange(GambarGarisLineDDA(x4, y4, x1, y1));

		return res;
	}
	
	public List<Vector2> GambarSegiLima(int x, int y, int r)
	{
		List<Vector2> res = new List<Vector2>();
		List<Vector2> titik = new List<Vector2>();

		for (int i = 0; i < 5; i++)
		{
			double angle = Math.PI / 2 + i * 2 * Math.PI / 5; // mulai dari atas
			int px = x + (int)(r * Math.Cos(angle));
			int py = y - (int)(r * Math.Sin(angle));
			titik.Add(new Vector2(px, py));
		}

		for (int i = 0; i < 5; i++)
		{
			int j = (i + 1) % 5;
			res.AddRange(GambarGarisLineDDA((int)titik[i].X, (int)titik[i].Y, (int)titik[j].X, (int)titik[j].Y));
		}

		return res;
	}
	
	public List<Vector2> GambarSegiEnam(int x, int y, int r)
	{
		List<Vector2> res = new List<Vector2>();
		List<Vector2> titik = new List<Vector2>();

		for (int i = 0; i < 6; i++)
		{
			double angle = Math.PI / 2 + i * 2 * Math.PI / 6; // mulai dari atas
			int px = x + (int)(r * Math.Cos(angle));
			int py = y - (int)(r * Math.Sin(angle));
			titik.Add(new Vector2(px, py));
		}

		for (int i = 0; i < 6; i++)
		{
			int j = (i + 1) % 6;
			res.AddRange(GambarGarisLineDDA((int)titik[i].X, (int)titik[i].Y, (int)titik[j].X, (int)titik[j].Y));
		}

		return res;
	}





	
	public List<Vector2> GambarLingkaran(int centerX, int centerY, int radius)
	{
		List<Vector2> points = new List<Vector2>();

		int x = 0;
		int y = radius;
		int d = 1 - radius;

		while (x <= y)
		{
			points.Add(new Vector2(centerX + x, centerY + y));
			points.Add(new Vector2(centerX - x, centerY + y));
			points.Add(new Vector2(centerX + x, centerY - y));
			points.Add(new Vector2(centerX - x, centerY - y));
			points.Add(new Vector2(centerX + y, centerY + x));
			points.Add(new Vector2(centerX - y, centerY + x));
			points.Add(new Vector2(centerX + y, centerY - x));
			points.Add(new Vector2(centerX - y, centerY - x));

			if (d < 0)
			{
				d += 2 * x + 3;
			}
			else
			{
				d += 2 * (x - y) + 5;
				y--;
			}
			x++;
		}
		
		return points;
	}
	
	public List<Vector2> GambarElips(int xc, int yc, int rx, int ry)
	{
		List<Vector2> res = new List<Vector2>();

		int x = 0;
		int y = ry;

		// Keputusan awal region 1
		double rx2 = rx * rx;
		double ry2 = ry * ry;
		double dx = 2 * ry2 * x;
		double dy = 2 * rx2 * y;

		double p1 = ry2 - (rx2 * ry) + (0.25 * rx2);

		// Region 1
		while (dx < dy)
		{
			// gambar 4 titik simetri
			res.Add(new Vector2(xc + x, yc + y));
			res.Add(new Vector2(xc - x, yc + y));
			res.Add(new Vector2(xc + x, yc - y));
			res.Add(new Vector2(xc - x, yc - y));

			if (p1 < 0)
			{
				x++;
				dx += 2 * ry2;
				p1 += dx + ry2;
			}
			else
			{
				x++;
				y--;
				dx += 2 * ry2;
				dy -= 2 * rx2;
				p1 += dx - dy + ry2;
			}
		}

		// Keputusan awal region 2
		double p2 = (ry2) * ((x + 0.5) * (x + 0.5)) + (rx2) * ((y - 1) * (y - 1)) - (rx2 * ry2);

		// Region 2
		while (y >= 0)
		{
			// gambar 4 titik simetri
			res.Add(new Vector2(xc + x, yc + y));
			res.Add(new Vector2(xc - x, yc + y));
			res.Add(new Vector2(xc + x, yc - y));
			res.Add(new Vector2(xc - x, yc - y));

			if (p2 > 0)
			{
				y--;
				dy -= 2 * rx2;
				p2 += rx2 - dy;
			}
			else
			{
				y--;
				x++;
				dx += 2 * ry2;
				dy -= 2 * rx2;
				p2 += dx - dy + rx2;
			}
		}

		return res;
	}

	
	
	
	
	
	
	
	
	


	
	//	ATRIBUT GARIS
	
	public List<Vector2> GambarGarisDashDDA(int x0, int y0, int x1, int y1, int dashLength = 5, int gapLength = 5)
	{
		// Ambil titik-titik dari fungsi DDA yang sudah ada
		List<Vector2> fullLine = GambarGarisLineDDA(x0, y0, x1, y1);
		List<Vector2> dashedLine = new List<Vector2>();

		int counter = 0;
		bool draw = true;

		foreach (var point in fullLine)
		{
			if (draw)
			{
				dashedLine.Add(point);
			}

			counter++;
			if (draw && counter >= dashLength)
			{
				draw = false;
				counter = 0;
			}
			else if (!draw && counter >= gapLength)
			{
				draw = true;
				counter = 0;
			}
		}
		return dashedLine;
	}
}
