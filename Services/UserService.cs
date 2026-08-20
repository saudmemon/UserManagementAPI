using UserManagementAPI.Models;

namespace UserManagementAPI.Services;

public class UserService
{
    private readonly List<User> users = new();

    public List<User> GetAll()
    {
        return users.ToList();
    }

    public User? GetById(int id)
    {
        return users.FirstOrDefault(user => user.Id == id);
    }

    public void Add(User user)
    {
        users.Add(user);
    }

    public bool Delete(int id)
    {
        User? user = GetById(id);

        if (user is null)
        {
            return false;
        }

        users.Remove(user);
        return true;
    }

    public bool Update(int id, User updatedUser)
    {
        User? existingUser = GetById(id);

        if (existingUser is null)
        {
            return false;
        }

        existingUser.Name = updatedUser.Name;
        existingUser.Email = updatedUser.Email;

        return true;
    }
}