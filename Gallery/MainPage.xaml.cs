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
        private Stack<Gallery> favoriteStack = new Stack<Gallery>();

        public MainPage()
        {
            InitializeComponent();

            Imagelist = new List<Gallery>
            {
              new Gallery { Description = "Landskap Utsikt", ImageName = "city.jpg"},
              new Gallery { Description = "Yamaha", ImageName = "yamaha.jpg"},
              new Gallery { Description = "En Gullig Hund", ImageName = "dog.jpg" },
              new Gallery { Description = "Porshe", ImageName = "porshe.jpg" },
              new Gallery { Description = "AngryBird", ImageName = "angrybird.jpg" },
              new Gallery { Description = "Strand", ImageName = "beach.jpg" },
              new Gallery { Description = "Tokyo Tower", ImageName = "tokyojapan.jpg" },
              new Gallery { Description = "Fågel", ImageName = "bird.jpg" },
              new Gallery { Description = "Island", ImageName = "iceland.jpg" },
              new Gallery { Description = "En Sött Katt", ImageName = "cat.jpg" }
            };


            if (Imagelist.Count > 0)
             ShowtheImageandDescription();
           
            
        }

        private void ClickImage(object? sender, EventArgs e)
        {
            ShowtheImageandDescription();
        }

        private void ShowtheImageandDescription()
        {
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
            if (currentIndex < 0)
                return;


            var item = Imagelist[currentIndex];
            item.Isfavorite = !item.Isfavorite;


            if (item.Isfavorite)
            {
                FavoritePic.Source = "like_filled.jpg";
                favoriteStack.Push(item);
                Console.WriteLine($"Gillade: {item.Description}");
            }
            else
                FavoritePic.Source = "like.jpg";

        }

        private void OnNextButtonClicked(object sender, EventArgs e)
        {
            ShowtheImageandDescription();
        }

        private void OnShowTopFavoriteClicked(object sender, EventArgs e)

        {
            if (favoriteStack.Count > 0)
            {
                var topfav = favoriteStack.Peek();
                DisplayImage.Source = topfav.ImageName;
                ImageDescription.Text = "senaste favorit: " + topfav.Description;
                FavoritePic.Source = "Like_filled.jpg";

            }
            else
            {
                ImageDescription.Text = "Inga favorita ännu.";
            }
        }
    }
}
