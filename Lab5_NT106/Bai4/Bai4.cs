using System.Net;
using System.Net.Mail;
using System.Net.Mime;
using System.Text;

namespace Lab5_NT106.Bai4
{
    public partial class Bai4 : Form
    {
        List<Film> filmList;
        Dictionary<string, Button> ChooseSeats;
        BookedInfos bookedInfos;
        public Bai4()
        {
            InitializeComponent();

            filmList = new List<Film>();
            CreateFilmList();

            for (int i = 0; i < filmList.Count; i++)
            {
                cb_FilmName.Items.Add(filmList[i].Name);
            }

            ChooseSeats = new();
            CreateChooseSeats();

            bookedInfos = new BookedInfos();
        }

        void CreateFilmList()
        {
            var f1 = new Film
            {
                Name = "Mưa đỏ",
                PosterPath = "https://bazaarvietnam.vn/wp-content/uploads/2025/08/phim-dien-anh-mua-do-tung-poster-va-trailer-he-lo-4.jpg",
                standardPrice = 120000,
                rooms = new List<int> { 1, 2 },
                numOfTickets = 100
            };
            f1.seats = BuildSeats(f1.rooms);
            f1.ticketClasses = new[] { "Vé vớt", "Vé thường", "Vé Vip" };
            filmList.Add(f1);

            var f2 = new Film
            {
                Name = "Đào, phở và Piano",
                PosterPath = "https://tse2.mm.bing.net/th/id/OIP.K45bhNukwXm6OHesw4pIMgHaE8?rs=1&pid=ImgDetMain&o=7&rm=3",
                standardPrice = 80000,
                rooms = new List<int> { 3 },
                numOfTickets = 80
            };
            f2.seats = BuildSeats(f2.rooms);
            f2.ticketClasses = new[] { "Vé vớt", "Vé thường", "Vé Vip" };
            filmList.Add(f2);

            var f3 = new Film
            {
                Name = "Tử chiến trên không",
                PosterPath = "https://tse4.mm.bing.net/th/id/OIP.bfbpcrqjaSiGP7jEMNhvmAHaJQ?rs=1&pid=ImgDetMain&o=7&rm=3",
                standardPrice = 90000,
                rooms = new List<int> { 4, 5 },
                numOfTickets = 120
            };
            f3.seats = BuildSeats(f3.rooms);
            f3.ticketClasses = new[] { "Vé vớt", "Vé thường", "Vé Vip" };
            filmList.Add(f3);
        }

        // Helper to create the default seats layout for each room
        List<List<List<string>>> BuildSeats(List<int> rooms)
        {
            var seats = new List<List<List<string>>>();
            for (int i1 = 0; i1 < rooms.Count; i1++)
            {
                seats.Add(new List<List<string>>());
                seats[i1].Add(new List<string> { "A1", "A5", "C1", "C5" });
                seats[i1].Add(new List<string> { "A2", "A3", "A4", "C2", "C3", "C4" });
                seats[i1].Add(new List<string> { "B2", "B3", "B4" });
            }
            return seats;
        }

        void CreateChooseSeats()
        {
            ChooseSeats.Add("A1", btn_A1);
            btn_A1.Click += SeatButton_Click;
            ChooseSeats.Add("A2", btn_A2);
            btn_A2.Click += SeatButton_Click;
            ChooseSeats.Add("A3", btn_A3);
            btn_A3.Click += SeatButton_Click;
            ChooseSeats.Add("A4", btn_A4);
            btn_A4.Click += SeatButton_Click;
            ChooseSeats.Add("A5", btn_A5);
            btn_A5.Click += SeatButton_Click;
            ChooseSeats.Add("B2", btn_B2);
            btn_B2.Click += SeatButton_Click;
            ChooseSeats.Add("B3", btn_B3);
            btn_B3.Click += SeatButton_Click;
            ChooseSeats.Add("B4", btn_B4);
            btn_B4.Click += SeatButton_Click;
            ChooseSeats.Add("C1", btn_C1);
            btn_C1.Click += SeatButton_Click;
            ChooseSeats.Add("C2", btn_C2);
            btn_C2.Click += SeatButton_Click;
            ChooseSeats.Add("C3", btn_C3);
            btn_C3.Click += SeatButton_Click;
            ChooseSeats.Add("C4", btn_C4);
            btn_C4.Click += SeatButton_Click;
            ChooseSeats.Add("C5", btn_C5);
            btn_C5.Click += SeatButton_Click;
        }

        void ReloadSeats(int filmIndex, int roomIndex)
        {
            // Defensive checks to avoid NullReferenceException
            if (filmIndex < 0 || filmIndex >= filmList.Count) { ResetSeats(); return; }
            var film = filmList[filmIndex];
            if (film.seats == null || roomIndex < 0 || roomIndex >= film.seats.Count) { ResetSeats(); return; }

            foreach (var seat in ChooseSeats)
            {
                if (film.seats[roomIndex][0].Contains(seat.Key))
                {
                    seat.Value.BackColor = Color.LightGray; // Vé vớt
                    seat.Value.Enabled = true;
                }
                else if (film.seats[roomIndex][1].Contains(seat.Key))
                {
                    seat.Value.BackColor = Color.White; // Vé thường
                    seat.Value.Enabled = true;
                }
                else if (film.seats[roomIndex][2].Contains(seat.Key))
                {
                    seat.Value.BackColor = Color.Gold; // Vé Vip
                    seat.Value.Enabled = true;
                }
                else
                {
                    seat.Value.BackColor = Color.Red; // Đã được mua
                    seat.Value.Enabled = false;
                }
            }
        }

