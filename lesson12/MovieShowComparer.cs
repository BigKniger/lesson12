using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lesson12
{
    public class MovieShowComparer : IComparer<MovieShow>
    {
        public int Compare(MovieShow x, MovieShow y)
        {
            return x.MovieTitle.CompareTo(y.MovieTitle);
        }
    }
}
