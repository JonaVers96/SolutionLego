using System;
using LegoBL.Interfaces;
using LegoBL.Managers;
using LegoDL_File;

namespace LegoFactory
{
    public static class ManagerFactory
    {
        public static LegoManager CreateManager(string connectionString)
        {
            ILegoFileProcessor fileProcessor = new LegoFileProcessor();
            ILegoRepository repository = new LegoRepository(connectionString);
            
            return new LegoManager(fileProcessor, repository);
        }
    }
}
