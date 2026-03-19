using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LegoBL.Interfaces;

namespace LegoBL.Managers {
    public class LegoManager {

        private ILegoFileProcessor fileProcessor;
        private ILegoRepository repository;

        public LegoManager(ILegoFileProcessor fileProcessor, ILegoRepository repository) {
            this.fileProcessor = fileProcessor;
            this.repository = repository;
        }
        public void ImporteerLegoSets(string fileName) {
            try {
                List<LegoTheme> geldigeSets = fileProcessor.LeesBestand(fileName);

                if (geldigeSets.Count > 0) {
                    repository.WriteLegoThemes(geldigeSets);
                }
            }
            catch (Exception ex) {
                throw new Exception("Manager mislukt", ex);
            }
        }
        public string GetLegoTheme(string name) {
            return repository.GetLegoTheme(name);
        }
    }
}
