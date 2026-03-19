namespace LegoBL.Interfaces
{
    public interface ILegoRepository
    {
        void WriteLegoThemes(List<LegoTheme> legothemes);
        public string GetLegoTheme(string name);


    }
}
