using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace zenekarWPF
{
    public partial class MainWindow : Window
    {

       public string kapcsolat = "server=localhost;database=zenekar;user=root;password=;";

    public MainWindow()
    {
        InitializeComponent();
        AlbumokBetoltese();
    }

    private void AlbumokBetoltese()
    {
        using (MySqlConnection conn = new MySqlConnection(kapcsolat))
        {
            conn.Open();

            string sql = "SELECT * FROM albumok";

            using (MySqlCommand cmd = new MySqlCommand(sql, conn))
            {
                DataTable dt = new DataTable();

                using (MySqlDataAdapter da = new MySqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }

                dgAlbumok.ItemsSource = dt.DefaultView;
            }
        }
    }

    private void btnKilepes_Click(object sender, RoutedEventArgs e)
    {
         Close();
    }

    private void btnTagokSzama_Click(object sender, RoutedEventArgs e)
    {
        if (dgAlbumok.SelectedItem == null)
        {
            MessageBox.Show("Nincs kijelölt sor!");
            return;
        }

        DataRowView sor = (DataRowView)dgAlbumok.SelectedItem;

        string egyuttes = sor["egyuttes"].ToString();

        using (MySqlConnection conn = new MySqlConnection(kapcsolat))
        {
            conn.Open();

            string sql ="SELECT COUNT(*) FROM zeneszek " + "WHERE egyuttes = @egyuttes";

            using (MySqlCommand cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@egyuttes",egyuttes);

                int db = Convert.ToInt32(cmd.ExecuteScalar());

                MessageBox.Show($"A(z) {egyuttes} együttesnek {db} tagja van.");
            }
        }
    }

    private void btnLeghosszabb_Click(object sender,
        RoutedEventArgs e)
        {
            using (MySqlConnection conn = new MySqlConnection(kapcsolat))
            {
                conn.Open();

                string sql ="SELECT nev FROM albumok " + "ORDER BY hossz DESC LIMIT 1";

                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    string albumNev = cmd.ExecuteScalar().ToString();

                    MessageBox.Show($"A leghosszabb album: {albumNev}");
                }
            }
        }
    }
}

