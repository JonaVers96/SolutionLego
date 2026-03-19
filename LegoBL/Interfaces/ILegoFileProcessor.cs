using System;
using System.Collections.Generic;

namespace LegoBL.Interfaces 
{
    public interface ILegoFileProcessor 
    {

        List<LegoTheme> LeesBestand(string bestandspad);
    }
}
