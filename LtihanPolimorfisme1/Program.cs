
ImageProcessor imageProcessor = new ImageProcessor();

imageProcessor.Resize(-20);
imageProcessor.Resize(80);
imageProcessor.Resize(150);
imageProcessor.Resize(100);
imageProcessor.Resize(30,40);

class ImageProcessor
{

    public void Resize(int persentase)
    {
        if (persentase <= 0)
        {
            Console.WriteLine("ERROR! Persentase tidak boleh nol(0) atau negetif");
        }
        else if (persentase < 100)
        {
            Console.WriteLine($"Mengecilkan gambar menjadi {persentase}%");
        }
        else if (persentase > 100)
        {
            Console.WriteLine($"Memperbesar gambar menjadi {persentase}%"); 
        }
        else
        {
            Console.WriteLine("Ukuran tetap(100%). Tidak ada perubahan");
        }
    }
    public void Resize(int lebar, int tinggi)
    {
        Console.WriteLine($"Megubah ukuran gambar menjadi {lebar}PX X {tinggi}PX ");
    }
    public void Resize(string ukuran_kertas)
    {
        Console.WriteLine($"Berhasil menyesuaikan ke format kertas {ukuran_kertas}");
    }

}

