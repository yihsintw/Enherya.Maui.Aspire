
namespace BeautyCoreBase
{
    public class PermissionInfo
    {
        private bool _enable_access = false;
        public bool enable_access
        {
            get
            {
                return _enable_access;
            }
            set
            {
                _enable_access = value;
            }
        }

        private bool _enable_insert = false;
        public bool enable_insert
        {
            get
            {
                return _enable_insert;
            }
            set
            {
                _enable_insert = value;
            }
        }

        private bool _enable_modify = false;
        public bool enable_modify
        {
            get
            {
                return _enable_modify;
            }
            set
            {
                _enable_modify = value;
            }
        }

        private bool _enable_delete = false;
        public bool enable_delete
        {
            get
            {
                return _enable_delete;
            }
            set
            {
                _enable_delete = value;
            }
        }

        private bool _enable_print = false;
        public bool enable_print
        {
            get
            {
                return _enable_print;
            }
            set
            {
                _enable_print = value;
            }
        }
        /// <summary>
    /// 是否檢視全部
    /// </summary>
    /// <returns></returns>
        public bool enable_viewall { get; set; }
        public bool EligibleDevice { get; set; } = true;
    }
}