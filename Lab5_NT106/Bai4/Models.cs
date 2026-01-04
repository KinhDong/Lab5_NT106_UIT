using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab5_NT106.Bai4
{
    public class Film
    {
        public string Name { get; set; } // Tên phim
        public string PosterPath { get; set; } // Đường dẫn ảnh bìa
        public double standardPrice { get; set; } // Giá chuẩn
        public List<int> rooms { get; set; } // Danh sách các phòng chiếu
        public string[] ticketClasses { get; set; }
        public List<List<List<string>>> seats { get; set; } // Chỗ chưa có người mua
        public int numOfTickets { get; set; } // Số vé ban đầu
        public int numOfSoldTickets { get; set; } // Số vé đã bán
        public int numOfTicketsLeft { get; set; } // Sô vé còn lại
        public double revenue { get; set; } // Doanh thu

        public Film() { }

        public Film(string _Name, string _PosterPath, string _Price, string _rooms,
            string _numOfTickets)
        {
            Name = _Name;

            standardPrice = double.Parse(_Price);

            rooms = new List<int>();
            string room = "";
            foreach (char r in _rooms)
            {
                if (r == ' ')
                {
                    rooms.Add(int.Parse(room));
                    room = "";
                }

                else room += r;
            }
            rooms.Add(int.Parse(room));

            ticketClasses = new[] { "Vé vớt", "Vé thường", "Vé Vip" };

            seats = new List<List<List<string>>>();
            for (int i1 = 0; i1 < rooms.Count; i1++)
            {
                seats.Add(new List<List<string>>());
                seats[i1].Add(new List<string> { "A1", "A5", "C1", "C5" });
                seats[i1].Add(new List<string> { "A2", "A3", "A4", "C2", "C3", "C4" });
                seats[i1].Add(new List<string> { "B2", "B3", "B4" });
            }

            numOfTickets = int.Parse(_numOfTickets);

            numOfSoldTickets = 0;
            numOfTicketsLeft = numOfTickets;
            revenue = 0;
        }
    }

    public class BookedInfos
    {
        public int filmIndex { get; set; }
        public int roomIndex { get; set; }
        public List<string> bookedSeats { get; set; }

        public BookedInfos()
        {
            bookedSeats = new List<string>();
        }
    }

}
