using ArizaBakimTakip.Domain.Entities;
using DevExpress.XtraBars;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraTab;

namespace ArizaBakimTakip.WinForms.Forms;

public partial class MainForm
{
    private void MenuOlustur(XtraTabControl sekmeler, XtraTabPage makineler,
        XtraTabPage olcumler, XtraTabPage bakimlar)
    {
        // BarManager ve açılır menü form ile birlikte Dispose edilir.
        components ??= new System.ComponentModel.Container();
        var yonetici = new BarManager(components) { Form = this };
        yonetici.BeginUpdate();
        try
        {
            var anaMenu = new Bar(yonetici, "Ana menü") { DockStyle = BarDockStyle.Top };
            anaMenu.CanDockStyle = BarCanDockStyle.Top;
            yonetici.MainMenu = anaMenu;
            var ekranlar = new BarSubItem(yonetici, "Ekranlar");
            var yardim = new BarSubItem(yonetici, "Yardım");
            var raporlar = new BarSubItem(yonetici, "Raporlar");
            anaMenu.AddItems(new BarItem[] { ekranlar, raporlar, yardim });
            var pdf = new BarButtonItem(yonetici, "Makine envanteri (PDF)");
            pdf.ItemClick += async (_, _) => await MakinePdfKaydetAsync();
            raporlar.AddItem(pdf);

            void EkranKomutuEkle(XtraTabPage sayfa, Keys tus)
            {
                var komut = new BarButtonItem(yonetici, sayfa.Text)
                {
                    ItemShortcut = new BarShortcut(Keys.Control | tus)
                };
                // Yeni form açılmaz; SelectedPageChanged mevcut yenileme işlemini yürütür.
                komut.ItemClick += (_, _) =>
                {
                    if (!HerhangiBirIslemSuruyor) sekmeler.SelectedTabPage = sayfa;
                };
                ekranlar.AddItem(komut);
            }

            EkranKomutuEkle(makineler, Keys.D1);
            EkranKomutuEkle(olcumler, Keys.D2);
            EkranKomutuEkle(bakimlar, Keys.D3);

            var hakkinda = new BarButtonItem(yonetici, "Hakkında");
            hakkinda.ItemClick += (_, _) =>
            {
                if (HerhangiBirIslemSuruyor) return;
                using var pencere = new HakkindaFormu();
                pencere.ShowDialog(this);
            };
            yardim.AddItem(hakkinda);

            MakineSagTikMenusuOlustur(yonetici);
        }
        finally { yonetici.EndUpdate(); }
    }

    private void MakineSagTikMenusuOlustur(BarManager yonetici)
    {
        var menu = new PopupMenu(yonetici);
        components!.Add(menu);
        var duzenle = new BarButtonItem(yonetici, "Düzenle");
        var sil = new BarButtonItem(yonetici, "Sil");
        var yenile = new BarButtonItem(yonetici, "Yenile");
        menu.AddItems(new BarItem[] { duzenle, sil, yenile });
        int? hedefId = null;

        // Sağ tık hedefi eski odaklanan satır değil, tıklanan satırın kimliğidir.
        bool HedefiSec()
        {
            if (HerhangiBirIslemSuruyor || hedefId is not int id) return false;
            var satir = makinelerView.LocateByValue(nameof(Makine.Id), id);
            if (!makinelerView.IsDataRow(satir)) return false;
            makinelerView.FocusedRowHandle = satir;
            return makinelerView.GetFocusedRow() is Makine makine && makine.Id == id;
        }

        duzenle.ItemClick += (_, _) => { if (HedefiSec()) GuncelleButton_Click(this, EventArgs.Empty); };
        sil.ItemClick += (_, _) => { if (HedefiSec()) SilButton_Click(this, EventArgs.Empty); };
        yenile.ItemClick += (_, _) => { if (!HerhangiBirIslemSuruyor) YenileButton_Click(this, EventArgs.Empty); };

        makinelerView.PopupMenuShowing += (_, e) =>
        {
            hedefId = null;
            if (HerhangiBirIslemSuruyor)
            {
                e.Allow = false;
                return;
            }
            // Sütun başlığı ve filtre satırı gibi yerlerde GridView'ın kendi menüsü korunur.
            if (e.MenuType != GridMenuType.Row && e.MenuType != GridMenuType.User) return;
            var hit = e.HitInfo;
            if (hit.InRow && makinelerView.IsDataRow(hit.RowHandle)
                && makinelerView.GetRow(hit.RowHandle) is Makine makine)
            {
                hedefId = makine.Id;
                makinelerView.FocusedRowHandle = hit.RowHandle;
            }
            duzenle.Enabled = sil.Enabled = hedefId.HasValue;
            e.ShowCustomMenu(menu);
        };
    }
}
