using Serilog;

namespace APMD.Data
{
    public class DataImportManager
    {
        private DataManager _dataManager;
        private ImportRepository _importRepository;
        private readonly string _connectionString;
        public DataImportManager(DataManager dataManager)
        {
            _dataManager = dataManager;
            _connectionString = dataManager.ConnectionString;
            _importRepository = new ImportRepository(_connectionString);
        }

        public List<ImportFolder> GetAll()
        {
            var import = _importRepository.GetAll();
            var result = new List<ImportFolder>();
            import.ForEach(i =>
            {
                var folder = new ImportFolder(i, _dataManager.Website.GetById(i.FK_WEBSITE_ID));
                result.Add(folder);
            });

            return result;
        }

        public bool SaveAll(List<ImportFolder> saveImport)
        {
            try
            {
                foreach (var si in saveImport)
                {
                    if (!si.Import) continue;
                    var import = new Import(si);
                    _importRepository.Insert(import);
                    si.Tag = import;
                }
                return true;
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message, ex);
                return false;
            }
        }


        public List<Import> GetUnprocessedImport()
        {
            return _importRepository.GetAllUnprocessed().ToList();
        }

        public void MarkAsProcessed(int pK_IMPORT_ID)
        {
            var import = _importRepository.GetById(pK_IMPORT_ID);
            if (import != null)
            {
                import.Processed = true;
                _importRepository.Update(import);
                //throw new NotImplementedException();
            }
            else
            {
                Log.Warning("Import with ID {ImportId} not found.", pK_IMPORT_ID);
            }
        }

        public void Insert(Import importSet)
        {
            _importRepository.Insert(importSet);
        }

        public void UpdateAll(List<ImportFolder> saveImport)
        {
            if (saveImport == null || saveImport.Count == 0)
            {
                Log.Information("No imports to update.");
                return;
            }
            List<Import> importsToUpdate = saveImport.Where(i => i.Import).Select(i => (Import)i.Tag).ToList();
            if (importsToUpdate.Count > 0)
            {
                _importRepository.UpdateAll(importsToUpdate);
            }
            else
            {
                Log.Information("No imports to update.");
            }
        }
    }


}