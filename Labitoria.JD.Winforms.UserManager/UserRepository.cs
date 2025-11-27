using SQLite;

namespace Labitoria.JD.Winforms.UserManager
{
    public class UserRepository
    {
        private readonly SQLiteConnection _connection;


        public UserRepository()
        {
            string dataBasePath = Path.Combine(Environment.GetFolderPath
                (Environment.SpecialFolder.MyDocuments), "UserData.db");

            _connection = new SQLiteConnection(dataBasePath);
            _connection.CreateTable<User>();
        }
        public bool Add(User user)
        {
            _connection.Insert(user);
            return true;
        }

        public List<User> GetAll()
        {

            return _connection.Table<User>().ToList();

        }

        public User Get(int id)
        {
            return _connection.Find<User>(id);
        }
    }
}
