namespace FnacDarty.TechnicalTest.Library.Models
{
    public class AddBookRequest
    {
        //Exercice1 Résolution : Ajout du Set pour pouvoir modifier les propriétés
        public string Title { get; set;} 

        public string Author { get; set; }

        // Ajout du constructeur par défaut pour faciliter la liaison des données
        public AddBookRequest() { }


        public AddBookRequest(string title, string author)
        {
            Title = title;
            Author = author;
        }
    }
}