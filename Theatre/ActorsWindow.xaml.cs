using System;
using System.Collections.Generic;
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
using System.Windows.Shapes;
using System.Data.Entity;

namespace Theatre
{
    /// <summary>
    /// Логика взаимодействия для ActorsWindow.xaml
    /// </summary>
    public partial class ActorsWindow : Window
    {
        public ActorsWindow(int playId)
        {
            InitializeComponent();
            var actors = TheatreEntities.GetContext().TroupeOfThePlay
                .Include(t => t.TheaterWorkers)
                .Where(t => t.PlayID == playId)
                .ToList();
            ActorsListView.ItemsSource = actors;

            var play = TheatreEntities.GetContext().Plays.FirstOrDefault(p => p.ID == playId);
            if (play != null)
            {
                PlayNameTB.Text = "Спектакль: " + play.PlayName;
            }
        }
    }
}
