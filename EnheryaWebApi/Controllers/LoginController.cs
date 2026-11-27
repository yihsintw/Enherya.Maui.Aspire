using Microsoft.AspNetCore.Mvc;
using EnheryaWebApi.Models;
using BeautyCoreDAL.Contexts;
using Microsoft.EntityFrameworkCore;
using BeautyCoreDAL.Models;
using BeautyCoreDAL;
using BeautyCoreBase;
using Microsoft.AspNetCore.Identity;

//using;


namespace EnheryaWebApi.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class LoginController : ControllerBase
    {
        private readonly ILogger<LoginController> _logger;
        private readonly IConfiguration _configuration; // Changed field name to match constructor parameter
        private readonly ClinicContext _db;
        private readonly EDocContext _dbEDoc;

        public LoginController(ILogger<LoginController> logger, IConfiguration configuration, ClinicContext db, EDocContext dbEDoc)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration)); // Ensure non-null assignment
            _db = db ?? throw new ArgumentNullException(nameof(db));
            _dbEDoc = dbEDoc ?? throw new ArgumentNullException(nameof(dbEDoc));

            EdocFactory.db = _db;
            EdocFactory.dbEDoc = _dbEDoc;
            EdocFactory.connStr_clinic = _db.Database.GetConnectionString();
            EdocFactory.connStr_edoc = _dbEDoc.Database.GetConnectionString();
            BaseFactory.db = _db;
            BaseFactory.dbEDoc = _dbEDoc;
            BaseFactory.connStr_clinic = _db.Database.GetConnectionString();
            BaseFactory.connStr_edoc = _dbEDoc.Database.GetConnectionString();
        }

        [HttpGet(Name = "Login")]
        public BeautyCoreBase.UserLoginInfo Get(string userName, string userPassword)
        {
            var loginInfo = new BeautyCoreBase.UserLoginInfo();
            ReturnStatus rs = new ReturnStatus();
            try
            {
                rs = EdocFactory.Login(userName, userPassword);
                if (!rs.IsSuccess)
                {
                    loginInfo.IsSuccess = false;
                    loginInfo.Message = rs.message;
                }
                else
                {
                    loginInfo = (BeautyCoreBase.UserLoginInfo)rs.Tag;
                    loginInfo.IsSuccess = true;
                }

                rs.IsSuccess = true;
            }
            catch (Exception ex)
            {
                var msg = ex.Message;
                loginInfo.IsSuccess = false;
                loginInfo.Message = ex.Message;
            }
            return loginInfo;
        }
    }
}
