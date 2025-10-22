using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.ComponentModel;
using Microsoft.VisualBasic;

namespace Gallery
{
    public partial class MainPage : ContentPage
    {
        private Random random = new();
        // some changes
        private int currentIndex = -1;
        private List<Gallery> Imagelist;

        public MainPage()
        {
            InitializeComponent();

             Imagelist = new List<Gallery>
            {
              new Gallery { Description = "Landskap Utsikt", ImageName = "city.jpg"},
              new Gallery { Description = "En Motorcykel", ImageName = "yamaha.jpg"},
              new Gallery { Description = "En Gullig Hund", ImageName = "dog.jpg" },
              new Gallery { Description = "En Bil", ImageName = "porshe.jpg" },
              new Gallery { Description = "SerieFigur", ImageName = "angrybird.jpg" },
              new Gallery { Description = "Strand", ImageName = "beach.jpg" },
              new Gallery { Description = "Tokyo", ImageName = "tokyojapan.jpg" },
              new Gallery { Description = "Fågel", ImageName = "bird.jpg" },
              new Gallery { Description = "Island", ImageName = "iceland.jpg" },
              new Gallery { Description = "En Sött Katt", ImageName = "cat.jpg" }
            };
            if (Imagelist.Count > 0)
            {
                ShowtheImageandDescription();
            }

           
            if (currentIndex >= 0)
                FavoritePic.Source = Imagelist[currentIndex].Isfavorite ? "like_filled.jpg" : "like.jpg";
        }

        private void ClickImage(object? sender, EventArgs e)
        {
            ShowtheImageandDescription();
        }

        private Stack<int> historyStack = new Stack<int>();

        private void ShowtheImageandDescription()
        {
            if (currentIndex >= 0)
            { 
            historyStack.Push(currentIndex);
            }
            currentIndex = random.Next(Imagelist.Count);
            var selectedImage = Imagelist[currentIndex];
            DisplayImage.Source = selectedImage.ImageName;
            ImageDescription.Text = selectedImage.Description;

           
            if (selectedImage.Isfavorite)
                FavoritePic.Source = "like_filled.jpg";
            else
                FavoritePic.Source = "like.jpg";
        }

        void OnImageButtonClicked(object sender, EventArgs e)
        {
            if (historyStack.Count > 0)
            {
                var selectedImage = historyStack.Pop();

                if (currentIndex < 0)
                    return;


                var item = Imagelist[currentIndex];
                item.Isfavorite = !item.Isfavorite;


                if (item.Isfavorite)
                    FavoritePic.Source = "like_filled.jpg";
                else
                    FavoritePic.Source = "like.jpg";

            }
        }

        private void OnNextButtonClicked(object sender, EventArgs e)
        {
            ShowtheImageandDescription();
        }
    }
}
