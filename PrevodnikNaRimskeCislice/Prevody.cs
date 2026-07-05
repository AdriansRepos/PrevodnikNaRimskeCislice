using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrevodnikNaRimskeCislice
{
    class Prevody
    {
        public static string NaRimske(int n)
        {
            if (n <= 0)
                return "";

            var symboly = new (string symbol, int hodnota)[]
            {
                ("M",1000), ("CM",900), ("D",500), ("CD",400),
                ("C",100), ("XC",90), ("L",50), ("XL",40),
                ("X",10), ("IX",9), ("V",5), ("IV",4), ("I",1)
            };

            var (symbol, hodnota) = symboly.First(pair => pair.hodnota <= n);
            return symbol + NaRimske(n - hodnota);
        }

        public static int ZRimske(string s)
        {
            if (string.IsNullOrEmpty(s))
                return 0;

            var symboly = new (string symbol, int hodnota)[]
            {
                ("CM",900), ("CD",400), ("XC",90), ("XL",40),
                ("IX",9), ("IV",4),
                ("M",1000), ("D",500), ("C",100), ("L",50),
                ("X",10), ("V",5), ("I",1)
            };

            var (symbol, hodnota) = symboly.First(pair => s.StartsWith(pair.symbol));
            return hodnota + ZRimske(s[symbol.Length..]);
        }
    }
}