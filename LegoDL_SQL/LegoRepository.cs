using System.Data;
using LegoBL.Interfaces;
using Microsoft.Data.SqlClient;

public class LegoRepository : ILegoRepository {
    private string connectionString;

    public LegoRepository(string connectionString) {
        this.connectionString = connectionString;
    }

    public string GetLegoTheme(string name) {
        string sql = @"
        SELECT name 
        FROM LegoTheme";

        return null;
    }

    //init db
    public void WriteLegoThemes(List<LegoTheme> legoThemes) {
        string sqlLegoTheme = @"INSERT INTO LegoTheme (id, name) 
                          VALUES (@id, @name)";

        string sqlLegoSet = @"INSERT INTO LegoSet (id, name, year, pieces, minifigs, minage, imageURL, retailprice, themeId)
                            VALUES (@id, @name, @year, @pieces, @minifigs, @minage, @imageURL, @retailprice, @themeId)";

        using (SqlConnection conn = new SqlConnection(connectionString)) {
            conn.Open();
            using (SqlTransaction transaction = conn.BeginTransaction()) {
                try {
                    using (SqlCommand cmdLegoTheme = new SqlCommand(sqlLegoTheme, conn, transaction))
                    using (SqlCommand cmdLegoSet = new SqlCommand(sqlLegoSet, conn, transaction)) {

                        cmdLegoTheme.Parameters.Add(new SqlParameter("@id", SqlDbType.Int));
                        cmdLegoTheme.Parameters.Add(new SqlParameter("@name", SqlDbType.NVarChar));

                        cmdLegoSet.Parameters.Add(new SqlParameter("@id", SqlDbType.NVarChar));
                        cmdLegoSet.Parameters.Add(new SqlParameter("@name", SqlDbType.NVarChar));
                        cmdLegoSet.Parameters.Add(new SqlParameter("@year", SqlDbType.Int));
                        cmdLegoSet.Parameters.Add(new SqlParameter("@pieces", SqlDbType.Int));
                        cmdLegoSet.Parameters.Add(new SqlParameter("@minifigs", SqlDbType.Int));
                        cmdLegoSet.Parameters.Add(new SqlParameter("@minage", SqlDbType.Int));
                        cmdLegoSet.Parameters.Add(new SqlParameter("@imageURL", SqlDbType.NVarChar));
                        cmdLegoSet.Parameters.Add(new SqlParameter("@retailprice", SqlDbType.Float));
                        cmdLegoSet.Parameters.Add(new SqlParameter("@themeId", SqlDbType.Int));

                        foreach (LegoTheme theme in legoThemes) {
                            cmdLegoTheme.Parameters["@id"].Value = theme.Id;
                            cmdLegoTheme.Parameters["@name"].Value = theme.Name;

                            int generatedLegoThemeId = (int)cmdLegoTheme.ExecuteScalar();

                            foreach (LegoSet set in theme.LegoSets) {
                                cmdLegoSet.Parameters["@id"].Value = set.Id;
                                cmdLegoSet.Parameters["@name"].Value = set.Name;
                                cmdLegoSet.Parameters["@year"].Value = set.Year;
                                cmdLegoSet.Parameters["@pieces"].Value = set.Pieces;
                                cmdLegoSet.Parameters["@minifigs"].Value = set.MiniFigs;
                                cmdLegoSet.Parameters["@minage"].Value = set.MinAge;
                                cmdLegoSet.Parameters["@imageURL"].Value = set.ImageUrl;
                                cmdLegoSet.Parameters["@retailprice"].Value = set.RetailPrice;
                                cmdLegoSet.Parameters["@themeId"].Value = generatedLegoThemeId; ;

                                cmdLegoSet.ExecuteNonQuery();
                            }
                        }
                    }
                    transaction.Commit();
                }
                catch (Exception ex) {
                    transaction.Rollback();
                    throw new Exception("LegoThemeRepository-SchrijfLegoThemes", ex);
                }
            }
        }
    }


}