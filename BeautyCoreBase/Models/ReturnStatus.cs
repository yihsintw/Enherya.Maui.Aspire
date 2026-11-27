
namespace BeautyCoreBase
{
    public class ReturnStatus
    {
        public enum enuStatus
        {
            Success,
            Fail,
            Ok,
            Yes,
            No,
            None
        }

        public ReturnStatus()
        {
            IsSuccess = true;
        }

        private object _tag;
        public object Tag
        {
            get
            {
                return _tag;
            }
            set
            {
                _tag = value;
            }
        }

        private object _tag1;
        public object Tag1
        {
            get
            {
                return _tag1;
            }
            set
            {
                _tag1 = value;
            }
        }

        private enuStatus _status = enuStatus.None;
        public enuStatus status
        {
            get
            {
                return _status;
            }
            set
            {
                _status = value;
            }
        }

        private string _message;
        public string message
        {
            get
            {
                return _message;
            }
            set
            {
                _message = value;
            }
        }

        private bool _isSuccess = true;
        public bool IsSuccess
        {
            get
            {
                return _isSuccess;
            }
            set
            {
                _isSuccess = value;
            }
        }

    }
}