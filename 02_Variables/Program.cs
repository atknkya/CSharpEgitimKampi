using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _02_Variables
{ 
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            #region Double Değişkenler

            //double number;


            //number = 4.85;
            //Console.WriteLine(number);

            //Console.Read();
            //Console.OutputEncoding = System.Text.Encoding.UTF8;

            //double applePrice, orangePrice, strawberryPrice, patatoPrice, domatoPrice;

            //applePrice= 14.85;
            //orangePrice = 20.95;
            //strawberryPrice = 45;
            //patatoPrice = 9.74;
            //domatoPrice = 6.88;

            //Console.WriteLine("***** Fiyat Listesi *****");
            //Console.WriteLine();

            //Console.WriteLine("Elma Birim Fiyatı: " + applePrice + " ₺");
            //Console.WriteLine("Portakal Birim Fiyatı: "+orangePrice+ " ₺");
            //Console.WriteLine("Çilek Birim Fiyatı: "+strawberryPrice + " ₺");
            //Console.WriteLine("Patates Birim Fiyatı: " + patatoPrice + " ₺");
            //Console.WriteLine("Domates Birim Fiyatı: " + domatoPrice + " ₺");

            //double appleGram, orangeGram, strawberryGram, patatoGram, domatoGram;

            //appleGram = 1.245;
            //orangeGram = 2.650;
            //strawberryGram = 0.750;
            //patatoGram = 4.859;
            //domatoGram = 3.745;

            //Console.WriteLine();

            //double appleTotalPrice = appleGram * applePrice, orangeTotalPrice= orangeGram * orangePrice, strawberryTotalPrice= strawberryGram * strawberryPrice,
            //    patatoTotalPrice=patatoGram*patatoPrice, domatoTotalPrice=domatoPrice*domatoGram ;



            //Console.WriteLine("Alınan Ürün: Elma" + " - Gramaj: " + appleGram + " - Toplam Tutar: " + appleTotalPrice + " ₺");
            //Console.WriteLine("Alınan Ürün: Portakal" + " - Gramaj: " + orangeGram + " - Toplam Tutar: " + orangeTotalPrice + " ₺");
            //Console.WriteLine("Alınan Ürün: Çilek" + " - Gramaj: " + strawberryGram + " - Toplam Tutar: " + strawberryTotalPrice + " ₺");
            //Console.WriteLine("Alınan Ürün: Patates" + " - Gramaj: " + patatoGram + " - Toplam Tutar: " + patatoTotalPrice + " ₺");
            //Console.WriteLine("Alınan Ürün: Domates" + " - Gramaj: " + domatoGram + " - Toplam Tutar: " + domatoTotalPrice + " ₺");

            //Console.WriteLine();
            //Console.WriteLine();
            //double shoppingTotalPrice = appleTotalPrice + orangeTotalPrice + strawberryTotalPrice + patatoTotalPrice + domatoTotalPrice;
            //Console.WriteLine("Alışveriş Toplam Tutarı: " + shoppingTotalPrice + " ₺");




            #endregion

            #region Char Değişkenler

            //char symbol;

            //symbol = 'a';

            //Console.WriteLine(symbol);







            #endregion

            #region Klavyeden Veri Girişleri 

            //Console.WriteLine("**** CSharp Hava Yolları Bilgisi ****");
            //Console.WriteLine();

            //String passengerName, passengerSurname, passengerDistrict, passengerCity, passengerAge, passengerIdentity;

            //Console.Write("Yolcu Adı: ");
            //passengerName = Console.ReadLine();

            //Console.Write("Yolcu Soyadı: ");
            //passengerSurname = Console.ReadLine();

            //Console.Write("İlçe Bilgisi: ");
            //passengerDistrict = Console.ReadLine();

            //Console.Write("Şehir Bilgisi: ");
            //passengerCity = Console.ReadLine();

            //Console.Write("Yolcu Yaş: ");
            //passengerAge = Console.ReadLine();

            //Console.Write("Yolcu TC Kimlik No: ");
            //passengerIdentity = Console.ReadLine();

            //Console.WriteLine();

            //Console.WriteLine("-----------------------");

            //Console.WriteLine("Yolcu TC Kimlik No: " + passengerIdentity + " - Yolcu Ad Soyad: " + passengerName + " " + passengerSurname + " " + passengerDistrict+ " / " +
            //   passengerCity + " " + passengerAge );










            #endregion

            #region Klavyeden Tam Sayı Girişleri String Değişkenler

            //int shoePrice, computerPrice, chairPrice, tvPrice;

            //shoePrice = 1000;
            //computerPrice = 15000;
            //chairPrice = 2500;
            //tvPrice = 25000;

            //int shoeCount, computerCount, chairCount, tvCount;

            //Console.Write("Lütfen aldığınız ayakkabı fiyatını giriniz: ");
            //shoeCount = int.Parse( Console.ReadLine());

            //Console.Write("Lütfen aldığınız bilgisayar sayısını giriniz: ");
            //computerCount = int.Parse( Console.ReadLine());

            //Console.Write("Lütfen aldığınız sandalye sayısını giriniz: ");
            //chairCount = int.Parse( Console.ReadLine());

            //Console.Write("Lütfen aldığınız tv sayısını giriniz: ");
            //tvCount = int.Parse(Console.ReadLine());

            //int totalPrice;

            //totalPrice = shoePrice * shoeCount + computerPrice*computerCount + chairPrice*chairCount + tvPrice*tvCount ;

            //Console.WriteLine("Toplam Ödemeniz Gereken Tutar: " + totalPrice + " ₺");





            #endregion

            #region Klavyeden Ondalıklı Sayı İşlemleri

            //double exam1, exam2, exam3;

            //Console.Write("Lütfen 1.Sınav Notunu Giriniz: ");
            //exam1=double.Parse(Console.ReadLine());

            //Console.Write("Lütfen 2.Sınav Notunu Giriniz: ");
            //exam2 = double.Parse(Console.ReadLine());

            //Console.Write("Lütfen 3.Sınav Notunu Giriniz: ");
            //exam3 = double.Parse(Console.ReadLine());

            //double examAverage;

            //examAverage = (exam1 + exam2 + exam3) / 3;

            //Console.WriteLine();

            //Console.WriteLine("Sınav Not Ortalamanız: " + examAverage);



            #endregion

            #region Klavyeden Karakter Girişleri

            //char gender;

            //Console.Write("Lütfen cinsiyet seçiniz: ");
            //gender=char.Parse(Console.ReadLine());

            //Console.WriteLine("Seçtiğiniz cinsiyet: " + gender);





            #endregion


            Console.ReadLine();
        }
    }
}
