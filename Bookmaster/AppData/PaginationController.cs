using Bookmaster.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bookmaster.AppData
{
    public class PaginationController
    {
        private List<Book> _books; //сПИСОК КНИГ 
        private const int PAGE_SIZE = 50; //кОЛ-ВО КНИГ НА ОДНОЙ СТРАНИЦЫ
        public  int CurrentPage { get; set; } //Нмер 
        public int TotalPage { get; set; }// 
        public  int BooksCount => _books.Count;
        public bool CanGoNext => CurrentPage < TotalPage;

        public bool CanGoPrevious => CurrentPage > 1;


    }
}
