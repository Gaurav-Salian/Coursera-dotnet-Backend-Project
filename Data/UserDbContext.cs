using UserManagementAPI.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace UserManagementAPI.Data;

public static class UserDbContext
{
    private static List<User> _users = new()
    {
        new User { Id = 1, FirstName = "John", LastName = "Doe", Email = "john.doe@techhive.com", Department = "IT" },
        new User { Id = 2, FirstName = "Jane", LastName = "Smith", Email = "jane.smith@techhive.com", Department = "HR" }
    };

    private static int _nextId = 3;

    public static List<User> GetUsers() => _users;

    public static User? GetUserById(int id) => _users.FirstOrDefault(u => u.Id == id);

    public static User AddUser(User user)
    {
        user.Id = _nextId++;
        user.CreatedDate = DateTime.UtcNow;
        _users.Add(user);
        return user;
    }

    public static bool UpdateUser(int id, User updatedUser)
    {
        var existing = _users.FirstOrDefault(u => u.Id == id);
        if (existing == null) return false;

        existing.FirstName = updatedUser.FirstName;
        existing.LastName = updatedUser.LastName;
        existing.Email = updatedUser.Email;
        existing.Department = updatedUser.Department;
        return true;
    }

    public static bool DeleteUser(int id)
    {
        var user = _users.FirstOrDefault(u => u.Id == id);
        if (user == null) return false;
        
        _users.Remove(user);
        return true;
    }
}