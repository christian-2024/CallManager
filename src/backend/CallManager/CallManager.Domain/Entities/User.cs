using CallManager.Domain.SeedWork;

namespace CallManager.Domain.Entities
{
    public class User : EntityBase
    {
        public string UserName { get; set; }
        public string Password { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }

        /// <summary>
        /// Data último login
        /// </summary>
        public DateTime LastDate { get; set; }
    }
}