        void ResetSeats()
        {
            foreach (var seat in ChooseSeats)
            {
                seat.Value.BackColor = SystemColors.Control;
                seat.Value.Enabled = false;
            }
        }

        private void cb_FilmName_SelectedIndexChanged(object sender, EventArgs e)
        {
            cb_Room.Items.Clear();
            ResetSeats();
            int filmIndex = cb_FilmName.SelectedIndex;
            bookedInfos.filmIndex = filmIndex;
            bookedInfos.bookedSeats.Clear();
            foreach (var room in filmList[filmIndex].rooms)
            {
                cb_Room.Items.Add(room);
            }
        }

        private void cb_Room_SelectedIndexChanged(object sender, EventArgs e)
        {
            ReloadSeats(cb_FilmName.SelectedIndex, cb_Room.SelectedIndex);
            bookedInfos.roomIndex = cb_Room.SelectedIndex;
            bookedInfos.bookedSeats.Clear();
        }

        private void SeatButton_Click(object sender, EventArgs e)
        {
            Button clickedButton = sender as Button;
            clickedButton.BackColor = Color.Green;
            string seatID = clickedButton.Text;
            bookedInfos.bookedSeats.Add(seatID);
        }

        private async void btn_Book_Click(object sender, EventArgs e)
        {
            await SendBookedInfos(bookedInfos);
            foreach (var seatID in bookedInfos.bookedSeats)
            {
                Button seatButton = ChooseSeats[seatID];
                seatButton.BackColor = Color.Red;
                seatButton.Enabled = false;
                int filmIndex = bookedInfos.filmIndex;
                int roomIndex = bookedInfos.roomIndex;
                // Xóa ghế đã đặt khỏi danh sách ghế có sẵn
                filmList[filmIndex].seats[roomIndex][0].Remove(seatID);
                filmList[filmIndex].seats[roomIndex][1].Remove(seatID);
                filmList[filmIndex].seats[roomIndex][2].Remove(seatID);
            }
        }

        async Task SendBookedInfos(BookedInfos b)
        {
            try
            {
                string From = AppPassword.YourEmail;
                string To = tb_CustomEmail.Text.Trim();

                if (String.IsNullOrEmpty(To))
                {
                    throw new Exception("Nhập người nhận!");
                }

                // ===== Tạo nội dung HTML =====
                string Subject = "Thông tin đặt vé xem phim";
                var Body = new StringBuilder();
                Body.Append("<h2>🎬 XÁC NHẬN ĐẶT VÉ</h2>");
                Body.Append($"<b>Phim:</b> {filmList[b.filmIndex].Name}<br>");
                Body.Append($"<b>Phòng chiếu:</b> {filmList[b.filmIndex].rooms[b.roomIndex]}<br>");
                Body.Append($"<b>Ghế:</b> {string.Join(", ", b.bookedSeats)}<br><br>");

                Body.Append("<img src='cid:posterImage' width='300' />");

                MailMessage mailMessage = new MailMessage();
                mailMessage.From = new MailAddress(From);
                mailMessage.To.Add(To);
                mailMessage.Subject = Subject;
                mailMessage.IsBodyHtml = true;
                mailMessage.Body = Body.ToString();
                // ==================================

                // ===== Nhúng hình ảnh poster (tải từ URL vào MemoryStream) =====
                AlternateView avHtml = AlternateView.CreateAlternateViewFromString(Body.ToString(), null, "text/html");

                var posterUrl = filmList[b.filmIndex].PosterPath;
                if (!string.IsNullOrWhiteSpace(posterUrl))
                {
                    try
                    {
                        using var http = new HttpClient();
                        using var resp = await http.GetAsync(posterUrl);
                        if (resp.IsSuccessStatusCode)
                        {
                            var contentType = resp.Content.Headers.ContentType?.MediaType ?? MediaTypeNames.Image.Jpeg;
                            var bytes = await resp.Content.ReadAsByteArrayAsync();
                            var ms = new MemoryStream(bytes); // must remain open while sending
                            var posterImage = new LinkedResource(ms, contentType)
                            {
                                ContentId = "posterImage",
                                TransferEncoding = System.Net.Mime.TransferEncoding.Base64
                            };
                            avHtml.LinkedResources.Add(posterImage);
                        }
                        // else: không thêm ảnh nếu server trả lỗi; vẫn gửi mail
                    }
                    catch
                    {
                        // Tải ảnh thất bại => gửi mail không có poster (im lặng hoặc log)
                    }
                }

                mailMessage.AlternateViews.Add(avHtml);
                // ==================================

                // ===== SMTP =====
                SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587)
                {
                    Credentials = new NetworkCredential(
                    From,
                    AppPassword.YourPassword
                    ),
                    EnableSsl = true
                };

                await smtp.SendMailAsync(mailMessage);
                MessageBox.Show("Gửi mail thành công!");
                // ==================================
            }

            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}");
            }
        }
    }
}