namespace MVCPxlParty.ViewModels.Results
{
    public abstract class BaseResult
    {
        private bool _succeeded = true;
        private string _error = string.Empty;
        public string Error => _error;
        public bool Succeeded => _succeeded;
        public void Failed(string error)
        {
            _error = error;
            _succeeded = false;
        }
    }
}
